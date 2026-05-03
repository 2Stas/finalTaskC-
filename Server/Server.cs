using System.Net;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
internal class Server

{
    class UserData
    {
        public string Passw { get; set; }
        public List<string> ChatHistory {  get; set; } = new List<string>();

    }

    private static object locker = new object();
    static Dictionary<string, Socket> clients = new Dictionary<string, Socket>();
    static Dictionary<string, UserData> usersDb = new Dictionary<string, UserData>();

    const string db_path = "users.json";
    static void Main(string[] args)
    {
        LoadDatabase();
        Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        serverSocket.Bind(new IPEndPoint(IPAddress.Any, 5000));
        serverSocket.Listen(10);

        Console.WriteLine("Server started on port 5000");

        while(true)
        {
            Socket clientSocket = serverSocket.Accept();
            new Thread(() => HandleClient(clientSocket)).Start();
        }
    }
    static void HandleClient(Socket client)
    {
        byte[] buffer = new byte[1024];
        string currUsername = "";
        try
        {
            int received = client.Receive(buffer);
            string data = Encoding.UTF8.GetString(buffer, 0, received);
            string[] parts = data.Split(':');
            if(parts.Length < 3 || parts.Length > 3)
            {
                Console.WriteLine("Wrong Command");
            }
            string command = parts[0].Trim();
            string username = parts[1].Trim();
            string password = parts[2].Trim();
            if (command == "REG")
            {
                if (!usersDb.ContainsKey(username))
                {
                    usersDb.Add(username, new UserData { Passw = password });
                    currUsername = username;

                    SaveDatabase();
                    Console.WriteLine($"[REG]: Successfully registered user {username}!");

                    BroadcastUserList();
                }
                else
                {
                    Console.WriteLine($"[ERROR]: Registration failed. Username {username} already exists.");
                    client.Send(Encoding.UTF8.GetBytes("ERROR:Login taken"));
                }
            }
            else if(command == "LOGIN")
            {
                if (usersDb.ContainsKey(username) && usersDb[username].Passw == password)
                {
                    currUsername = username;
                    lock (clients)
                    {
                        clients[username] = client;
                        Console.WriteLine($"[LOGIN]: Succesfully connected {username}");
                        BroadcastUserList();
                    }
                    foreach(string oldMessage in usersDb[username].ChatHistory)
                    {
                        client.Send(Encoding.UTF8.GetBytes(oldMessage));
                        Thread.Sleep(50);
                    }
                    BroadcastUserList();
                }
                else
                {
                    Console.WriteLine("ERROR: Wrong pass or login!");
                }
            }
            while (true)
            {
                received = client.Receive(buffer);
                if (received == 0) 
                    break;

                string message = Encoding.UTF8.GetString(buffer, 0, received);
                Console.WriteLine($"{currUsername}: sent-{message}\n");
                ProcessMessage(currUsername, message);

            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error with client {currUsername}: {ex.Message}");
        }
        finally
        {
            lock (clients)
            {
                if(!string.IsNullOrEmpty(currUsername))
                {
                    clients.Remove(currUsername);
                }
            }
            client.Close();
            Console.WriteLine($"Client {currUsername} disconnected.");
            BroadcastUserList();
        }
    }
    static void ProcessMessage(string sender, string message)
    {
        string[] parts = message.Split(':', 2);
        if (parts.Length != 2) 
            return;
        string recipient = parts[0].Trim();
        string msg = parts[1].Trim();
        string formattedMessage = $"{sender}:{msg}";

        if (recipient == "General")
        {
            BroadcastToAll(formattedMessage);
        }
        else
        {
            lock (clients)
            {
                if (usersDb.ContainsKey(recipient))
                {
                    usersDb[recipient].ChatHistory.Add(formattedMessage);
                }
                if (usersDb.ContainsKey(sender))
                {
                    usersDb[sender].ChatHistory.Add(formattedMessage);
                }
                SaveDatabase();

                if (clients.ContainsKey(recipient))
                {
                    clients[recipient].Send(Encoding.UTF8.GetBytes(formattedMessage));
                }
            }
        }

        
    }

    static void BroadcastToAll(string message)
    {
        byte[] buffer = Encoding.UTF8.GetBytes(message);
        lock (clients)
        {
            foreach (var client in clients.Values)
            {
                try
                {
                    client.Send(buffer);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error broadcasting message to client: {ex.Message}");
                }
            }
        }
    }

    static void BroadcastUserList()
    {
        string listData = "USERLIST:" + string.Join("\n", usersDb.Keys);
        byte[] buffer = Encoding.UTF8.GetBytes(listData);

        lock (clients)
        {
            foreach (var client in clients.Values)
            {
                try { 
                    client.Send(buffer);
                }
                catch (Exception ex)
                { 
                    Console.WriteLine($"Error sending user list to client: {ex.Message}");
                }
            }
        }
    }
    static void LoadDatabase()
    {
        if (File.Exists(db_path))
        {
            string json = File.ReadAllText(db_path);
            usersDb = JsonSerializer.Deserialize<Dictionary<string, UserData>>(json);
            Console.WriteLine("DB loaded succesfully!!");
        }
    }
    static void SaveDatabase()
    {
        lock (locker)
        {
            string json = JsonSerializer.Serialize(usersDb);
            File.WriteAllText(db_path, json);

        }
    }
}


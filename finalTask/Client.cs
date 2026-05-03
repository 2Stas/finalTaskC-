using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Runtime.InteropServices;

namespace finalTask
{
    public partial class Client : Form
    {
        Socket clientSocket;
        byte[] buffer = new byte[1024];

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern Int32 SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam); // Це тільки для того щоб
        private const int EM_SETCUEBANNER = 0x1501;                                                                                 //були підсказки в текст боксах
        public Client()
        {
            InitializeComponent();

            listBox1.Items.Add("General");
            SendMessage(loginLoginBox.Handle, EM_SETCUEBANNER, 0, "Введіть логін...");
            SendMessage(PasswLoginBox.Handle, EM_SETCUEBANNER, 0, "Введіть пароль...");
            MessageBoxBox.Text = "Напишіть повідомлення...";
            MessageBoxBox.ForeColor = Color.Gray;
        }
        void ReceiveData()
        {
            try
            {
                while (true)
                {
                    int size = clientSocket.Receive(buffer);
                    if (size == 0)
                    {
                        break;
                    }
                    
                    string message = Encoding.UTF8.GetString(buffer, 0, size);
                    if (message.StartsWith("USERLIST:"))
                    {
                        string[] users = message.Remove(0, "USERLIST:".Length).Split('\n');
                        this.Invoke(new Action(() =>
                        {
                            listBox1.Items.Clear();
                            listBox1.Items.Add("General");
                            foreach (string user in users)
                            {
                                if (user != loginLoginBox.Text)
                                {
                                    listBox1.Items.Add(user);
                                }
                            }
                        }));
                    }
                    else
                    {
                        this.Invoke(new Action(() =>
                        {
                            lstChat.AppendText(message + Environment.NewLine);
                            lstChat.ScrollToCaret();
                        }));

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                clientSocket.Close();
            }
        }
        private void LoginBtn_Click(object sender, EventArgs e)
        {
            try
            {
                clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket.Connect("127.0.0.1", 5000);

                string loginData = "";
                if (loginLoginBox.Text != "" && PasswLoginBox.Text != "")
                {
                    loginData = "LOGIN:" + loginLoginBox.Text + ":" + PasswLoginBox.Text;
                }
                else
                {
                    MessageBox.Show("Please fill in fields.");
                    return;
                }


                clientSocket.Send(Encoding.UTF8.GetBytes(loginData));

                new Thread(ReceiveData).Start();

                lstChat.Text = "";
                MessageBox.Show("Connected to server");
            }
               
            catch(Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}");
            }

        }

        private void SendBtn_Click(object sender, EventArgs e)
        {
            if (ReciverBox.Text != "" && MessageBoxBox.Text != "")
            {
                string message = ReciverBox.Text + ":" + MessageBoxBox.Text;
                clientSocket.Send(Encoding.UTF8.GetBytes(message));

                if (ReciverBox.Text != loginLoginBox.Text)
                {
                    lstChat.AppendText($"{loginLoginBox.Text}: {MessageBoxBox.Text}{Environment.NewLine}");
                    lstChat.ScrollToCaret();
                }
                MessageBoxBox.Clear();
            }
           

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null && listBox1.SelectedItem.ToString() != "") 
            {
                ReciverBox.Text = listBox1.SelectedItem.ToString();
            }
        }

        private void RegBtn_Click(object sender, EventArgs e)
        {
            try
            {

                clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket.Connect("127.0.0.1", 5000);

                string loginData = "";
                if (loginLoginBox.Text == "" && PasswLoginBox.Text == "")
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }
                loginData = "REG:" + loginLoginBox.Text + ":" + PasswLoginBox.Text;


                clientSocket.Send(Encoding.UTF8.GetBytes(loginData));

                new Thread(ReceiveData).Start();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}");
            }
        }

        private void MessageBoxBox_Enter(object sender, EventArgs e)
        {
            if(MessageBoxBox.Text == "Напишіть повідомлення...")
            {
                MessageBoxBox.Text = "";
                MessageBoxBox.ForeColor = Color.Black;
            }
        }

        private void MessageBoxBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MessageBoxBox.Text))
            {
                MessageBoxBox.Text = "Напишіть повідомлення...";
                MessageBoxBox.ForeColor = Color.Gray;
            }
        }
    }
}

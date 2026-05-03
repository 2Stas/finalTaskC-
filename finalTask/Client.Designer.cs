namespace finalTask
{
    partial class Client
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Client));
            this.LoginBtn = new System.Windows.Forms.Button();
            this.loginLoginBox = new System.Windows.Forms.TextBox();
            this.SendBtn = new System.Windows.Forms.Button();
            this.ReciverBox = new System.Windows.Forms.TextBox();
            this.MessageBoxBox = new System.Windows.Forms.TextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.loginLabel = new System.Windows.Forms.Label();
            this.PasswLabel = new System.Windows.Forms.Label();
            this.PasswLoginBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.RegBtn = new System.Windows.Forms.Button();
            this.lstChat = new System.Windows.Forms.RichTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // LoginBtn
            // 
            this.LoginBtn.BackColor = System.Drawing.Color.DeepPink;
            this.LoginBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LoginBtn.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LoginBtn.ForeColor = System.Drawing.SystemColors.Control;
            this.LoginBtn.Location = new System.Drawing.Point(23, 191);
            this.LoginBtn.Name = "LoginBtn";
            this.LoginBtn.Size = new System.Drawing.Size(215, 32);
            this.LoginBtn.TabIndex = 1;
            this.LoginBtn.Text = "Login";
            this.LoginBtn.UseVisualStyleBackColor = false;
            this.LoginBtn.Click += new System.EventHandler(this.LoginBtn_Click);
            // 
            // loginLoginBox
            // 
            this.loginLoginBox.BackColor = System.Drawing.Color.Plum;
            this.loginLoginBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.loginLoginBox.Location = new System.Drawing.Point(23, 37);
            this.loginLoginBox.Name = "loginLoginBox";
            this.loginLoginBox.Size = new System.Drawing.Size(215, 28);
            this.loginLoginBox.TabIndex = 2;
            // 
            // SendBtn
            // 
            this.SendBtn.BackColor = System.Drawing.Color.DeepPink;
            this.SendBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SendBtn.Font = new System.Drawing.Font("Segoe Script", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SendBtn.ForeColor = System.Drawing.SystemColors.Control;
            this.SendBtn.Location = new System.Drawing.Point(648, 392);
            this.SendBtn.Name = "SendBtn";
            this.SendBtn.Size = new System.Drawing.Size(140, 59);
            this.SendBtn.TabIndex = 4;
            this.SendBtn.Text = "✨la Send✨";
            this.SendBtn.UseVisualStyleBackColor = false;
            this.SendBtn.Click += new System.EventHandler(this.SendBtn_Click);
            // 
            // ReciverBox
            // 
            this.ReciverBox.BackColor = System.Drawing.Color.Plum;
            this.ReciverBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ReciverBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ReciverBox.ForeColor = System.Drawing.Color.Black;
            this.ReciverBox.Location = new System.Drawing.Point(358, 364);
            this.ReciverBox.Name = "ReciverBox";
            this.ReciverBox.Size = new System.Drawing.Size(206, 20);
            this.ReciverBox.TabIndex = 5;
            this.ReciverBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // MessageBoxBox
            // 
            this.MessageBoxBox.AccessibleDescription = "";
            this.MessageBoxBox.BackColor = System.Drawing.Color.Plum;
            this.MessageBoxBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MessageBoxBox.Location = new System.Drawing.Point(267, 392);
            this.MessageBoxBox.Multiline = true;
            this.MessageBoxBox.Name = "MessageBoxBox";
            this.MessageBoxBox.Size = new System.Drawing.Size(375, 59);
            this.MessageBoxBox.TabIndex = 6;
            this.MessageBoxBox.Enter += new System.EventHandler(this.MessageBoxBox_Enter);
            this.MessageBoxBox.Leave += new System.EventHandler(this.MessageBoxBox_Leave);
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.Color.Orchid;
            this.listBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.listBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBox1.ForeColor = System.Drawing.Color.White;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 22;
            this.listBox1.Location = new System.Drawing.Point(5, 271);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(256, 180);
            this.listBox1.TabIndex = 7;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // loginLabel
            // 
            this.loginLabel.AutoSize = true;
            this.loginLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.loginLabel.ForeColor = System.Drawing.SystemColors.Control;
            this.loginLabel.Location = new System.Drawing.Point(23, 14);
            this.loginLabel.Name = "loginLabel";
            this.loginLabel.Size = new System.Drawing.Size(55, 20);
            this.loginLabel.TabIndex = 8;
            this.loginLabel.Text = "Login:";
            // 
            // PasswLabel
            // 
            this.PasswLabel.AutoSize = true;
            this.PasswLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PasswLabel.ForeColor = System.Drawing.SystemColors.Control;
            this.PasswLabel.Location = new System.Drawing.Point(23, 83);
            this.PasswLabel.Name = "PasswLabel";
            this.PasswLabel.Size = new System.Drawing.Size(88, 20);
            this.PasswLabel.TabIndex = 9;
            this.PasswLabel.Text = "Password:";
            // 
            // PasswLoginBox
            // 
            this.PasswLoginBox.BackColor = System.Drawing.Color.Plum;
            this.PasswLoginBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PasswLoginBox.Location = new System.Drawing.Point(23, 106);
            this.PasswLoginBox.Name = "PasswLoginBox";
            this.PasswLoginBox.PasswordChar = '✨';
            this.PasswLoginBox.Size = new System.Drawing.Size(215, 28);
            this.PasswLoginBox.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(273, 364);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 20);
            this.label1.TabIndex = 18;
            this.label1.Text = "Send to:";
            // 
            // RegBtn
            // 
            this.RegBtn.BackColor = System.Drawing.Color.DeepPink;
            this.RegBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RegBtn.Font = new System.Drawing.Font("Lucida Sans Unicode", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.RegBtn.ForeColor = System.Drawing.SystemColors.Control;
            this.RegBtn.Location = new System.Drawing.Point(23, 153);
            this.RegBtn.Name = "RegBtn";
            this.RegBtn.Size = new System.Drawing.Size(215, 32);
            this.RegBtn.TabIndex = 19;
            this.RegBtn.Text = "Registrate";
            this.RegBtn.UseVisualStyleBackColor = false;
            this.RegBtn.Click += new System.EventHandler(this.RegBtn_Click);
            // 
            // lstChat
            // 
            this.lstChat.BackColor = System.Drawing.Color.Orchid;
            this.lstChat.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lstChat.Location = new System.Drawing.Point(267, 17);
            this.lstChat.Name = "lstChat";
            this.lstChat.ReadOnly = true;
            this.lstChat.Size = new System.Drawing.Size(521, 328);
            this.lstChat.TabIndex = 22;
            this.lstChat.Text = "";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.BlueViolet;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1, 246);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 20);
            this.label2.TabIndex = 23;
            this.label2.Text = "User List";
            // 
            // Client
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BlueViolet;
            this.ClientSize = new System.Drawing.Size(800, 466);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lstChat);
            this.Controls.Add(this.RegBtn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.PasswLoginBox);
            this.Controls.Add(this.PasswLabel);
            this.Controls.Add(this.loginLabel);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.MessageBoxBox);
            this.Controls.Add(this.ReciverBox);
            this.Controls.Add(this.SendBtn);
            this.Controls.Add(this.loginLoginBox);
            this.Controls.Add(this.LoginBtn);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(818, 513);
            this.MinimumSize = new System.Drawing.Size(818, 513);
            this.Name = "Client";
            this.Text = "Maximka messenger";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button LoginBtn;
        private System.Windows.Forms.TextBox loginLoginBox;
        private System.Windows.Forms.Button SendBtn;
        private System.Windows.Forms.TextBox ReciverBox;
        private System.Windows.Forms.TextBox MessageBoxBox;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label loginLabel;
        private System.Windows.Forms.Label PasswLabel;
        private System.Windows.Forms.TextBox PasswLoginBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button RegBtn;
        private System.Windows.Forms.RichTextBox lstChat;
        private System.Windows.Forms.Label label2;
    }
}


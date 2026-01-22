namespace WinFormsApp4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtUser = new TextBox();
            btnConnect = new Button();
            txtMsg = new TextBox();
            btnSend = new Button();
            btnRefresh = new Button();
            txtChat = new TextBox();
            SuspendLayout();
            // 
            // txtUser
            // 
            txtUser.Location = new Point(181, 12);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(100, 23);
            txtUser.TabIndex = 0;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(181, 53);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(75, 23);
            btnConnect.TabIndex = 1;
            btnConnect.Text = "button1";
            btnConnect.UseVisualStyleBackColor = true;
            // 
            // txtMsg
            // 
            txtMsg.Location = new Point(181, 93);
            txtMsg.Name = "txtMsg";
            txtMsg.Size = new Size(100, 23);
            txtMsg.TabIndex = 2;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(181, 145);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 23);
            btnSend.TabIndex = 3;
            btnSend.Text = "button2";
            btnSend.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(181, 197);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 23);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "button3";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // txtChat
            // 
            txtChat.Location = new Point(181, 251);
            txtChat.Multiline = true;
            txtChat.Name = "txtChat";
            txtChat.ReadOnly = true;
            txtChat.Size = new Size(100, 23);
            txtChat.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtChat);
            Controls.Add(btnRefresh);
            Controls.Add(btnSend);
            Controls.Add(txtMsg);
            Controls.Add(btnConnect);
            Controls.Add(txtUser);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUser;
        private Button btnConnect;
        private TextBox txtMsg;
        private Button btnSend;
        private Button btnRefresh;
        private TextBox txtChat;
    }
}

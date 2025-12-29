namespace Lab3_24520303_BuiCongDinh.Bai3
{
    partial class TCPClient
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
            rtb_Content = new RichTextBox();
            btn_Connect = new Button();
            btn_Send = new Button();
            btn_Disconnect = new Button();
            SuspendLayout();
            // 
            // rtb_Content
            // 
            rtb_Content.Location = new Point(30, 27);
            rtb_Content.Name = "rtb_Content";
            rtb_Content.Size = new Size(513, 301);
            rtb_Content.TabIndex = 0;
            rtb_Content.Text = "";
            // 
            // btn_Connect
            // 
            btn_Connect.Location = new Point(623, 27);
            btn_Connect.Name = "btn_Connect";
            btn_Connect.Size = new Size(112, 34);
            btn_Connect.TabIndex = 1;
            btn_Connect.Text = "Connect";
            btn_Connect.UseVisualStyleBackColor = true;
            btn_Connect.Click += btn_Connect_Click;
            // 
            // btn_Send
            // 
            btn_Send.Location = new Point(623, 156);
            btn_Send.Name = "btn_Send";
            btn_Send.Size = new Size(112, 34);
            btn_Send.TabIndex = 2;
            btn_Send.Text = "Send";
            btn_Send.UseVisualStyleBackColor = true;
            btn_Send.Click += btn_Send_Click;
            // 
            // btn_Disconnect
            // 
            btn_Disconnect.Location = new Point(623, 294);
            btn_Disconnect.Name = "btn_Disconnect";
            btn_Disconnect.Size = new Size(112, 34);
            btn_Disconnect.TabIndex = 3;
            btn_Disconnect.Text = "Disconnect";
            btn_Disconnect.UseVisualStyleBackColor = true;
            btn_Disconnect.Click += btn_Disconnect_Click;
            // 
            // TCPClient
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 352);
            Controls.Add(btn_Disconnect);
            Controls.Add(btn_Send);
            Controls.Add(btn_Connect);
            Controls.Add(rtb_Content);
            Name = "TCPClient";
            Text = "TCPClient";
            ResumeLayout(false);
            FormClosing += TCPClient_FormClosing;
        }

        #endregion

        private RichTextBox rtb_Content;
        private Button btn_Connect;
        private Button btn_Send;
        private Button btn_Disconnect;
    }
}
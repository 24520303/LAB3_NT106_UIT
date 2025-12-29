namespace Lab3_24520303_BuiCongDinh.Bai1
{
    partial class Bai1UDPClient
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
            label1 = new Label();
            label2 = new Label();
            lb_Message = new Label();
            btn_Send = new Button();
            tb_IPRemoteHost = new TextBox();
            tb_Port = new TextBox();
            rtb_Message = new RichTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 32);
            label1.Name = "label1";
            label1.Size = new Size(136, 25);
            label1.TabIndex = 0;
            label1.Text = "IP Remote Host";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(436, 32);
            label2.Name = "label2";
            label2.Size = new Size(44, 25);
            label2.TabIndex = 1;
            label2.Text = "Port";
            // 
            // lb_Message
            // 
            lb_Message.AutoSize = true;
            lb_Message.Location = new Point(30, 150);
            lb_Message.Name = "lb_Message";
            lb_Message.Size = new Size(82, 25);
            lb_Message.TabIndex = 2;
            lb_Message.Text = "Message";
            // 
            // btn_Send
            // 
            btn_Send.Location = new Point(298, 505);
            btn_Send.Name = "btn_Send";
            btn_Send.Size = new Size(112, 34);
            btn_Send.TabIndex = 3;
            btn_Send.Text = "Send";
            btn_Send.UseVisualStyleBackColor = true;
            btn_Send.Click += btn_Send_Click;
            // 
            // tb_IPRemoteHost
            // 
            tb_IPRemoteHost.Location = new Point(30, 63);
            tb_IPRemoteHost.Name = "tb_IPRemoteHost";
            tb_IPRemoteHost.Size = new Size(222, 31);
            tb_IPRemoteHost.TabIndex = 4;
            // 
            // tb_Port
            // 
            tb_Port.Location = new Point(436, 63);
            tb_Port.Name = "tb_Port";
            tb_Port.Size = new Size(218, 31);
            tb_Port.TabIndex = 5;
            // 
            // rtb_Message
            // 
            rtb_Message.Location = new Point(30, 187);
            rtb_Message.Name = "rtb_Message";
            rtb_Message.Size = new Size(624, 302);
            rtb_Message.TabIndex = 6;
            rtb_Message.Text = "";
            // 
            // Bai1UDPClient
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(704, 551);
            Controls.Add(rtb_Message);
            Controls.Add(tb_Port);
            Controls.Add(tb_IPRemoteHost);
            Controls.Add(btn_Send);
            Controls.Add(lb_Message);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Bai1UDPClient";
            Text = "UDPClient";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lb_Message;
        private Button btn_Send;
        private TextBox tb_IPRemoteHost;
        private TextBox tb_Port;
        private RichTextBox rtb_Message;
    }
}
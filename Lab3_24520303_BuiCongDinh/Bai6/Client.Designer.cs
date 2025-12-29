namespace Lab3_24520303_BuiCongDinh.Bai6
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
            rtb_ChatContent = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            tb_YourName = new TextBox();
            btn_Connect = new Button();
            tb_MessageContent = new TextBox();
            label3 = new Label();
            btn_Send = new Button();
            lv_Paticipants = new ListView();
            tb_SeverIP = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // rtb_ChatContent
            // 
            rtb_ChatContent.Location = new Point(27, 25);
            rtb_ChatContent.Name = "rtb_ChatContent";
            rtb_ChatContent.ReadOnly = true;
            rtb_ChatContent.Size = new Size(762, 447);
            rtb_ChatContent.TabIndex = 0;
            rtb_ChatContent.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(820, 25);
            label1.Name = "label1";
            label1.Size = new Size(96, 25);
            label1.TabIndex = 1;
            label1.Text = "Paticipants";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 556);
            label2.Name = "label2";
            label2.Size = new Size(159, 25);
            label2.TabIndex = 3;
            label2.Text = "Nguyễn Văn Mười:";
            // 
            // tb_YourName
            // 
            tb_YourName.Location = new Point(27, 584);
            tb_YourName.Name = "tb_YourName";
            tb_YourName.Size = new Size(304, 31);
            tb_YourName.TabIndex = 4;
            // 
            // btn_Connect
            // 
            btn_Connect.Location = new Point(390, 522);
            btn_Connect.Name = "btn_Connect";
            btn_Connect.Size = new Size(129, 94);
            btn_Connect.TabIndex = 5;
            btn_Connect.Text = "Connect";
            btn_Connect.UseVisualStyleBackColor = true;
            btn_Connect.Click += btn_Connect_Click;
            // 
            // tb_MessageContent
            // 
            tb_MessageContent.Location = new Point(28, 672);
            tb_MessageContent.Name = "tb_MessageContent";
            tb_MessageContent.Size = new Size(474, 31);
            tb_MessageContent.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 644);
            label3.Name = "label3";
            label3.Size = new Size(86, 25);
            label3.TabIndex = 7;
            label3.Text = "Message:";
            // 
            // btn_Send
            // 
            btn_Send.Location = new Point(533, 672);
            btn_Send.Name = "btn_Send";
            btn_Send.Size = new Size(112, 34);
            btn_Send.TabIndex = 9;
            btn_Send.Text = "Send";
            btn_Send.UseVisualStyleBackColor = true;
            btn_Send.Click += btn_Send_Click;
            // 
            // lv_Paticipants
            // 
            lv_Paticipants.FullRowSelect = true;
            lv_Paticipants.Location = new Point(820, 53);
            lv_Paticipants.MultiSelect = false;
            lv_Paticipants.Name = "lv_Paticipants";
            lv_Paticipants.Size = new Size(236, 604);
            lv_Paticipants.TabIndex = 10;
            lv_Paticipants.UseCompatibleStateImageBehavior = false;
            lv_Paticipants.View = View.List;
            lv_Paticipants.ItemSelectionChanged += lv_Paticipants_SelectedItemChanged;
            // 
            // tb_SeverIP
            // 
            tb_SeverIP.Location = new Point(28, 522);
            tb_SeverIP.Name = "tb_SeverIP";
            tb_SeverIP.Size = new Size(150, 31);
            tb_SeverIP.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 494);
            label4.Name = "label4";
            label4.Size = new Size(79, 25);
            label4.TabIndex = 12;
            label4.Text = "Sever IP:";
            // 
            // Client
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 716);
            Controls.Add(label4);
            Controls.Add(tb_SeverIP);
            Controls.Add(lv_Paticipants);
            Controls.Add(btn_Send);
            Controls.Add(label3);
            Controls.Add(tb_MessageContent);
            Controls.Add(btn_Connect);
            Controls.Add(tb_YourName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rtb_ChatContent);
            Name = "Client";
            Text = "Client";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtb_ChatContent;
        private Label label1;
        private Label label2;
        private TextBox tb_YourName;
        private Button btn_Connect;
        private TextBox tb_MessageContent;
        private Label label3;
        private Button btn_Send;
        private ListView lv_Paticipants;
        private TextBox tb_SeverIP;
        private Label label4;
    }
}
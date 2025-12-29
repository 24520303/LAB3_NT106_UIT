namespace Lab3_24520303_BuiCongDinh.Bai4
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
            btn_Book = new Button();
            tb_CustomName = new TextBox();
            cb_FilmName = new ComboBox();
            cb_Room = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tb_SeverIP = new TextBox();
            label6 = new Label();
            btn_Connect = new Button();
            label4 = new Label();
            label5 = new Label();
            cb_TicketClass = new ComboBox();
            cb_Seat = new ComboBox();
            SuspendLayout();
            // 
            // btn_Book
            // 
            btn_Book.Location = new Point(199, 636);
            btn_Book.Name = "btn_Book";
            btn_Book.Size = new Size(112, 34);
            btn_Book.TabIndex = 0;
            btn_Book.Text = "Đặt vé";
            btn_Book.UseVisualStyleBackColor = true;
            btn_Book.Click += btn_Book_Click;
            // 
            // tb_CustomName
            // 
            tb_CustomName.Location = new Point(212, 197);
            tb_CustomName.Name = "tb_CustomName";
            tb_CustomName.Size = new Size(231, 31);
            tb_CustomName.TabIndex = 1;
            // 
            // cb_FilmName
            // 
            cb_FilmName.FormattingEnabled = true;
            cb_FilmName.Location = new Point(212, 281);
            cb_FilmName.Name = "cb_FilmName";
            cb_FilmName.Size = new Size(231, 33);
            cb_FilmName.TabIndex = 2;
            cb_FilmName.SelectedIndexChanged += cb_FilmName_SelectedIndexChanged;
            // 
            // cb_Room
            // 
            cb_Room.FormattingEnabled = true;
            cb_Room.Location = new Point(212, 367);
            cb_Room.Name = "cb_Room";
            cb_Room.Size = new Size(231, 33);
            cb_Room.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 197);
            label1.Name = "label1";
            label1.Size = new Size(105, 25);
            label1.TabIndex = 6;
            label1.Text = "Tên của bạn";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 284);
            label2.Name = "label2";
            label2.Size = new Size(84, 25);
            label2.TabIndex = 7;
            label2.Text = "Tên phim";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(68, 370);
            label3.Name = "label3";
            label3.Size = new Size(110, 25);
            label3.TabIndex = 8;
            label3.Text = "Phòng chiếu";
            // 
            // tb_SeverIP
            // 
            tb_SeverIP.Location = new Point(212, 33);
            tb_SeverIP.Name = "tb_SeverIP";
            tb_SeverIP.Size = new Size(231, 31);
            tb_SeverIP.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(74, 36);
            label6.Name = "label6";
            label6.Size = new Size(75, 25);
            label6.TabIndex = 12;
            label6.Text = "IP Sever";
            // 
            // btn_Connect
            // 
            btn_Connect.Location = new Point(199, 96);
            btn_Connect.Name = "btn_Connect";
            btn_Connect.Size = new Size(112, 34);
            btn_Connect.TabIndex = 13;
            btn_Connect.Text = "Kết nối";
            btn_Connect.UseVisualStyleBackColor = true;
            btn_Connect.Click += btn_Connect_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(74, 464);
            label4.Name = "label4";
            label4.Size = new Size(78, 25);
            label4.TabIndex = 14;
            label4.Text = "Hạng vé";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(68, 560);
            label5.Name = "label5";
            label5.Size = new Size(84, 25);
            label5.TabIndex = 15;
            label5.Text = "Ghế ngồi";
            // 
            // cb_TicketClass
            // 
            cb_TicketClass.FormattingEnabled = true;
            cb_TicketClass.Items.AddRange(new object[] { "Vé vớt", "Vé thường", "Vé VIP" });
            cb_TicketClass.Location = new Point(212, 461);
            cb_TicketClass.Name = "cb_TicketClass";
            cb_TicketClass.Size = new Size(231, 33);
            cb_TicketClass.TabIndex = 16;
            cb_TicketClass.SelectedIndexChanged += cb_TicketClass_SelectedIndexChanged;
            // 
            // cb_Seat
            // 
            cb_Seat.FormattingEnabled = true;
            cb_Seat.Location = new Point(212, 557);
            cb_Seat.Name = "cb_Seat";
            cb_Seat.Size = new Size(231, 33);
            cb_Seat.TabIndex = 17;
            // 
            // Client
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(533, 705);
            Controls.Add(cb_Seat);
            Controls.Add(cb_TicketClass);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btn_Connect);
            Controls.Add(label6);
            Controls.Add(tb_SeverIP);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cb_Room);
            Controls.Add(cb_FilmName);
            Controls.Add(tb_CustomName);
            Controls.Add(btn_Book);
            Name = "Client";
            Text = "Đặt vé";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Book;
        private TextBox tb_CustomName;
        private ComboBox cb_FilmName;
        private ComboBox cb_Room;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tb_SeverIP;
        private Label label6;
        private Button btn_Connect;
        private Label label4;
        private Label label5;
        private ComboBox cb_TicketClass;
        private ComboBox cb_Seat;
    }
}
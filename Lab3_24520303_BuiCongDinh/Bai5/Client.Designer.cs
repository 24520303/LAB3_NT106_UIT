namespace Lab3_24520303_BuiCongDinh.Bai5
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
            lv_Foods = new ListView();
            FoodName = new ColumnHeader();
            Contributor = new ColumnHeader();
            Image = new ColumnHeader();
            pic_Image = new PictureBox();
            groupBox1 = new GroupBox();
            btn_Random = new Button();
            lb_Contributor = new Label();
            lb_FoodName = new Label();
            groupBox2 = new GroupBox();
            btn_Add = new Button();
            tb_ImageLink = new TextBox();
            tb_Contributor = new TextBox();
            tb_FoodName = new TextBox();
            tb_SeverIP = new TextBox();
            btn_Connect = new Button();
            ((System.ComponentModel.ISupportInitialize)pic_Image).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // lv_Foods
            // 
            lv_Foods.Columns.AddRange(new ColumnHeader[] { FoodName, Contributor, Image });
            lv_Foods.Location = new Point(39, 155);
            lv_Foods.Name = "lv_Foods";
            lv_Foods.Size = new Size(723, 407);
            lv_Foods.TabIndex = 0;
            lv_Foods.UseCompatibleStateImageBehavior = false;
            lv_Foods.View = View.Details;
            // 
            // FoodName
            // 
            FoodName.Text = "Tên món ăn";
            FoodName.Width = 240;
            // 
            // Contributor
            // 
            Contributor.Text = "Người đóng góp";
            Contributor.Width = 240;
            // 
            // Image
            // 
            Image.Text = "Link ảnh";
            Image.Width = 240;
            // 
            // pic_Image
            // 
            pic_Image.Location = new Point(58, 30);
            pic_Image.Name = "pic_Image";
            pic_Image.Size = new Size(207, 198);
            pic_Image.SizeMode = PictureBoxSizeMode.StretchImage;
            pic_Image.TabIndex = 1;
            pic_Image.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_Random);
            groupBox1.Controls.Add(lb_Contributor);
            groupBox1.Controls.Add(lb_FoodName);
            groupBox1.Controls.Add(pic_Image);
            groupBox1.Location = new Point(39, 583);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(313, 407);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Hôm nay em muốn đi ăn gì đây?";
            // 
            // btn_Random
            // 
            btn_Random.Location = new Point(97, 341);
            btn_Random.Name = "btn_Random";
            btn_Random.Size = new Size(112, 34);
            btn_Random.TabIndex = 4;
            btn_Random.Text = "Chọn";
            btn_Random.UseVisualStyleBackColor = true;
            btn_Random.Click += btn_Random_Click;
            // 
            // lb_Contributor
            // 
            lb_Contributor.AutoSize = true;
            lb_Contributor.Location = new Point(70, 291);
            lb_Contributor.Name = "lb_Contributor";
            lb_Contributor.Size = new Size(59, 25);
            lb_Contributor.TabIndex = 3;
            lb_Contributor.Text = "label2";
            // 
            // lb_FoodName
            // 
            lb_FoodName.AutoSize = true;
            lb_FoodName.Location = new Point(70, 253);
            lb_FoodName.Name = "lb_FoodName";
            lb_FoodName.Size = new Size(59, 25);
            lb_FoodName.TabIndex = 2;
            lb_FoodName.Text = "label1";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btn_Add);
            groupBox2.Controls.Add(tb_ImageLink);
            groupBox2.Controls.Add(tb_Contributor);
            groupBox2.Controls.Add(tb_FoodName);
            groupBox2.Location = new Point(462, 583);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(300, 407);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thêm món ăn";
            // 
            // btn_Add
            // 
            btn_Add.Location = new Point(101, 341);
            btn_Add.Name = "btn_Add";
            btn_Add.Size = new Size(112, 34);
            btn_Add.TabIndex = 3;
            btn_Add.Text = "Add";
            btn_Add.UseVisualStyleBackColor = true;
            btn_Add.Click += btn_Add_Click;
            // 
            // tb_ImageLink
            // 
            tb_ImageLink.Location = new Point(85, 253);
            tb_ImageLink.Name = "tb_ImageLink";
            tb_ImageLink.Size = new Size(150, 31);
            tb_ImageLink.TabIndex = 2;
            // 
            // tb_Contributor
            // 
            tb_Contributor.Location = new Point(85, 164);
            tb_Contributor.Name = "tb_Contributor";
            tb_Contributor.Size = new Size(150, 31);
            tb_Contributor.TabIndex = 1;
            // 
            // tb_FoodName
            // 
            tb_FoodName.Location = new Point(85, 85);
            tb_FoodName.Name = "tb_FoodName";
            tb_FoodName.Size = new Size(150, 31);
            tb_FoodName.TabIndex = 0;
            // 
            // tb_SeverIP
            // 
            tb_SeverIP.Location = new Point(39, 54);
            tb_SeverIP.Name = "tb_SeverIP";
            tb_SeverIP.Size = new Size(296, 31);
            tb_SeverIP.TabIndex = 4;
            // 
            // btn_Connect
            // 
            btn_Connect.Location = new Point(382, 54);
            btn_Connect.Name = "btn_Connect";
            btn_Connect.Size = new Size(112, 34);
            btn_Connect.TabIndex = 5;
            btn_Connect.Text = "Kết nối";
            btn_Connect.UseVisualStyleBackColor = true;
            btn_Connect.Click += btn_Connect_Click;
            // 
            // Client
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(806, 1018);
            Controls.Add(btn_Connect);
            Controls.Add(tb_SeverIP);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lv_Foods);
            Name = "Client";
            Text = "Client";
            ((System.ComponentModel.ISupportInitialize)pic_Image).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lv_Foods;
        private ColumnHeader FoodName;
        private ColumnHeader Contributor;
        private ColumnHeader Image;
        private PictureBox pic_Image;
        private GroupBox groupBox1;
        private Label lb_Contributor;
        private Label lb_FoodName;
        private Button btn_Random;
        private GroupBox groupBox2;
        private Button btn_Add;
        private TextBox tb_ImageLink;
        private TextBox tb_Contributor;
        private TextBox tb_FoodName;
        private TextBox tb_SeverIP;
        private Button btn_Connect;
    }
}
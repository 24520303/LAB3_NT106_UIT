namespace Lab3_24520303_BuiCongDinh
{
    partial class Menu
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
            btn_Bai1 = new Button();
            btn_Bai3 = new Button();
            btn_Bai2 = new Button();
            btn_Bai4 = new Button();
            btn_Bai5 = new Button();
            btn_Bai6 = new Button();
            SuspendLayout();
            // 
            // btn_Bai1
            // 
            btn_Bai1.Location = new Point(85, 65);
            btn_Bai1.Name = "btn_Bai1";
            btn_Bai1.Size = new Size(112, 34);
            btn_Bai1.TabIndex = 0;
            btn_Bai1.Text = "Bài 1";
            btn_Bai1.UseVisualStyleBackColor = true;
            btn_Bai1.Click += btn_Bai1_Click;
            // 
            // btn_Bai3
            // 
            btn_Bai3.Location = new Point(596, 65);
            btn_Bai3.Name = "btn_Bai3";
            btn_Bai3.Size = new Size(112, 34);
            btn_Bai3.TabIndex = 1;
            btn_Bai3.Text = "Bài 3";
            btn_Bai3.UseVisualStyleBackColor = true;
            btn_Bai3.Click += btn_Bai3_Click;
            // 
            // btn_Bai2
            // 
            btn_Bai2.Location = new Point(347, 65);
            btn_Bai2.Name = "btn_Bai2";
            btn_Bai2.Size = new Size(112, 34);
            btn_Bai2.TabIndex = 2;
            btn_Bai2.Text = "Bài 2";
            btn_Bai2.UseVisualStyleBackColor = true;
            btn_Bai2.Click += btn_Bai2_Click;
            // 
            // btn_Bai4
            // 
            btn_Bai4.Location = new Point(85, 212);
            btn_Bai4.Name = "btn_Bai4";
            btn_Bai4.Size = new Size(112, 34);
            btn_Bai4.TabIndex = 3;
            btn_Bai4.Text = "Bài 4";
            btn_Bai4.UseVisualStyleBackColor = true;
            btn_Bai4.Click += btn_Bai4_Click;
            // 
            // btn_Bai5
            // 
            btn_Bai5.Location = new Point(347, 212);
            btn_Bai5.Name = "btn_Bai5";
            btn_Bai5.Size = new Size(112, 34);
            btn_Bai5.TabIndex = 4;
            btn_Bai5.Text = "Bài 5";
            btn_Bai5.UseVisualStyleBackColor = true;
            btn_Bai5.Click += btn_Bai5_Click;
            // 
            // btn_Bai6
            // 
            btn_Bai6.Location = new Point(596, 212);
            btn_Bai6.Name = "btn_Bai6";
            btn_Bai6.Size = new Size(112, 34);
            btn_Bai6.TabIndex = 5;
            btn_Bai6.Text = "Bài 6";
            btn_Bai6.UseVisualStyleBackColor = true;
            btn_Bai6.Click += btn_Bai6_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 332);
            Controls.Add(btn_Bai6);
            Controls.Add(btn_Bai5);
            Controls.Add(btn_Bai4);
            Controls.Add(btn_Bai2);
            Controls.Add(btn_Bai3);
            Controls.Add(btn_Bai1);
            Name = "Menu";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_Bai1;
        private Button btn_Bai3;
        private Button btn_Bai2;
        private Button btn_Bai4;
        private Button btn_Bai5;
        private Button btn_Bai6;
    }
}

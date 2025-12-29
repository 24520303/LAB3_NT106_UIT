namespace Lab3_24520303_BuiCongDinh.Bai4
{
    partial class Sever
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
            btn_ReadInfo = new Button();
            btn_WriteInfo = new Button();
            rtb_CustomInfo = new RichTextBox();
            btn_Start = new Button();
            btn_End = new Button();
            SuspendLayout();
            // 
            // btn_ReadInfo
            // 
            btn_ReadInfo.Location = new Point(45, 33);
            btn_ReadInfo.Name = "btn_ReadInfo";
            btn_ReadInfo.Size = new Size(154, 34);
            btn_ReadInfo.TabIndex = 0;
            btn_ReadInfo.Text = "Đọc thông tin";
            btn_ReadInfo.UseVisualStyleBackColor = true;
            btn_ReadInfo.Click += btn_ReadInfo_Click;
            // 
            // btn_WriteInfo
            // 
            btn_WriteInfo.Location = new Point(45, 118);
            btn_WriteInfo.Name = "btn_WriteInfo";
            btn_WriteInfo.Size = new Size(154, 34);
            btn_WriteInfo.TabIndex = 1;
            btn_WriteInfo.Text = "Ghi thông tin";
            btn_WriteInfo.UseVisualStyleBackColor = true;
            btn_WriteInfo.Click += btn_WriteInfo_Click;
            // 
            // rtb_CustomInfo
            // 
            rtb_CustomInfo.Location = new Point(259, 35);
            rtb_CustomInfo.Name = "rtb_CustomInfo";
            rtb_CustomInfo.ReadOnly = true;
            rtb_CustomInfo.Size = new Size(496, 379);
            rtb_CustomInfo.TabIndex = 2;
            rtb_CustomInfo.Text = "";
            // 
            // btn_Start
            // 
            btn_Start.Location = new Point(795, 35);
            btn_Start.Name = "btn_Start";
            btn_Start.Size = new Size(186, 34);
            btn_Start.TabIndex = 3;
            btn_Start.Text = "Bắt đầu bán vé";
            btn_Start.UseVisualStyleBackColor = true;
            btn_Start.Click += btn_Start_Click;
            // 
            // btn_End
            // 
            btn_End.Location = new Point(795, 118);
            btn_End.Name = "btn_End";
            btn_End.Size = new Size(186, 34);
            btn_End.TabIndex = 4;
            btn_End.Text = "Kết thúc bán vé";
            btn_End.UseVisualStyleBackColor = true;
            btn_End.Click += btn_End_Click;
            // 
            // Sever
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1007, 450);
            Controls.Add(btn_End);
            Controls.Add(btn_Start);
            Controls.Add(rtb_CustomInfo);
            Controls.Add(btn_WriteInfo);
            Controls.Add(btn_ReadInfo);
            Name = "Sever";
            Text = "Sever";
            ResumeLayout(false);
            FormClosing += Sever_FormClosing;
        }      

        #endregion

        private Button btn_ReadInfo;
        private Button btn_WriteInfo;
        private RichTextBox rtb_CustomInfo;
        private Button btn_Start;
        private Button btn_End;
    }
}
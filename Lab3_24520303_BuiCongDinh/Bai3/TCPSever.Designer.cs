namespace Lab3_24520303_BuiCongDinh.Bai3
{
    partial class TCPSever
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
            btn_Listen = new Button();
            lv_Content = new ListView();
            SuspendLayout();
            // 
            // btn_Listen
            // 
            btn_Listen.Location = new Point(45, 25);
            btn_Listen.Name = "btn_Listen";
            btn_Listen.Size = new Size(112, 34);
            btn_Listen.TabIndex = 0;
            btn_Listen.Text = "Listen";
            btn_Listen.UseVisualStyleBackColor = true;
            btn_Listen.Click += btn_Listen_Click_1;
            // 
            // lv_Content
            // 
            lv_Content.Location = new Point(45, 89);
            lv_Content.Name = "lv_Content";
            lv_Content.Size = new Size(708, 328);
            lv_Content.TabIndex = 1;
            lv_Content.UseCompatibleStateImageBehavior = false;
            lv_Content.View = View.List;
            // 
            // TCPSever
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lv_Content);
            Controls.Add(btn_Listen);
            Name = "TCPSever";
            Text = "TCPSever";
            ResumeLayout(false);
            FormClosing += TCPSever_FormClosing;
        }

        #endregion

        private Button btn_Listen;
        private ListView lv_Content;
    }
}
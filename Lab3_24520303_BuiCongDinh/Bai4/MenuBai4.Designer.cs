namespace Lab3_24520303_BuiCongDinh.Bai4
{
    partial class MenuBai4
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
            btn_OpenSever = new Button();
            btn_OpenClient = new Button();
            SuspendLayout();
            // 
            // btn_OpenSever
            // 
            btn_OpenSever.Location = new Point(136, 58);
            btn_OpenSever.Name = "btn_OpenSever";
            btn_OpenSever.Size = new Size(168, 34);
            btn_OpenSever.TabIndex = 0;
            btn_OpenSever.Text = "Open Sever";
            btn_OpenSever.UseVisualStyleBackColor = true;
            btn_OpenSever.Click += btn_OpenSever_Click;
            // 
            // btn_OpenClient
            // 
            btn_OpenClient.Location = new Point(136, 140);
            btn_OpenClient.Name = "btn_OpenClient";
            btn_OpenClient.Size = new Size(168, 34);
            btn_OpenClient.TabIndex = 1;
            btn_OpenClient.Text = "Open Client";
            btn_OpenClient.UseVisualStyleBackColor = true;
            btn_OpenClient.Click += btn_OpenClient_Click;
            // 
            // MenuBai4
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 240);
            Controls.Add(btn_OpenClient);
            Controls.Add(btn_OpenSever);
            Name = "MenuBai4";
            Text = "Bai4_24520303_BuiCongDinh";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_OpenSever;
        private Button btn_OpenClient;
    }
}
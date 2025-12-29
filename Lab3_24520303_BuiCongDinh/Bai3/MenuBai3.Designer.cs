namespace Lab3_24520303_BuiCongDinh.Bai3
{
    partial class MenuBai3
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
            btn_OpenTCPSever = new Button();
            btn_OpenNewTCPClient = new Button();
            SuspendLayout();
            // 
            // btn_OpenTCPSever
            // 
            btn_OpenTCPSever.Location = new Point(139, 47);
            btn_OpenTCPSever.Name = "btn_OpenTCPSever";
            btn_OpenTCPSever.Size = new Size(196, 34);
            btn_OpenTCPSever.TabIndex = 0;
            btn_OpenTCPSever.Text = "Open TCP Sever";
            btn_OpenTCPSever.UseVisualStyleBackColor = true;
            btn_OpenTCPSever.Click += btn_OpenTCPSever_Click;
            // 
            // btn_OpenNewTCPClient
            // 
            btn_OpenNewTCPClient.Location = new Point(139, 133);
            btn_OpenNewTCPClient.Name = "btn_OpenNewTCPClient";
            btn_OpenNewTCPClient.Size = new Size(196, 34);
            btn_OpenNewTCPClient.TabIndex = 1;
            btn_OpenNewTCPClient.Text = "Open new TCP Client";
            btn_OpenNewTCPClient.UseVisualStyleBackColor = true;
            btn_OpenNewTCPClient.Click += btn_OpenNewTCPClient_Click;
            // 
            // MenuBai3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 224);
            Controls.Add(btn_OpenNewTCPClient);
            Controls.Add(btn_OpenTCPSever);
            Name = "MenuBai3";
            Text = "Bai3_24520303_BuiCongDinh";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_OpenTCPSever;
        private Button btn_OpenNewTCPClient;
    }
}
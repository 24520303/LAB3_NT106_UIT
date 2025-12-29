namespace Lab3_24520303_BuiCongDinh.Bai1
{
    partial class MenuBai1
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
            btn_UDPClient = new Button();
            btn_UDPSever = new Button();
            SuspendLayout();
            // 
            // btn_UDPClient
            // 
            btn_UDPClient.Location = new Point(100, 86);
            btn_UDPClient.Name = "btn_UDPClient";
            btn_UDPClient.Size = new Size(112, 34);
            btn_UDPClient.TabIndex = 0;
            btn_UDPClient.Text = "UDP Client";
            btn_UDPClient.UseVisualStyleBackColor = true;
            btn_UDPClient.Click += btn_UDPClient_Click;
            // 
            // btn_UDPSever
            // 
            btn_UDPSever.Location = new Point(351, 86);
            btn_UDPSever.Name = "btn_UDPSever";
            btn_UDPSever.Size = new Size(112, 34);
            btn_UDPSever.TabIndex = 1;
            btn_UDPSever.Text = "UDP Sever";
            btn_UDPSever.UseVisualStyleBackColor = true;
            btn_UDPSever.Click += btn_UDPSever_Click;
            // 
            // MenuBai1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(587, 219);
            Controls.Add(btn_UDPSever);
            Controls.Add(btn_UDPClient);
            Name = "MenuBai1";
            Text = "MenuBai1_24520303_BuiCongDinh";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_UDPClient;
        private Button btn_UDPSever;
    }
}
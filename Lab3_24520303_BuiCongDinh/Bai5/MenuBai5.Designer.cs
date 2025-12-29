namespace Lab3_24520303_BuiCongDinh.Bai5
{
    partial class MenuBai5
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
            btn_Sever = new Button();
            btn_Client = new Button();
            SuspendLayout();
            // 
            // btn_Sever
            // 
            btn_Sever.Location = new Point(112, 85);
            btn_Sever.Name = "btn_Sever";
            btn_Sever.Size = new Size(112, 34);
            btn_Sever.TabIndex = 0;
            btn_Sever.Text = "Sever";
            btn_Sever.UseVisualStyleBackColor = true;
            btn_Sever.Click += btn_Sever_Click;
            // 
            // btn_Client
            // 
            btn_Client.Location = new Point(337, 85);
            btn_Client.Name = "btn_Client";
            btn_Client.Size = new Size(112, 34);
            btn_Client.TabIndex = 1;
            btn_Client.Text = "Client";
            btn_Client.UseVisualStyleBackColor = true;
            btn_Client.Click += btn_Client_Click;
            // 
            // MenuBai5
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 203);
            Controls.Add(btn_Client);
            Controls.Add(btn_Sever);
            Name = "MenuBai5";
            Text = "MenuBai5";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_Sever;
        private Button btn_Client;
    }
}
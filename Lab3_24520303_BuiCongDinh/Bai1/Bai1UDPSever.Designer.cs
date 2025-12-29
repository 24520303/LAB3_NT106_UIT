namespace Lab3_24520303_BuiCongDinh.Bai1
{
    partial class Bai1UDPSever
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
            label1 = new Label();
            label3 = new Label();
            tb_Port = new TextBox();
            btn_Listen = new Button();
            listv_ReceivedMessage = new ListView();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 34);
            label1.Name = "label1";
            label1.Size = new Size(44, 25);
            label1.TabIndex = 0;
            label1.Text = "Port";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 183);
            label3.Name = "label3";
            label3.Size = new Size(156, 25);
            label3.TabIndex = 2;
            label3.Text = "Received Message";
            // 
            // tb_Port
            // 
            tb_Port.Location = new Point(30, 73);
            tb_Port.Name = "tb_Port";
            tb_Port.Size = new Size(198, 31);
            tb_Port.TabIndex = 3;
            // 
            // btn_Listen
            // 
            btn_Listen.Location = new Point(601, 70);
            btn_Listen.Name = "btn_Listen";
            btn_Listen.Size = new Size(112, 34);
            btn_Listen.TabIndex = 4;
            btn_Listen.Text = "Listen";
            btn_Listen.UseVisualStyleBackColor = true;
            btn_Listen.Click += btn_Listen_Click;
            // 
            // listv_ReceivedMessage
            // 
            listv_ReceivedMessage.Location = new Point(30, 226);
            listv_ReceivedMessage.Name = "listv_ReceivedMessage";
            listv_ReceivedMessage.Size = new Size(730, 245);
            listv_ReceivedMessage.TabIndex = 5;
            listv_ReceivedMessage.UseCompatibleStateImageBehavior = false;
            listv_ReceivedMessage.View = View.List;
            // 
            // Bai1UDPSever
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 503);
            Controls.Add(listv_ReceivedMessage);
            Controls.Add(btn_Listen);
            Controls.Add(tb_Port);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "Bai1UDPSever";
            Text = "Bai1UDPSever";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label3;
        private TextBox tb_Port;
        private Button btn_Listen;
        private ListView listv_ReceivedMessage;
    }
}
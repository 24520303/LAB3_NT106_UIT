namespace Lab3_24520303_BuiCongDinh.Bai6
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
            rtb_ChatContent = new RichTextBox();
            btn_Listen = new Button();
            SuspendLayout();
            // 
            // rtb_ChatContent
            // 
            rtb_ChatContent.Location = new Point(30, 77);
            rtb_ChatContent.Name = "rtb_ChatContent";
            rtb_ChatContent.ReadOnly = true;
            rtb_ChatContent.Size = new Size(734, 441);
            rtb_ChatContent.TabIndex = 0;
            rtb_ChatContent.Text = "";
            // 
            // btn_Listen
            // 
            btn_Listen.Location = new Point(652, 23);
            btn_Listen.Name = "btn_Listen";
            btn_Listen.Size = new Size(112, 34);
            btn_Listen.TabIndex = 1;
            btn_Listen.Text = "Listen";
            btn_Listen.UseVisualStyleBackColor = true;
            btn_Listen.Click += btn_Listen_Click;
            // 
            // Sever
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 542);
            Controls.Add(btn_Listen);
            Controls.Add(rtb_ChatContent);
            Name = "Sever";
            Text = "Sever";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox rtb_ChatContent;
        private Button btn_Listen;
    }
}
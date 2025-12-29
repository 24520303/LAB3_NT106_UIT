namespace Lab3_24520303_BuiCongDinh.Bai5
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
            btn_Listen = new Button();
            btn_End = new Button();
            SuspendLayout();
            // 
            // btn_Listen
            // 
            btn_Listen.Location = new Point(66, 48);
            btn_Listen.Name = "btn_Listen";
            btn_Listen.Size = new Size(112, 34);
            btn_Listen.TabIndex = 0;
            btn_Listen.Text = "Listen";
            btn_Listen.UseVisualStyleBackColor = true;
            btn_Listen.Click += btn_Listen_Click;
            // 
            // btn_End
            // 
            btn_End.Location = new Point(67, 132);
            btn_End.Name = "btn_End";
            btn_End.Size = new Size(112, 34);
            btn_End.TabIndex = 1;
            btn_End.Text = "End";
            btn_End.UseVisualStyleBackColor = true;
            btn_End.Click += btn_End_Click;
            // 
            // Sever
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(253, 209);
            Controls.Add(btn_End);
            Controls.Add(btn_Listen);
            Name = "Sever";
            Text = "Sever";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_Listen;
        private Button btn_End;
    }
}
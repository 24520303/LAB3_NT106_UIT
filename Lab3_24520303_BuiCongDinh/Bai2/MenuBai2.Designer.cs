namespace Lab3_24520303_BuiCongDinh.Bai2
{
    partial class MenuBai2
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
            listView = new ListView();
            SuspendLayout();
            // 
            // btn_Listen
            // 
            btn_Listen.Location = new Point(38, 32);
            btn_Listen.Name = "btn_Listen";
            btn_Listen.Size = new Size(112, 34);
            btn_Listen.TabIndex = 0;
            btn_Listen.Text = "Listen";
            btn_Listen.UseVisualStyleBackColor = true;
            btn_Listen.Click += btn_Listen_Click;
            // 
            // listView
            // 
            listView.Location = new Point(38, 105);
            listView.Name = "listView";
            listView.Size = new Size(714, 359);
            listView.TabIndex = 1;
            listView.UseCompatibleStateImageBehavior = false;
            listView.View = View.List;
            // 
            // MenuBai2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 510);
            Controls.Add(listView);
            Controls.Add(btn_Listen);
            Name = "MenuBai2";
            Text = "Bai2_24520303_BuiCongDinh";
            FormClosing += MenuBai2_FormClosing;
            ResumeLayout(false);
        }

        private void MenuBai2_FormClosing1(object sender, FormClosingEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Button btn_Listen;
        private ListView listView;
    }
}
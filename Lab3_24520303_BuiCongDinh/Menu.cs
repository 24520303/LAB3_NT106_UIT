using Lab3_24520303_BuiCongDinh.Bai1;
using Lab3_24520303_BuiCongDinh.Bai2;
using Lab3_24520303_BuiCongDinh.Bai3;
using Lab3_24520303_BuiCongDinh.Bai4;
using Lab3_24520303_BuiCongDinh.Bai5;
using Lab3_24520303_BuiCongDinh.Bai6;


namespace Lab3_24520303_BuiCongDinh
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btn_Bai1_Click(object sender, EventArgs e)
        {
            MenuBai1 f1 = new MenuBai1();
            f1.Show();
        }

        private void btn_Bai2_Click(object sender, EventArgs e)
        {
            MenuBai2 f2 = new MenuBai2();
            f2.Show();
        }

        private void btn_Bai3_Click(object sender, EventArgs e)
        {
            MenuBai3 f3 = new MenuBai3();
            f3.Show();
        }

        private void btn_Bai4_Click(object sender, EventArgs e)
        {
            MenuBai4 f4 = new MenuBai4();
            f4.Show();
        }

        private void btn_Bai5_Click(object sender, EventArgs e)
        {
            MenuBai5 f5 = new MenuBai5();
            f5.Show();
        }

        private void btn_Bai6_Click(object sender, EventArgs e)
        {
            MenuBai6 f6 = new MenuBai6();
            f6.Show();
        }        
    }
}

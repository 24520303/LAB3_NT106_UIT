

namespace Lab3_24520303_BuiCongDinh.Bai6
{
    public partial class MenuBai6 : Form
    {
        public MenuBai6()
        {
            InitializeComponent();
        }

        private void btn_Sever_Click(object sender, EventArgs e)
        {
            Sever sever = new Sever();
            sever.Show();
        }

        private void btn_Client_Click(object sender, EventArgs e)
        {
            Client client = new Client();
            client.Show();
        }
    }
}

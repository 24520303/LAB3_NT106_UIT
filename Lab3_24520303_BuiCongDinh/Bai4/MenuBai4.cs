using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3_24520303_BuiCongDinh.Bai4
{
    public partial class MenuBai4 : Form
    {
        public MenuBai4()
        {
            InitializeComponent();
        }

        private void btn_OpenSever_Click(object sender, EventArgs e)
        {
            Sever sever = new Sever();
            sever.Show();
        }

        private void btn_OpenClient_Click(object sender, EventArgs e)
        {
            Client client = new Client();
            client.Show();
        }
    }
}

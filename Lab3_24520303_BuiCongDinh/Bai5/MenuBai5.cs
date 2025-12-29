using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3_24520303_BuiCongDinh.Bai5
{
    public partial class MenuBai5 : Form
    {
        public MenuBai5()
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

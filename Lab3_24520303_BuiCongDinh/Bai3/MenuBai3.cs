using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3_24520303_BuiCongDinh.Bai3
{
    public partial class MenuBai3 : Form
    {
        public MenuBai3()
        {
            InitializeComponent();
        }

        private void btn_OpenTCPSever_Click(object sender, EventArgs e)
        {
            TCPSever tCPSever = new TCPSever();
            tCPSever.Show();
        }

        private void btn_OpenNewTCPClient_Click(object sender, EventArgs e)
        {
            TCPClient tCPClient = new TCPClient();
            tCPClient.Show();
        }
    }
}

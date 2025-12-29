using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3_24520303_BuiCongDinh.Bai1
{
    public partial class MenuBai1 : Form
    {
        public MenuBai1()
        {
            InitializeComponent();
        }

        private void btn_UDPClient_Click(object sender, EventArgs e)
        {
            Bai1UDPClient bai1UDPClient = new Bai1UDPClient();
            bai1UDPClient.Show();
        }

        private void btn_UDPSever_Click(object sender, EventArgs e)
        {
            Bai1UDPSever bai1UDPSever = new Bai1UDPSever();
            bai1UDPSever.Show();
        }
    }
}
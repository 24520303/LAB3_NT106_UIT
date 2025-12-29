using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3_24520303_BuiCongDinh.Bai1
{
    public partial class Bai1UDPClient : Form
    {
        public Bai1UDPClient()
        {
            InitializeComponent();
        }

        private void btn_Send_Click(object sender, EventArgs e)
        {
            UdpClient udpClient = new UdpClient();
            Byte[] bytes = Encoding.UTF8.GetBytes(rtb_Message.Text);
            udpClient.Send(bytes, bytes.Length, tb_IPRemoteHost.Text, int.Parse(tb_Port.Text));
        }
    }
}

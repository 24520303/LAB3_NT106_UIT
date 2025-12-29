using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab3_24520303_BuiCongDinh.Bai1
{
    public partial class Bai1UDPSever : Form
    {
        public Bai1UDPSever()
        {
            InitializeComponent();
        }

        private async void btn_Listen_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(tb_Port.Text);

                await Task.Run(() =>
                {
                    using (UdpClient udpClient = new UdpClient(port))
                    {
                        while (true)
                        {
                            IPEndPoint RemoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);
                            Byte[] receiveBytes = udpClient.Receive(ref RemoteIpEndPoint);
                            string returnData = Encoding.UTF8.GetString(receiveBytes);
                            string mess = RemoteIpEndPoint.Address.ToString() + ":" + returnData;

                            // Thread-safe UI update
                            BeginInvoke(new Action(() =>
                                listv_ReceivedMessage.Items.Add(mess)));
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }
    }
}

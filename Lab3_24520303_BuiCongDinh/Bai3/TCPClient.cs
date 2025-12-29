using System.Text;
using System.Net;
using System.Net.Sockets;

namespace Lab3_24520303_BuiCongDinh.Bai3
{
    public partial class TCPClient : Form
    {
        private Socket tCPClient;
        private bool isConnected = false;

        public TCPClient()
        {
            InitializeComponent();
        }

        private async void btn_Connect_Click(object sender, EventArgs e)
        {
            string ip = "192.168.0.112";
            int port = 8080;

            try
            {
                tCPClient = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                await tCPClient.ConnectAsync(new IPEndPoint(IPAddress.Parse(ip), port));

                isConnected = true;
                MessageBox.Show($"Kết nối thành công đến {ip}:{port}");
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}");
            }
        }

        private async void btn_Send_Click(object sender, EventArgs e)
        {
            if (!isConnected || tCPClient == null || !tCPClient.Connected)
            {
                MessageBox.Show("Chưa kết nối server.");
                return;
            }

            string message = rtb_Content.Text.Trim();
            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Tin nhắn trống.");
                return;
            }

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(message + "\n");
                await tCPClient.SendAsync(data, SocketFlags.None);
                rtb_Content.Clear();
            }

            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi: " + ex.Message);
            }
        }

        private void btn_Disconnect_Click(object sender, EventArgs e)
        {
            isConnected = false;
            tCPClient?.Close();
        }

        private void TCPClient_FormClosing(object sender, FormClosingEventArgs e)
        {
            btn_Disconnect_Click(sender, e);
        }
    }
}

using Newtonsoft.Json;
using System.Net.Sockets;
using System.Text;
using System.Net;

namespace Lab3_24520303_BuiCongDinh.Bai6
{
    public partial class Sever : Form
    {
        private TcpListener listener {  get; set; }
        private Dictionary<string, TcpClient> clients {  get; set; }

        public Sever()
        {
            InitializeComponent();

            listener = new TcpListener(IPAddress.Any, 8080);
            clients = new();
        }

        private async void btn_Listen_Click(object sender, EventArgs e)
        {
            try
            {
                listener.Start();

                while (true)
                {
                    TcpClient client = await listener.AcceptTcpClientAsync();
                    _ = HandleClientAsync(client);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}");
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            NetworkStream ns = client.GetStream();
            byte[] buffer = new byte[4096];
            string name = "";

            try
            {
                while (true)
                {
                    int len = await ns.ReadAsync(buffer);
                    if (len == 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, len);
                    var p = msg.Split('|');

                    switch (p[0])
                    {
                        case "JOIN":
                            name = p[1];
                            clients[name] = client;
                            rtb_ChatContent.AppendText($"{p[1]} joined the group\r\n");
                            await BroadcastAsync($"MSG|SYSTEM|{name} joined the group");
                            await SendUsersAsync();
                            break;

                        case "MSG":
                            rtb_ChatContent.AppendText($"{p[1]}: {p[2]}\r\n");
                            await BroadcastAsync(msg);
                            break;

                        case "PM":
                            rtb_ChatContent.AppendText($"[Private] {p[1]}: {p[2]}\r\n");
                            await SendPrivateAsync(p[1], p[2], p[3]);
                            break;
                    }
                }
            }

            finally
            {
                if (name != "")
                {
                    clients.Remove(name);
                    await BroadcastAsync($"MSG|SYSTEM|{name} left the group");
                    await SendUsersAsync();
                }
                client.Close();
            }
        }

        private async Task BroadcastAsync(string msg)
        {
            byte[] data = Encoding.UTF8.GetBytes(msg);
            foreach (var c in clients.Values)
                await c.GetStream().WriteAsync(data);
        }

        private async Task SendPrivateAsync(string from, string to, string content)
        {
            if (clients.ContainsKey(to))
            {
                string msg = $"PM|{from}|{content}";
                await clients[to].GetStream()
                    .WriteAsync(Encoding.UTF8.GetBytes(msg));
            }
        }

        private async Task SendUsersAsync()
        {
            string users = string.Join(",", clients.Keys);
            await BroadcastAsync($"USERS|{users}");
        }
    }
}

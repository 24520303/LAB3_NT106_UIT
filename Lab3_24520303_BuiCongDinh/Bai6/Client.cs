using Newtonsoft.Json;
using System.Net.Sockets;
using System.Text;

namespace Lab3_24520303_BuiCongDinh.Bai6
{
    public partial class Client : Form
    {
        TcpClient client { get; set; }
        NetworkStream ns { get; set; }
        string myName { get; set; }
        string severIP { get; set; }
        string privateTo { get; set; }
        Dictionary<string, string> chatContent { get; set; }

        public Client()
        {
            InitializeComponent();

            client = new();
            lv_Paticipants.Items.Add("Alls");
            privateTo = "Alls";
            chatContent = new();
            chatContent.Add("Alls", "Chat with Alls \r\n");
            rtb_ChatContent.AppendText("Chat with Alls \r\n");
        }

        private async void btn_Connect_Click(object sender, EventArgs e)
        {
            try
            {
                myName = tb_YourName.Text.Trim();
                severIP = tb_SeverIP.Text.Trim();

                if (string.IsNullOrEmpty(myName) || string.IsNullOrEmpty(severIP))
                {
                    throw new Exception("Nhập đầy đủ thông tin.");
                }

                await client.ConnectAsync(severIP, 8080);
                ns = client.GetStream();

                await SendAsync($"JOIN|{myName}");
                btn_Connect.Enabled = false;

                _ = ReceiveAsync();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}");
            }
        }

        private async void btn_Send_Click(object sender, EventArgs e)
        {
            if (tb_MessageContent.Text == "") return;

            if (privateTo == "Alls")          
                await SendAsync($"MSG|{myName}|{tb_MessageContent.Text}");            
                
            else
            {
                await SendAsync($"PM|{myName}|{privateTo}|{tb_MessageContent.Text}");
                chatContent[privateTo] += $"{myName}: {tb_MessageContent.Text} \r\n";
                rtb_ChatContent.AppendText($"{myName}: {tb_MessageContent.Text} \r\n");
            }
                
            tb_MessageContent.Clear();
        }

        private async Task ReceiveAsync()
        {
            byte[] buffer = new byte[4096];

            while (true)
            {
                int len = await ns.ReadAsync(buffer);
                if (len == 0) break;

                string msg = Encoding.UTF8.GetString(buffer, 0, len);
                HandleMessage(msg);
            }
        }

        void HandleMessage(string msg)
        {
            var p = msg.Split('|');

            switch (p[0])
            {
                case "MSG":
                    chatContent["Alls"] += $"{p[1]}: {p[2]}\r\n";
                    if (privateTo == "Alls")
                        rtb_ChatContent.AppendText($"{p[1]}: {p[2]}\r\n");
                    break;

                case "PM":
                    chatContent[p[1]] += $"{p[1]}: {p[2]}\r\n";
                    if (privateTo == p[1])
                        rtb_ChatContent.AppendText($"{p[1]}: {p[2]}\r\n");
                    break;

                case "USERS":
                    foreach (var u in p[1].Split(','))
                        if (u != myName)  
                        {                           
                            if (chatContent.ContainsKey(u))
                            {
                                lv_Paticipants.Items.RemoveByKey(u);
                                chatContent.Remove(u);
                            }

                            else
                            {
                                lv_Paticipants.Items.Add(u);
                                chatContent.Add(u, $"Chat with {u} \r\n");
                            }
                        }
                    break;
            }
        }

        private async Task SendAsync(string msg)
        {
            byte[] data = Encoding.UTF8.GetBytes(msg);
            await ns.WriteAsync(data);            
        }

        private void lv_Paticipants_SelectedItemChanged(object sender, EventArgs e)
        {
            privateTo = lv_Paticipants.SelectedItems[0].Text;
            rtb_ChatContent.Text = chatContent[privateTo];           
        }
    }
}

using Newtonsoft.Json;
using System.Net.Sockets;
using System.Windows.Forms;


namespace Lab3_24520303_BuiCongDinh.Bai5
{
    public partial class Client : Form
    {

        List<Food> foods;

        TcpClient client;
        NetworkStream stream;
        bool isConnected;

        public Client()
        {
            InitializeComponent();

            foods = new List<Food>();
            client = new TcpClient();
            isConnected = false;
        }

        private async void btn_Connect_Click(object sender, EventArgs e)
        {
            btn_Connect.Enabled = false;
            string ip = tb_SeverIP.Text.Trim();

            await client.ConnectAsync(ip, 8080);
            MessageBox.Show($"Kết nối thành công đến {ip}:8080");
            stream = client.GetStream();
            isConnected = true;

            // Bắt đầu lắng nghe messages
            _ = Task.Run(ReceiveMessagesAsync);
        }

        private async Task ReceiveMessagesAsync()
        {
            try
            {
                while (isConnected && client.Connected)
                {
                    // Đọc độ dài dữ liệu (4 bytes) - đảm bảo đọc đủ 4 bytes
                    byte[] lengthBuffer = new byte[4];
                    int bytesRead = await ReadExactAsync(stream, lengthBuffer, 0, 4);

                    if (bytesRead < 4) break;

                    int dataLength = BitConverter.ToInt32(lengthBuffer, 0);

                    // Sanity check
                    if (dataLength <= 0 || dataLength > 10_000_000)
                    {
                        // invalid length -> ngắt kết nối để tránh OOM / lỗi
                        break;
                    }

                    // Đọc dữ liệu JSON
                    byte[] dataBuffer = new byte[dataLength];
                    int totalBytesRead = await ReadExactAsync(stream, dataBuffer, 0, dataLength);

                    if (totalBytesRead < dataLength) break;

                    // Defensive: Deserialize trong try/catch vì dữ liệu có thể hỏng
                    try
                    {
                        var message = JsonHelper.DeserializeFromBytes<Message>(dataBuffer);

                        if (message != null)
                        {
                            HandleReceivedMessage(message);
                        }
                        else
                        {
                            // Nếu Deserialize trả về null, log để debug
                            MessageBox.Show("Receive error: Received message could not be deserialized (null).");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Receive error (deserialize): {ex.Message}");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Receive error: {ex.Message}");
            }
            finally
            {
                Disconnect();
            }
        }

        private async Task<int> ReadExactAsync(NetworkStream s, byte[] buffer, int offset, int count)
        {
            int total = 0;
            while (total < count)
            {
                int read = await s.ReadAsync(buffer, offset + total, count - total);
                if (read == 0) return total; // stream closed
                total += read;
            }
            return total;
        }

        private void HandleReceivedMessage(Message message)
        {
            switch (message.Type)
            {
                case "INITIAL_DATA":
                    if (string.IsNullOrEmpty(message.Data))
                    {
                        MessageBox.Show("Received INITIAL_DATA but Data is empty.");
                        break;
                    }

                    List<Food>? temp = null;
                    try
                    {
                        temp = JsonConvert.DeserializeObject<List<Food>>(message.Data);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error parsing film list: {ex.Message}");
                        break;
                    }

                    if (temp != null)
                    {
                        foods = temp;

                        foreach (var f in foods)
                        {
                            UpdateListView(f);
                        }

                        MessageBox.Show("Nhận dữ liệu thành công!");
                    }
                    break;

                case "ADD_NEW_FOOD":
                    var food = JsonConvert.DeserializeObject<Food>(message.Data);

                    foods.Add(food);
                    UpdateListView(food);

                    break;
            }
        }

        public void Disconnect()
        {
            try
            {
                stream?.Close();
                client?.Close();
            }
            catch { }
        }

        void UpdateListView(Food food)
        {
            var item = new ListViewItem(food.Name);
            item.SubItems.Add(food.Contributor);
            item.SubItems.Add(food.Image);
            lv_Foods.Items.Add(item);
        }

        private async void btn_Add_Click(object sender, EventArgs e)
        {
            string foodName = tb_FoodName.Text;
            string contributor = tb_Contributor.Text;
            string imageLink = tb_ImageLink.Text;
            var food = new Food
            {
                Name = foodName,
                Contributor = contributor,
                Image = imageLink
            };

            var message = new Message
            {
                Type = "ADD_NEW_FOOD",
                Data = JsonConvert.SerializeObject(food)
            };

            await SendMessageAsync(client, message);
        }

        private async Task SendMessageAsync(TcpClient client, Message message)
        {
            try
            {
                // Use JsonHelper.SerializeToBytes so framing (4-byte length prefix) is consistent with client-side JsonHelper.DeserializeFromBytes
                var stream = client.GetStream();
                byte[] packet = JsonHelper.SerializeToBytes(message);

                // Write the full packet (length prefix + data)
                await stream.WriteAsync(packet, 0, packet.Length);
                await stream.FlushAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending message: {ex.Message}");
            }
        }

        private async void btn_Random_Click(object sender, EventArgs e)
        {
            Random ran = new Random();
            int foodIndex = ran.Next(foods.Count);

            lb_FoodName.Text = foods[foodIndex].Name;
            lb_Contributor.Text = foods[foodIndex].Contributor;

            try
            {
                pic_Image.ImageLocation = foods[foodIndex].Image;
                pic_Image.LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải ảnh: " + ex.Message);
            }
        }
    }
}

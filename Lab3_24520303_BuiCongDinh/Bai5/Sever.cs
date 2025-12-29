using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using System.Net;
using System.Net.Sockets;

namespace Lab3_24520303_BuiCongDinh.Bai5
{
    public partial class Sever : Form
    {
        string connectionString = @"Data Source=..\..\..\Bai5\Foods.db";

        List<Food> foods;
        private TcpListener listener { get; set; }
        private List<TcpClient> clients { get; set; }
        bool isRunning;

        public Sever()
        {
            InitializeComponent();

            foods = new List<Food>();
            listener = new TcpListener(IPAddress.Any, 8080);
            clients = new();
            isRunning = false;
        }

        // Lấy dữ liệu từ db
        public void GetAllFoods()
        {
            foods.Clear();

            using var conn = new SqliteConnection(connectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, FoodName, Contributor, Image FROM FOODS";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                foods.Add(new Food
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Contributor = reader.GetString(2),
                    Image = reader.GetString(3)
                });
            }
        }

        void InsertFood(Food food)
        {
            using var conn = new SqliteConnection(connectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText =
                    @"
                INSERT INTO FOODS (FoodName, Contributor, Image)
                VALUES ($name, $contributor, $image)
            ";

            cmd.Parameters.AddWithValue("$name", food.Name);
            cmd.Parameters.AddWithValue("$contributor", food.Contributor);
            cmd.Parameters.AddWithValue("$image", food.Image);

            cmd.ExecuteNonQuery();

            foods.Add(food);
        }

        private async void btn_Listen_Click(object sender, EventArgs e)
        {
            try
            {
                GetAllFoods();
                listener.Start();
                isRunning = true;

                while (isRunning)
                {
                    var client = await listener.AcceptTcpClientAsync();
                    clients.Add(client);

                    _ = Task.Run(() => HandleNewClientAsync(client));
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}");
            }
        }

        private async Task HandleNewClientAsync(TcpClient client)
        {
            var stream = client.GetStream();
            var clientEndpoint = client.Client.RemoteEndPoint;

            try
            {
                // Gửi dữ liệu hiện tại cho client
                await SendCurrentDataToClient(client);

                // Lắng nghe tin nhắn
                await HandleClientMessages(client);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi với client {clientEndpoint}: {ex.Message}. \n\n");
            }

            finally
            {
                clients.Remove(client);
                client.Close();
                MessageBox.Show($"Client {clientEndpoint} đã ngắt kết nối. \n\n");
            }
        }

        private async Task SendCurrentDataToClient(TcpClient client)
        {
            try
            {
                // Gửi dữ liệu ban đầu
                var initialMessage = new Message
                {
                    Type = "INITIAL_DATA",
                    Data = JsonConvert.SerializeObject(foods),
                };

                await SendMessageAsync(client, initialMessage);
                MessageBox.Show($"Sent initial data to {client.Client.RemoteEndPoint}");
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi gửi dữ liệu: {ex.Message}.");
            }
        }

        private async Task HandleClientMessages(TcpClient client)
        {
            var stream = client.GetStream();

            try
            {
                while (client.Connected)
                {
                    // Đọc độ dài dữ liệu
                    byte[] lengthBuffer = new byte[4];
                    int bytesRead = await stream.ReadAsync(lengthBuffer, 0, 4);

                    if (bytesRead == 0) break;

                    int dataLength = BitConverter.ToInt32(lengthBuffer, 0);

                    // Đọc dữ liệu JSON
                    byte[] dataBuffer = new byte[dataLength];
                    int totalBytesRead = 0;

                    while (totalBytesRead < dataLength)
                    {
                        bytesRead = await stream.ReadAsync(dataBuffer, totalBytesRead, dataLength - totalBytesRead);
                        if (bytesRead == 0) break;
                        totalBytesRead += bytesRead;
                    }

                    if (totalBytesRead > 0)
                    {
                        var message = JsonHelper.DeserializeFromBytes<Message>(dataBuffer);

                        if (message.Type == "ADD_NEW_FOOD")
                        {
                            var food = JsonConvert.DeserializeObject<Food>(message.Data);

                            InsertFood(food);

                            await ProcessClientMessage(message);
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi nhận tin nhắn từ client: {ex.Message}");
            }
        }

        private async Task SendMessageAsync(TcpClient client, Message message)
        {
            try
            {
                var stream = client.GetStream();
                byte[] packet = JsonHelper.SerializeToBytes(message);

                await stream.WriteAsync(packet, 0, packet.Length);
                await stream.FlushAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending message: {ex.Message}");
            }
        }

        private async Task ProcessClientMessage(Message message)
        {
            foreach (var c in clients)
            {
                await SendMessageAsync(c, message);                
            }
        }

        private void btn_End_Click(object sender, EventArgs e)
        {
            listener?.Stop();
            clients.Clear();
        }
    }
}

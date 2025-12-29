using Newtonsoft.Json;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace Lab3_24520303_BuiCongDinh.Bai4
{
    public partial class Client : Form
    {
        List<Film> filmList;

        TcpClient client;
        NetworkStream stream;
        bool isConnected;

        public event Action<string> OnMessageReceived;
        public event Action OnConnected;
        public event Action OnDisconnected;

        public Client()
        {
            InitializeComponent();

            filmList = new List<Film>();
            client = new TcpClient();
            isConnected = false;
        }

        private void ClearInfo()
        {
            tb_CustomName.Text = String.Empty;
            cb_FilmName.Text = String.Empty;
            cb_Room.Text = String.Empty;
            cb_Room.Items.Clear();
            cb_TicketClass.Text = String.Empty;
            cb_Seat.Text = String.Empty;
            cb_Seat.Items.Clear();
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

                    List<Film>? films = null;
                    try
                    {
                        films = JsonConvert.DeserializeObject<List<Film>>(message.Data);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error parsing film list: {ex.Message}");
                        break;
                    }

                    if (films != null)
                    {
                        filmList = films;

                        // update UI on UI thread
                        Action updateUi = () =>
                        {
                            cb_FilmName.Items.Clear();
                            foreach (var f in filmList)
                            {
                                cb_FilmName.Items.Add(f.Name ?? string.Empty);
                            }
                        };

                        if (cb_FilmName.InvokeRequired)
                            cb_FilmName.Invoke(updateUi);
                        else
                            updateUi();

                        MessageBox.Show("Nhận dữ liệu thành công!");
                    }
                    break;

                case "BOOK_A_TICKET":
                    var bookInfo = JsonConvert.DeserializeObject<BookingInfo>(message.Data);

                    ClearInfo();
                    filmList[bookInfo.filmIndex].seats[bookInfo.roomIndex][bookInfo.classIndex].RemoveAt(bookInfo.seatIndex);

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

        private void cb_FilmName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_FilmName.SelectedIndex == -1) return;
            int filmIndex = cb_FilmName.SelectedIndex;
            cb_Room.Items.Clear();
            foreach (var room in filmList[filmIndex].rooms)
            {
                cb_Room.Items.Add(room);
            }
        }

        private void cb_TicketClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_TicketClass.SelectedIndex == -1) return;
            int filmIndex = cb_FilmName.SelectedIndex;
            int roomIndex = cb_Room.SelectedIndex;
            int ticketClassIndex = cb_TicketClass.SelectedIndex;
            cb_Seat.Items.Clear();
            foreach (var seat in filmList[filmIndex].seats[roomIndex][ticketClassIndex])
            {
                cb_Seat.Items.Add(seat);
            }
        }

        private async void btn_Book_Click(object sender, EventArgs e)
        {
            string customName = tb_CustomName.Text;
            int filmIndex = cb_FilmName.SelectedIndex;
            int roomIndex = cb_Room.SelectedIndex;
            int ticketClassIndex = cb_TicketClass.SelectedIndex;
            int seatIndex = cb_Seat.SelectedIndex;

            filmList[filmIndex].seats[roomIndex][ticketClassIndex].RemoveAt(seatIndex);
            ClearInfo();

            var bookInfo = new BookingInfo
            {
                customName = customName,
                filmIndex = filmIndex,
                roomIndex = roomIndex,
                classIndex = ticketClassIndex,
                seatIndex = seatIndex
            };

            var message = new Message
            {
                Type = "BOOK_A_TICKET",
                Data = JsonConvert.SerializeObject(bookInfo)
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
    }
}
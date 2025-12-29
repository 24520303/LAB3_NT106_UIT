using Newtonsoft.Json;
using System.Net;
using System.Net.Sockets;
using System.Text;


namespace Lab3_24520303_BuiCongDinh.Bai4
{
    public partial class Sever : Form
    {
        TcpListener listener;
        static List<TcpClient> clients;
        static bool isRunning = false;

        static List<Film> filmList;

        public Sever()
        {
            InitializeComponent();

            listener = new TcpListener(IPAddress.Any, 8080);
            clients = new List<TcpClient>();
            filmList = new List<Film>();
        }

        private void btn_ReadInfo_Click(object sender, EventArgs e)
        {
            filmList.Clear();
            rtb_CustomInfo.Text = String.Empty;

            try
            {
                using (StreamReader sr = new StreamReader(@"..\..\..\Bai4\FileFolder\input.txt"))
                {
                    while (!sr.EndOfStream)
                    {
                        Film f = new Film(sr.ReadLine(), sr.ReadLine(),
                            sr.ReadLine(), sr.ReadLine());
                        filmList.Add(f);
                    }
                }

                if (filmList != null)
                    MessageBox.Show("Đọc file thành công");
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đọc file: {ex.Message}");
                return;
            }
        }

        private void btn_WriteInfo_Click(object sender, EventArgs e)
        {
            var filmIndexList = new (double, int)[filmList.Count];

            for (int i = 0; i < filmList.Count; i++)
            {
                filmIndexList[i].Item1 = filmList[i].revenue;
                filmIndexList[i].Item2 = i;
            }

            Array.Sort(filmIndexList);

            try
            {
                using (StreamWriter sw = new StreamWriter(@"..\..\..\Bai4\FileFolder\output.txt"))
                {
                    for (int i = filmIndexList.Length - 1; i >= 0; i--)
                    {
                        int index = filmIndexList[i].Item2;
                        sw.WriteLine($"Tên phim: {filmList[index].Name}");
                        sw.WriteLine($"Số vé bán ra: {filmList[index].numOfSoldTickets}");
                        sw.WriteLine($"Số vé tồn: {filmList[index].numOfTicketsLeft}");
                        sw.WriteLine($"Tỉ lệ vé bán ra: {1.0 * filmList[index].numOfSoldTickets / filmList[index].numOfTickets}");
                        sw.WriteLine($"Doanh thu: {filmList[index].revenue}");
                        sw.WriteLine($"Thứ hạng: {filmIndexList.Length - i}{Environment.NewLine}");
                    }

                    MessageBox.Show("Ghi file thành công!");
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi ghi file: {ex.Message}");
                return;
            }
        }

        private async void btn_Start_Click(object sender, EventArgs e)
        {
            listener.Start();
            isRunning = true;
            MessageBox.Show("Đã mở kết nối!");

            try
            {
                while (isRunning)
                {
                    var client = await listener.AcceptTcpClientAsync();
                    clients.Add(client);

                    // Xử lý client mới
                    _ = Task.Run(() => HandleNewClientAsync(client));
                }
            }

            catch
            {
            }
        }

        private async Task HandleNewClientAsync(TcpClient client)
        {
            var stream = client.GetStream();
            var clientEndpoint = client.Client.RemoteEndPoint;

            rtb_CustomInfo.Text += "Client mới kết nối \n\n";

            try
            {
                // Gửi dữ liệu hiện tại cho client
                await SendCurrentDataToClient(client);

                // Lắng nghe tin nhắn
                await HandleClientMessages(client);
            }

            catch (Exception ex)
            {
                rtb_CustomInfo.Text += $"Lỗi với client {clientEndpoint}: {ex.Message}. \n\n";
            }

            finally
            {
                clients.Remove(client);
                client.Close();
                rtb_CustomInfo.Text += $"Client {clientEndpoint} đã ngắt kết nối. \n\n";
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
                    Data = JsonConvert.SerializeObject(filmList),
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

                        if (message.Type == "BOOK_A_TICKET")
                        {
                            var bookInfo = JsonConvert.DeserializeObject<BookingInfo>(message.Data);

                            rtb_CustomInfo.Text +=
                                $"Tên khách hàng: {bookInfo.customName} \n" +
                                $"Phim: {filmList[bookInfo.filmIndex].Name} \n" +
                                $"Phòng: {filmList[bookInfo.filmIndex].rooms[bookInfo.roomIndex]} \n" +
                                $"Hạng vé: {filmList[bookInfo.filmIndex].ticketClasses[bookInfo.classIndex]} \n" +
                                $"Chỗ ngồi: {filmList[bookInfo.filmIndex].seats[bookInfo.roomIndex][bookInfo.classIndex][bookInfo.seatIndex]} \n\n";

                            filmList[bookInfo.filmIndex].seats[bookInfo.roomIndex][bookInfo.classIndex].RemoveAt(bookInfo.seatIndex);
                        }

                        await ProcessClientMessage(client, message);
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

        private async Task ProcessClientMessage(TcpClient client, Message message)
        {
            foreach (var c in clients)
            {
                if (c != client)
                {
                    await SendMessageAsync(c, message);
                }
            }
        }

        private void btn_End_Click(object sender, EventArgs e)
        {
            isRunning = false;

            if (listener != null)
            {
                listener.Stop();
            }

            foreach (var c in clients.ToArray())
            {
                try { c.Close(); }
                catch { }
            }

            clients.Clear();
            filmList?.Clear();
        }

        private void Sever_FormClosing(object sender, FormClosingEventArgs e)
        {
            btn_End_Click(sender, e);

            if (clients.Count > 0)
            {
                foreach (var c in clients.ToArray())
                {
                    try { c.Close(); }
                    catch { }
                }

                clients.Clear();
            }

            listener?.Stop();
            filmList?.Clear();
        }
    }
}
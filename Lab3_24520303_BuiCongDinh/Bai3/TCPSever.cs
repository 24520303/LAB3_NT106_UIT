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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab3_24520303_BuiCongDinh.Bai3
{
    public partial class TCPSever : Form
    {
        private Socket listenerSocket;
        private bool isRunning = false;
        public TCPSever()
        {
            InitializeComponent();
        }

        public async Task StartAsync()
        {
            isRunning = true;

            listenerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listenerSocket.Bind(new IPEndPoint(IPAddress.Any, 8080));
            listenerSocket.Listen(10);

            SafeAdd($"Server started on {IPAddress.Any}:8080");

            while (isRunning)
            {
                try
                {
                    // Chờ client kết nối
                    Socket clientSocket = await listenerSocket.AcceptAsync();
                    SafeAdd($"Client connected: {clientSocket.RemoteEndPoint}");

                    _ = HandleClientAsync(clientSocket);
                }
                catch (ObjectDisposedException)
                {
                    break; // Socket đã đóng
                }
                catch (Exception ex)
                {
                    SafeAdd("Accept error: " + ex.Message);
                }
            }
        }

        private async Task HandleClientAsync(Socket clientSocket)
        {
            byte[] buffer = new byte[1024];
            StringBuilder sb = new StringBuilder();

            try
            {
                while (isRunning && clientSocket.Connected)
                {
                    int bytesReceived = await clientSocket.ReceiveAsync(buffer, SocketFlags.None);
                    if (bytesReceived == 0)
                        break; // Client ngắt kết nối

                    sb.Append(Encoding.UTF8.GetString(buffer, 0, bytesReceived));

                    string data = sb.ToString();
                    int newlineIndex;
                    while ((newlineIndex = data.IndexOf('\n')) != -1)
                    {
                        string message = data.Substring(0, newlineIndex).TrimEnd('\r');
                        SafeAdd($"Client: {message}");
                        data = data.Substring(newlineIndex + 1);
                    }

                    sb.Clear();
                    sb.Append(data);
                }
            }
            catch (SocketException ex)
            {
                SafeAdd("Socket error: " + ex.Message);
            }
            catch (Exception ex)
            {
                SafeAdd("Client error: " + ex.Message);
            }
            finally
            {
                clientSocket.Close();
                SafeAdd("Client disconnected.");
            }
        }

        public void Stop()
        {
            isRunning = false;
            listenerSocket?.Close();
            SafeAdd("Server stopped.");
        }

        private void SafeAdd(string text)
        {
            if (lv_Content.InvokeRequired)
            {
                lv_Content.Invoke(new Action(() =>
                {
                    lv_Content.Items.Add(new ListViewItem(text));
                }));
            }
            else
            {
                lv_Content.Items.Add(new ListViewItem(text));
            }
        }

        private void TCPSever_FormClosing(object sender, FormClosingEventArgs e)
        {
            Stop();
        }

        private async void btn_Listen_Click_1(object sender, EventArgs e)
        {
            await StartAsync();
        }
    }
}

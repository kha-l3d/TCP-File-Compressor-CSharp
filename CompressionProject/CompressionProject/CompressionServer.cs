using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace CompressionProject
{
    public class CompressionServer
    {
        private TcpListener tcpListener;
        private bool isServerActive = false;
        private int listenPort;

        public event Action<string> LogMessage;

        public CompressionServer(int port)
        {
            this.listenPort = port;
        }

        public void StartListening()
        {
            tcpListener = new TcpListener(IPAddress.Any, listenPort);
            tcpListener.Start();
            isServerActive = true;
            NotifyLog($"تم تشغيل الخادم، الاستماع على المنفذ: {listenPort}");

            Thread listenerThread = new Thread(AcceptClientsLoop)
            {
                IsBackground = true
            };
            listenerThread.Start();
        }

        public void HaltServer()
        {
            isServerActive = false;
            tcpListener?.Stop();
            NotifyLog("تم إيقاف الخادم.");
        }

        private void AcceptClientsLoop()
        {
            while (isServerActive)
            {
                try
                {
                    TcpClient clientSocket = tcpListener.AcceptTcpClient();
                    string address = ((IPEndPoint)clientSocket.Client.RemoteEndPoint).Address.ToString();
                    NotifyLog($"تم الاتصال من قبل عميل جديد: {address}");

                    Thread clientThread = new Thread(() => ProcessClientRequest(clientSocket, address))
                    {
                        IsBackground = true
                    };
                    clientThread.Start();
                }
                catch
                {
                    if (isServerActive) NotifyLog("فشل في قبول اتصال جديد.");
                }
            }
        }

        private void ProcessClientRequest(TcpClient client, string address)
        {
            try
            {
                using (NetworkStream netStream = client.GetStream())
                {
                    byte[] sBuf = new byte[8];
                    ReceiveFullBuffer(netStream, sBuf, 8);
                    long incomingSize = BitConverter.ToInt64(sBuf, 0);
                    NotifyLog($"[العميل {address}] حجم البيانات القادمة: {incomingSize} بايت");

                    byte[] nLenBuf = new byte[4];
                    ReceiveFullBuffer(netStream, nLenBuf, 4);
                    int nLen = BitConverter.ToInt32(nLenBuf, 0);
                    
                    byte[] nBytes = new byte[nLen];
                    ReceiveFullBuffer(netStream, nBytes, nLen);
                    string originalFileName = Encoding.UTF8.GetString(nBytes);
                    NotifyLog($"[العميل {address}] اسم الملف: {originalFileName}");

                    byte[] fileBytes = new byte[incomingSize];
                    ReceiveFullBuffer(netStream, fileBytes, (int)incomingSize);
                    NotifyLog($"[العميل {address}] تم استقبال الملف بالكامل بنجاح.");

                    byte[] gzBytes = GZipCompress(fileBytes);
                    double compressionSavings = (1.0 - (double)gzBytes.Length / incomingSize) * 100;
                    NotifyLog($"[العميل {address}] الضغط: من {incomingSize} بايت إلى {gzBytes.Length} بايت (توفير {compressionSavings:F2}%)");

                    byte[] outSize = BitConverter.GetBytes((long)gzBytes.Length);
                    netStream.Write(outSize, 0, 8);
                    netStream.Write(gzBytes, 0, gzBytes.Length);
                    netStream.Flush();
                    
                    NotifyLog($"[العميل {address}] تم إرسال الملف المضغوط إلى العميل.");
                }
            }
            catch (Exception ex)
            {
                NotifyLog($"[العميل {address}] خطأ أثناء المعالجة: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }

        private byte[] GZipCompress(byte[] rawData)
        {
            using (var memoryStream = new MemoryStream())
            {
                using (var gzip = new GZipStream(memoryStream, CompressionMode.Compress, true))
                {
                    gzip.Write(rawData, 0, rawData.Length);
                }
                return memoryStream.ToArray();
            }
        }

        private void ReceiveFullBuffer(NetworkStream stream, byte[] buffer, int length)
        {
            int currentBytes = 0;
            while (currentBytes < length)
            {
                int r = stream.Read(buffer, currentBytes, length - currentBytes);
                if (r == 0) throw new Exception("العميل أغلق الاتصال.");
                currentBytes += r;
            }
        }

        private void NotifyLog(string m) => LogMessage?.Invoke(m);
    }
}
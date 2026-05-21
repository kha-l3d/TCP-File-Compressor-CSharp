using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace CompressionProject
{
    public class CompressionClient
    {
        public event Action<string> LogMessage;
        public event Action<int> ProgressChanged;
        public event Action<string> TransferCompleted;

        public void BeginTransfer(string hostIP, int hostPort, string targetFile)
        {
            Thread bgThread = new Thread(() => ProcessTransfer(hostIP, hostPort, targetFile))
            {
                IsBackground = true
            };
            bgThread.Start();
        }

        private void ProcessTransfer(string ip, int port, string path)
        {
            TcpClient tcpClient = null;
            try
            {
                byte[] data = File.ReadAllBytes(path);
                long totalBytes = data.Length;
                string fName = Path.GetFileName(path);
                byte[] fNameBytes = Encoding.UTF8.GetBytes(fName);

                NotifyLog($"جاري الاتصال بالخادم {ip}:{port}...");
                tcpClient = new TcpClient();
                tcpClient.Connect(ip, port);
                NetworkStream netStream = tcpClient.GetStream();
                NotifyLog("تم الاتصال بنجاح.");

                netStream.Write(BitConverter.GetBytes(totalBytes), 0, 8);

                netStream.Write(BitConverter.GetBytes(fNameBytes.Length), 0, 4);
                netStream.Write(fNameBytes, 0, fNameBytes.Length);

                NotifyLog($"بدء الإرسال بحجم ({totalBytes} بايت)...");
                int bufferSize = 8192;
                int bytesSent = 0;
                
                while (bytesSent < data.Length)
                {
                    int currentChunk = Math.Min(bufferSize, data.Length - bytesSent);
                    netStream.Write(data, bytesSent, currentChunk);
                    bytesSent += currentChunk;
                    ProgressChanged?.Invoke((int)((double)bytesSent / data.Length * 50));
                }
                netStream.Flush();
                NotifyLog("الإرسال انتهى، في انتظار الرد من الخادم...");

                byte[] sizeBuffer = new byte[8];
                ReceiveFullBuffer(netStream, sizeBuffer, 8);
                long gzSize = BitConverter.ToInt64(sizeBuffer, 0);
                NotifyLog($"حجم الملف بعد الضغط: {gzSize} بايت");

                byte[] gzData = new byte[gzSize];
                int bytesReceived = 0;
                while (bytesReceived < gzSize)
                {
                    int toReadAmount = (int)Math.Min(8192, gzSize - bytesReceived);
                    int readCount = netStream.Read(gzData, bytesReceived, toReadAmount);
                    if (readCount == 0) break;
                    bytesReceived += readCount;
                    ProgressChanged?.Invoke(50 + (int)((double)bytesReceived / gzSize * 50));
                }

                string dir = Path.GetDirectoryName(path);
                string baseName = Path.GetFileNameWithoutExtension(path);
                string finalPath = Path.Combine(dir, baseName + "_compressed.gz");
                File.WriteAllBytes(finalPath, gzData);

                double compressionRatio = (1.0 - (double)gzSize / totalBytes) * 100;
                NotifyLog($"حفظ الملف في: {finalPath}");
                NotifyLog($"نسبة التوفير (الضغط): {compressionRatio:F2}%");
                
                ProgressChanged?.Invoke(100);
                TransferCompleted?.Invoke(finalPath);
            }
            catch (Exception ex)
            {
                NotifyLog($"حدث خطأ: {ex.Message}");
            }
            finally
            {
                tcpClient?.Close();
            }
        }

        private void ReceiveFullBuffer(NetworkStream stream, byte[] buf, int length)
        {
            int receivedSoFar = 0;
            while (receivedSoFar < length)
            {
                int bytes = stream.Read(buf, receivedSoFar, length - receivedSoFar);
                if (bytes == 0) throw new Exception("انقطع الاتصال فجأة.");
                receivedSoFar += bytes;
            }
        }

        private void NotifyLog(string m) => LogMessage?.Invoke(m);
    }
}
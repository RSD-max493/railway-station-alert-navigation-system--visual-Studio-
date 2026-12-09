using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace OfflineRailwayAlertSystem.Services
{
    internal class AccelerometerStepReceiver
    {
        private const int PORT = 2068;

        private const double HIGH_THRESHOLD = 11.3;
        private const double LOW_THRESHOLD = 10.2;
        private const int STEP_DELAY_MS = 350;

        private UdpClient udpClient;
        private CancellationTokenSource cancellation;

        private volatile bool connected;
        private bool readyForStep = true;
        private long lastStepTime;

        public event Action PhoneConnected;
        public event Action PhoneDisconnected;
        public event Action StepDetected;
        public event Action<string> RawDataReceived;
        public event Action<string> ReceiverError;

        public bool IsConnected => connected;



        public void Start()
        {
            if (cancellation != null)
                return;

            cancellation = new CancellationTokenSource();

            CancellationToken token = cancellation.Token;

            Task.Run(() => ReceiveLoop(token), token);
        }

        private async Task ReceiveLoop(CancellationToken token)
        {
            UdpClient client = null;

            try
            {
                client = new UdpClient(PORT);
                udpClient = client;

                while (!token.IsCancellationRequested)
                {
                    UdpReceiveResult result =
                        await client.ReceiveAsync();

                    if (!connected)
                    {
                        connected = true;
                        PhoneConnected?.Invoke();
                    }

                    string data = Encoding.UTF8.GetString(
                        result.Buffer).Trim();

                    RawDataReceived?.Invoke(data);

                    ProcessData(data);
                }
            }
            catch (ObjectDisposedException)
            {
                // Normal shutdown.
            }
            catch (SocketException ex)
            {
                if (!token.IsCancellationRequested)
                    ReceiverError?.Invoke(ex.Message);
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                    ReceiverError?.Invoke(ex.Message);
            }
            finally
            {
                connected = false;

                if (client != null)
                    client.Dispose();

                if (ReferenceEquals(udpClient, client))
                    udpClient = null;

                PhoneDisconnected?.Invoke();
            }
        }

        private void ProcessData(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                return;

            // Ignore sensor-name packets.
            if (data.IndexOf(
                "accelerometer",
                StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return;
            }

            // Expected format: X,Y,Z
            string[] values = data.Split(',');

            if (values.Length < 3)
                return;

            bool validX = double.TryParse(
                values[0].Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double x);

            bool validY = double.TryParse(
                values[1].Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double y);

            bool validZ = double.TryParse(
                values[2].Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double z);

            if (!validX || !validY || !validZ)
                return;

            if (x == 0 && y == 0 && z == 0)
                return;

            double magnitude = Math.Sqrt(
                x * x + y * y + z * z);

            DetectStep(magnitude);
        }

        private void DetectStep(double magnitude)
        {
            long now =
                System.Diagnostics.Stopwatch.GetTimestamp();

            double elapsedMilliseconds =
                (now - lastStepTime) * 1000.0 /
                System.Diagnostics.Stopwatch.Frequency;

            if (readyForStep &&
                magnitude >= HIGH_THRESHOLD &&
                elapsedMilliseconds >= STEP_DELAY_MS)
            {
                lastStepTime = now;
                readyForStep = false;

                StepDetected?.Invoke();
            }

            // Rearm after acceleration falls.
            if (magnitude <= LOW_THRESHOLD)
            {
                readyForStep = true;
            }
        }

        public void Stop()
        {
            CancellationTokenSource current = cancellation;

            if (current == null)
                return;

            cancellation = null;

            current.Cancel();

            UdpClient client = udpClient;

            if (client != null)
                client.Close();

            current.Dispose();
        }
    }
}

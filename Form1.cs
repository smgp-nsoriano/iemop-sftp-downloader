using FluentFTP;
using FluentFTP.Exceptions;
using FluentFTP.Helpers;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace sftp_downloader
{
    public partial class Form1 : Form
    {
        private CancellationTokenSource _cts;
        private const int MaxRetries = 3;
        private const int RetryDelayInMinutes = 1;
        private static readonly int TargetSecond = 14;
        private static readonly string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");

        public Form1()
        {
            InitializeComponent();
            Directory.CreateDirectory(logDirectory);
            var timer = new System.Windows.Forms.Timer { Interval = 60 * 60 * 1000 };
            timer.Tick += (s, e) => txtLog.Clear();
            timer.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AppSettings();
            txtLog.Multiline = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            Log("Application started.");
        }

        private void AppSettings()
        {
            txtHost.Text = Properties.Settings.Default.Host;
            txtUsername.Text = Properties.Settings.Default.Username;
            txtPassword.Text = Properties.Settings.Default.Password;
            txtRtdDestination.Text = Properties.Settings.Default.DemandRTD;
            txtRtdDemandGenDestination.Text = Properties.Settings.Default.GenRTD;
            txtDapDestination.Text = Properties.Settings.Default.DemandDAP;
            txtDapDemandGenDestination.Text = Properties.Settings.Default.GenDAP;
            txtOpresDap.Text = Properties.Settings.Default.OpresDAP;
            txtOpresHap.Text = Properties.Settings.Default.OpresHAP;
            txtOpresRtd.Text = Properties.Settings.Default.OpresRTD;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _cts = null;
                btnStart.Text = "Start";
                Log("Download stopped.");
                return;
            }

            _cts = new CancellationTokenSource();
            btnStart.Text = "Stop";
            Log("Download started...");

            while (!_cts.Token.IsCancellationRequested)
            {
                DateTime nextRun = GetNextRunTime();
                TimeSpan waitTime = nextRun - DateTime.Now;
                Log($"Next run scheduled at: {nextRun}");

                // ✅ Prevent negative wait time
                if (waitTime.TotalMilliseconds > 0)
                    await Task.Delay(waitTime, _cts.Token);

                if (_cts.Token.IsCancellationRequested)
                    break;

                await DownloadFilesWithRetry();
            }
        }

        private void Log(string message)
        {
            string logEntry = $"[{DateTime.Now}] {message}";

            txtLog.Invoke(new Action(() =>
            {
                txtLog.AppendText(logEntry + Environment.NewLine);
                txtLog.SelectionStart = txtLog.Text.Length;
                txtLog.ScrollToCaret();
            }));
            //string logFilePath = Path.Combine(logDirectory, $"log_{DateTime.Now:yyyyMMdd}.txt");
            //File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
        }

        private DateTime GetNextRunTime()
        {
            DateTime now = DateTime.Now;
            int nextMinute = (now.Minute / 5) * 5;

            if (now.Second >= TargetSecond)
                nextMinute += 5;

            if (nextMinute >= 60)
            {
                now = now.AddHours(1);
                nextMinute = 0;
            }

            return new DateTime(now.Year, now.Month, now.Day, now.Hour, nextMinute, TargetSecond);
        }

        private async Task DownloadFilesWithRetry()
        {
            DateTime now = DateTime.Now;
            string host = txtHost.Text;
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            var times = Enumerable.Range(0, 3)   // 👈 only 3 intervals
                           .Select(i => now.AddMinutes(-i * 5))
                           .OrderBy(t => t) // earliest → latest
                           .ToList();


            using (var ftpClient = new AsyncFtpClient(host, new NetworkCredential(username, password)))
            {
                ftpClient.Config.DataConnectionType = FtpDataConnectionType.AutoPassive;
                ftpClient.Config.ConnectTimeout = 30000;   // 30s
                ftpClient.Config.ReadTimeout = 30000;
                ftpClient.Config.DataConnectionConnectTimeout = 30000;
                ftpClient.Config.DataConnectionReadTimeout = 30000;
                try
                {
                    await ftpClient.Connect();
                    Log($"✅ Connected to FTP server.");

                    //DOWNLOAD RTD
                    foreach (var time in times)
                    {
                        string year = time.ToString("yyyy");
                        string month = time.ToString("MM");
                        string day = time.ToString("dd");
                        string hour = time.ToString("HH");
                        string minute = time.ToString("mm");

                        await Download_RTD_HAP_Files(ftpClient, year, month, day, hour, minute);

                    }

                    //DOWNLOAD DAP
                    string dapYear = now.ToString("yyyy");
                    string dapMonth = now.ToString("MM");
                    string dapDay = now.ToString("dd");
                    string dapHour = now.ToString("HH");
                    string dapMinute = now.ToString("mm");

                    if (dapMinute == "45")
                    {
                        await Download_DAP_Files(ftpClient, dapYear, dapMonth, dapDay, dapHour);
                    }

                    await ftpClient.Disconnect();
                    Log("🔌 FTP session closed.");
                }
                catch (Exception ex)
                {
                    Log($"❌ FTP Connection Failed: {ex.Message}");
                }

            }

               
        }

        private async Task Download_DAP_Files(AsyncFtpClient ftpClient, string year, string month, string day, string hour)
        {
            string dapRemotePath = $"/REGSUMM/DAP/{year}{month}{day}/MPI_REGSUMM_DAP_{year}{month}{day}{hour}00.csv";
            string dapLocalPath = Path.Combine(txtDapDestination.Text, $"MPI_REGSUMM_DAP_{year}{month}{day}{hour}00.csv");
            string dapLocalGenPath = Path.Combine(txtDapDemandGenDestination.Text, $"MPI_REGSUMM_DAP_{year}{month}{day}{hour}00.csv");

            string dapOpresRemotePath = $"/OPRES_SUMM/DAP/{year}{month}{day}/MPI_OPRSVSUMM_DAP_{year}{month}{day}{hour}00.csv";
            string dapOpresLocalPath = Path.Combine(txtOpresDap.Text, $"MPI_OPRSVSUMM_DAP_{year}{month}{day}{hour}00.csv");

            //regsum dap
            await RegSummDAP(ftpClient, dapRemotePath, dapLocalPath, dapLocalGenPath);

            //opress dap
            await OpressSumm(ftpClient, dapOpresRemotePath, dapOpresLocalPath);
        }

        private async Task Download_RTD_HAP_Files(AsyncFtpClient ftpClient, string year, string month, string day, string hour, string minute)
        {
            string rtdRemotePath = $"/REGSUMM/RTD/{year}{month}{day}/MPI_REGSUMM_RTD_{year}{month}{day}{hour}{minute}.csv";
            string rtdLocalPath = Path.Combine(txtRtdDestination.Text, $"MPI_REGSUMM_RTD_{year}{month}{day}{hour}{minute}.csv");
            string rtdLocalGenPath = Path.Combine(txtRtdDemandGenDestination.Text, $"MPI_REGSUMM_RTD_{year}{month}{day}{hour}{minute}.csv");

            string rtdOpresRemotePath = $"/OPRES_SUMM/RTD/{year}{month}{day}/MPI_OPRSVSUMM_RTD_{year}{month}{day}{hour}{minute}.csv";
            string rtdOpresLocalPath = Path.Combine(txtOpresRtd.Text, $"MPI_OPRSVSUMM_RTD_{year}{month}{day}{hour}{minute}.csv");

            string hapOpresRemotePath = $"/OPRES_SUMM/HAP/{year}{month}{day}/MPI_OPRSVSUMM_HAP_{year}{month}{day}{hour}{minute}.csv";
            string hapOpresLocalPath = Path.Combine(txtOpresHap.Text, $"MPI_OPRSVSUMM_HAP_{year}{month}{day}{hour}{minute}.csv");

            //download reg sum rtd
            await RegSummRTD(ftpClient, rtdRemotePath, rtdLocalPath, rtdLocalGenPath);

            //opress rtd
            await OpressSumm(ftpClient, rtdOpresRemotePath, rtdOpresLocalPath);

            //opress hap
            await OpressSumm(ftpClient, hapOpresRemotePath, hapOpresLocalPath);
        }

        private async Task RegSummDAP(AsyncFtpClient ftpClient, string remotePath, string localPath, string localGenPath)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("RUN_TIME,TIME_INTERVAL,MKT_TYPE,REGION_NAME,COMMODITY_TYPE,MKT_REQT,LOAD_BID,CURTAILED_LOAD,MW_LOSSES,GENERATION,MKT_IMPORT,MKT_EXPORT,");

            try
            {
                using (var stream = await ftpClient.OpenRead(remotePath))
                using (StreamReader reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] columns = line.Split(',');

                        if (columns.Length >= 10)
                        {
                            try
                            {
                                DateTime parsed = Convert.ToDateTime(columns[1].Trim());

                                // If no time provided → force midnight
                                if (parsed.TimeOfDay == TimeSpan.Zero && columns[1].Trim().Length <= 10)
                                {
                                    parsed = parsed.Date;
                                }

                                string formattedTime = parsed.ToString("M/d/yyyy h:mm:00 tt").ToUpper();
                                sb.AppendLine($"{columns[0]},{formattedTime},{columns[2]},{columns[3]},{columns[4]},{columns[5]},{columns[6]},{columns[7]},{columns[8]},{columns[9]},{columns[10]},{columns[11]},");
                            }
                            catch (Exception ex)
                            {
                                //Log($"⚠️ Skipped row due to formatting issue: {ex.Message}");
                            }
                        }
                    }
                }
            }
            catch (FtpCommandException ex) when (ex.CompletionCode == "550")
            {
                Log($"❌ Remote file not found: {remotePath}");
                return; // exit gracefully
            }
            catch (Exception ex)
            {
                Log($"❌ Unexpected error: {ex.Message}");
                //throw;
                return;
            }

            try
            {
                // ✅ Write processed content to file
                File.WriteAllText(localPath, sb.ToString());
                Log($"📂 Processed Demand DAP file saved: {localPath}");
            }
            catch (Exception ex)
            {
                Log($"❌ Could not save file to {localPath}: {ex.Message}");
            }

            try
            {
                File.WriteAllText(localGenPath, sb.ToString());
                Log($"📂 Processed Gen DAP file saved: {localGenPath}");
            }
            catch (Exception ex)
            {
                Log($"❌ Could not save file to {localGenPath}: {ex.Message}");
            }
        }

        private async Task RegSummRTD(AsyncFtpClient ftpClient, string remotePath, string localPath, string localGenPath)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("TIME_INTERVAL,REGION_NAME,COMMODITY_TYPE,MKT_REQT,LOAD_BID,CURTAILED_LOAD,MW_LOSSES,GENERATION,MKT_IMPORT,MKT_EXPORT,");

            try
            {
                using (var stream = await ftpClient.OpenRead(remotePath))
                using (StreamReader reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] columns = line.Split(',');

                        if (columns.Length >= 10)
                        {
                            try
                            {
                                DateTime parsed = Convert.ToDateTime(columns[0].Trim());

                                // If no time provided → force midnight
                                if (parsed.TimeOfDay == TimeSpan.Zero && columns[0].Trim().Length <= 10)
                                {
                                    parsed = parsed.Date;
                                }

                                string formattedTime = parsed.ToString("M/d/yyyy h:mm:00 tt").ToUpper();
                                sb.AppendLine($"{formattedTime},{columns[1]},{columns[2]},{columns[3]},{columns[4]},{columns[5]},{columns[6]},{columns[7]},{columns[8]},{columns[9]},");
                            }
                            catch (Exception ex)
                            {
                                //Log($"⚠️ Skipped row due to formatting issue: {ex.Message}");
                            }
                        }
                    }
                }
            }
            catch (FtpCommandException ex) when (ex.CompletionCode == "550")
            {
                Log($"❌ Remote file not found: {remotePath}");
                return; // exit gracefully
            }
            catch (Exception ex)
            {
                Log($"❌ Unexpected error: {ex.Message}");
                //throw;
                return;
            }

            try
            {
                // ✅ Write processed content to file
                File.WriteAllText(localPath, sb.ToString());
                Log($"📂 Processed Demand RTD file saved: {localPath}");
            }
            catch (Exception ex)
            {
                Log($"❌ Could not save file to {localPath}: {ex.Message}");
            }

            try
            {
                File.WriteAllText(localGenPath, sb.ToString());
                Log($"📂 Processed Gen RTD file saved: {localGenPath}");
            }
            catch (Exception ex)
            {
                Log($"❌ Could not save file to {localGenPath}: {ex.Message}");
            }
        }

        private async Task OpressSumm(AsyncFtpClient ftpClient, string remotePath, string localPath)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("RUN_TIME,MKT_TYPE,TIME_INTERVAL,REGION_NAME,COMMODITY_TYPE,PRICE,");

            try
            {
                using (var stream = await ftpClient.OpenRead(remotePath))
                using (StreamReader reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] columns = line.Split(',');

                        if (columns.Length >= 6)
                        {
                            try
                            {
                                DateTime parsed = Convert.ToDateTime(columns[2].Trim());

                                // If no time provided → force midnight
                                if (parsed.TimeOfDay == TimeSpan.Zero && columns[2].Trim().Length <= 10)
                                {
                                    parsed = parsed.Date;
                                }

                                string formattedTime = parsed.ToString("M/d/yyyy h:mm:00 tt").ToUpper();
                                sb.AppendLine($"{columns[0]},{columns[1]},{formattedTime},{columns[3]},{columns[4]},{columns[5]},");
                            }
                            catch (Exception ex)
                            {
                                //Log($"⚠️ Skipped row due to formatting issue: {ex.Message}");
                            }
                        }
                    }
                }
            }
            catch (FtpCommandException ex) when (ex.CompletionCode == "550")
            {
                Log($"❌ Remote file not found: {remotePath}");
                return; // exit gracefully
            }
            catch (Exception ex)
            {
                Log($"❌ Unexpected error: {ex.Message}");
                //throw;
                return;
            }

            try
            {
                File.WriteAllText(localPath, sb.ToString());
                Log($"📂 Processed Opres sum file saved: {localPath}");
            }
            catch (Exception ex)
            {
                Log($"❌ Could not save file to {localPath}: {ex.Message}");
            }
        }
    }
}

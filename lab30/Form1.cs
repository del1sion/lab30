using System;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace laba30
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                string host = tbHost.Text.Trim();
                string user = tbUser.Text.Trim();
                string pass = tbPass.Text;

                if (string.IsNullOrWhiteSpace(host))
                {
                    MessageBox.Show("Введіть адресу FTP-сервера.");
                    return;
                }

                if (!host.StartsWith("ftp://", StringComparison.OrdinalIgnoreCase))
                {
                    host = "ftp://" + host;
                }

                if (!host.EndsWith("/"))
                {
                    host += "/";
                }

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(host);
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.Credentials = new NetworkCredential(user, pass);
                request.UseBinary = true;
                request.UsePassive = true;
                request.KeepAlive = false;

                FadList.Items.Clear();

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            FadList.Items.Add(line);
                        }
                    }
                }

                MessageBox.Show("Підключення успішне. Список отримано.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }
    }
}
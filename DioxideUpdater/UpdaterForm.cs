using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DioxideUpdater
{
    public partial class UpdaterForm : Form
    {
        public UpdaterForm()
        {
            InitializeComponent();
        }

        private async void UpdaterForm_Shown(object sender, EventArgs e)
        {
            HttpClient http = new HttpClient();
            bool lagdoading = true;

            IProgress<int> prog = new Progress<int>(percent => {
                if (lagdoading) {
                    progressBar1.Value = percent;
                    label1.Text = $"downloadifying ({percent}%)...";
                }
            });

            HttpResponseMessage res = await http.GetAsync("https://hostb.org/ADR0/es.zip", HttpCompletionOption.ResponseHeadersRead);
            res.EnsureSuccessStatusCode();

            Stream cons = await res.Content.ReadAsStreamAsync();
            FileStream fils = new FileStream(
                Environment.GetEnvironmentVariable("TEMP") + "\\xeo2-update.zip",
                FileMode.Create,
                FileAccess.Write
            );

            byte[] buf = new byte[8192];
            int read = 0;
            int tread = 0;

            progressBar1.Style = ProgressBarStyle.Continuous;

            while ((read = await cons.ReadAsync(buf, 0, buf.Length)) > 0) {
                fils.Write(buf, 0, read);

                tread += read;

                prog.Report((int)((tread / (float)(res.Content.Headers.ContentLength.Value)) * 100));
            }

            lagdoading = false;
            label1.Text = "done!";
        }
    }
}

using System;
using System.Net.Http;
using System.Threading;
using System.Windows.Forms;

namespace ProjectXenonLauncher
{
	internal sealed class Program
	{
		[STAThread]
		private static void Main(string[] args)
		{ 
			Thread updater = new Thread(UpdateThread);

			updater.Start();

			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new MainForm());

			updater.Join();
        }

		static async void UpdateThread() {
			var settings = new Properties.Settings();
			if (!settings.CheckForUpdates) Thread.CurrentThread.Abort();

			string upstream = await new HttpClient()
				.GetStringAsync("https://raw.githubusercontent.com/XenonRevival/XenonDioxide/refs/heads/main/currentver.txt");

            if (upstream != "1.1.0")
            {
                DialogResult willUpdate = MessageBox.Show(
					"Version " + upstream + " is available for download!\nDo you wish to install it?", 
					"Update found!", 
					MessageBoxButtons.YesNo, 
					MessageBoxIcon.Information
				);

				if (willUpdate == DialogResult.Yes) {
					Application.Exit();
				}
            }
        }
	}
}

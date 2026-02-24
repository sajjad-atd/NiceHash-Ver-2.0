using Microsoft.Win32;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NiceHash_Ver_2._0
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}
		public static bool RigAdded = false;
		string URL = "https://api2.nicehash.com/main/api/v2/mining/algo/stats?rigId=0-B14cv1wE5Umacgvo30I2Xg";
		string APIKey = "f1e1982a-ae62-4efb-80fd-a3158a9fadc0";
		string APISecret = "8860b4ef-fb0a-46d4-9570-008faf83476b72277976-0baf-4a4f-b5be-3a6a7da0f1d1";
		private void Form1_Load(object sender, EventArgs e)
		{
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			using (var webClient = new WebClient())
			{
				webClient.Headers.Add(HttpRequestHeader.Accept, "application/json");
				webClient.Headers.Add(HttpRequestHeader.ContentType, "application/json");

				var postDictionary = new Dictionary<string, string>() {
				{"apikey", APIKey},{"APISecret", APISecret}
			};

				var responseBody = webClient.UploadString(URL, JsonConvert.SerializeObject(postDictionary));
			}


			//this.Text = strMonitoringRig + " - " + this.Text;
			//RegistryKey rkApp = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
			//rkApp.SetValue(this.Text, Application.ExecutablePath.ToString());
			//timer1.Start();
			//autoRefreshToolStripMenuItem.Checked = true;
			//autoRestartToolStripMenuItem.Checked = true;
			//refreshToolStripMenuItem_Click(null, null);
		}
		public string DownloadSite(string RefinedLink)
		{
			try
			{
				Uri address = new Uri(RefinedLink);

				ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;

				System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

				using (WebClient webClient = new WebClient())
				{
					var stream = webClient.OpenRead(address);
					using (StreamReader sr = new StreamReader(stream))
					{
						var page = sr.ReadToEnd();

						return page;
					}
				}

			}
			catch (Exception e)
			{
				Console.Write("DownloadSite - error Lin = " + RefinedLink, e);
				return "";
			}
		}
		private void refreshToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				string str = DownloadSite("https://api2.nicehash.com/main/api/v2/mining/external/3Qp6XpW1RByqZaCnnWq7dsAX2UoQrKZZjo/rigs2")
					.Replace("{\"", Environment.NewLine)
					.Replace("},", Environment.NewLine)
					.Replace(",\"", Environment.NewLine)
					.Replace("\":\"", " : ")
					.Replace("},", Environment.NewLine)
					.Replace("},", Environment.NewLine)
					.Replace("},", Environment.NewLine)
					.Replace("},", Environment.NewLine)
					.Replace("},", Environment.NewLine)
					.Replace("},", Environment.NewLine);
				if (str.Equals("")) return;
				string[] str1 = str.Split(Environment.NewLine.ToCharArray());
				str = "";
				for (int i = 0; i < str1.Length; i++)
				{
					if (str1[i].Contains("\"totalRigs\":")) str = str1[i].Replace("\"totalRigs\":", "Total Rigs: ");
					if (str1[i].Contains("totalDevices\":")) str += Environment.NewLine + str1[i].Replace("totalDevices\":", "Total Devices: ");
					if (str1[i].Contains("totalProfitability\":")) str += Environment.NewLine + "Total Profitability: " + str1[i].Replace("totalProfitability\":", "");
					if (str1[i].Contains("unpaidAmount")) str += Environment.NewLine + str1[i].Replace("unpaidAmount : ", "Unpaid Amount: ");
					if (str1[i].Contains("rigId : ")) str += Environment.NewLine + Environment.NewLine + str1[i].Replace("rigId : ", "Rig ID: ");
					if (str1[i].Contains("btcAddress : ")) str += Environment.NewLine + str1[i].Replace("btcAddress : ", "BTC Address: ");
					if (str1[i].Contains("name : ")) str += Environment.NewLine + str1[i].Replace("name : ", "Name: ");
					if (str1[i].Contains("temperature")) str += "\t" + str1[i].Replace("\"temperature\":", " ") + "C";
					if (str1[i].Contains("load\":")) str += "\t" + str1[i].Replace("load\":", " Load: ");
					if (str1[i].Contains("speed : ")) str += "\t" + str1[i].Replace("speed : ", " Speed: ") + " MH";
					if (str1[i].Contains("speedAccepted\":")) str += Environment.NewLine + str1[i].Replace("speedAccepted\":", "Speed Accepted: ") + " MH";
					if (str1[i].Contains("speedRejectedTotal\":")) str += Environment.NewLine + str1[i].Replace("speedRejectedTotal\":", "Speed Rejected: ") + " MH";
					if (str1[i].Contains("name") && !RigAdded) str += contextMenuStrip1.Items.Add(str1[i].Replace("name :", "").Replace("\"", "").Trim());
				}
				RigAdded = true;
				for (int i = 0; i < contextMenuStrip1.Items.Count; i++)
				{
					if (contextMenuStrip1.Items[i].Text.Equals("AMD Ryzen 7 1700 Eight-Core Processor")) contextMenuStrip1.Items.RemoveAt(i--);
					if (contextMenuStrip1.Items[i].Text.Equals("NVIDIA NVIDIA GeForce RTX 3060 Ti")) contextMenuStrip1.Items.RemoveAt(i--);
					if (contextMenuStrip1.Items[i].Text.Equals("GeForce RTX 3060 Ti")) contextMenuStrip1.Items.RemoveAt(i--);
					if (contextMenuStrip1.Items[i].Text.Equals("GeForce RTX 3070 Ti")) contextMenuStrip1.Items.RemoveAt(i--);
					if (contextMenuStrip1.Items[i].Text.Equals("GeForce RTX 3080 Ti")) contextMenuStrip1.Items.RemoveAt(i--);
					if (contextMenuStrip1.Items[i].Text.Equals("GeForce RTX 3090")) contextMenuStrip1.Items.RemoveAt(i--);
					if (contextMenuStrip1.Items[i].Text.Equals("Radeon RX 580 Series")) contextMenuStrip1.Items.RemoveAt(i--);
				}
				str = "";
				for (int i = 0; i < str1.Length; i++)
				{
					if (str1[i].Contains("AMD Ryzen 7 1700 Eight-Core Processor")) continue;
					if (str1[i].Contains("rigId : ")) str += Environment.NewLine + Environment.NewLine + str1[i].Replace("rigId : ", "Rig ID: ");
					if (str1[i].Contains("name : ")) str += Environment.NewLine + str1[i].Replace("name : ", "Name: ");
					if (str1[i].Contains("temperature")) str += "\t" + str1[i].Replace("\"temperature\":", " ").Substring(0, 3) + " C";
					//if (str1[i].Contains("load\":")) str += "\t" + str1[i].Replace("load\":", " Load: ");
					if (str1[i].Contains("speed : ")) str += "\t" + str1[i].Replace("speed : ", " Speed: ").Substring(0, 13) + " MH";
					if (str1[i].Contains("speedAccepted\":")) str += Environment.NewLine + str1[i].Replace("speedAccepted\":", "Speed Accepted: ").Substring(0, 22) + " MH";
					if (str1[i].Contains("speedRejectedTotal\":")) str += Environment.NewLine + str1[i].Replace("speedRejectedTotal\":", "Speed Rejected: ") + " MH";
				}
				str = str.Replace("\"", "")
					.Replace("NVIDIA NVIDIA", "")
					.Replace("-1 C", ""); 
				//strRTX3090 = str.Substring(str.IndexOf("Rig ID: 0-he7lQcttEV+qgwe0VmAOTA"), str.IndexOf("Speed Rejected") - str.IndexOf("Rig ID: 0-he7lQcttEV+qgwe0VmAOTA")).Replace("\"", "");
				txtStatus.Text = str;
				txtStatus.Text += Environment.NewLine + DateTime.Now.ToString();
			}
			catch (Exception ex)
			{
				//File.AppendAllText("log RTX3090 " + DateTime.Now.ToShortDateString().Replace("/", " ") + ".txt", ex.Message + Environment.NewLine + strRTX3090);
			}
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			refreshToolStripMenuItem_Click(null, null);
			//if (strMonitoringRig.Equals("Rx580"))
			//{
			//	if (strRx580.Contains("Speed: 0"))
			//	{
			//		File.AppendAllText("log Rx580 Restart " + DateTime.Now.ToShortDateString().Replace("/", " ") + ".txt", strRx580 + Environment.NewLine + "One or more GPUs stoped working." + Environment.NewLine + DateTime.Now.ToString() + Environment.NewLine + Environment.NewLine);
			//		//if (autoRestartToolStripMenuItem.Checked) System.Diagnostics.Process.Start("shutdown.exe", "-r -t 30");
			//		return;
			//	}
			//	File.AppendAllText("log Rx580 " + DateTime.Now.ToShortDateString().Replace("/", " ") + ".txt", strRx580 + Environment.NewLine + "All GPUs are working properly." + Environment.NewLine + DateTime.Now.ToString() + Environment.NewLine + Environment.NewLine);
			//}
			//else
			//{
			//	if (strRTX3090.Contains("Speed: 0"))
			//	{
			//		File.AppendAllText("log RTX3090 Restart " + DateTime.Now.ToShortDateString().Replace("/", " ") + ".txt", strRTX3090 + Environment.NewLine + "One or more GPUs stoped working." + Environment.NewLine + DateTime.Now.ToString() + Environment.NewLine + Environment.NewLine);
			//		//if (autoRestartToolStripMenuItem.Checked) System.Diagnostics.Process.Start("shutdown.exe", "-r -t 30");
			//		return;
			//	}
			//	File.AppendAllText("log RTX3090 " + DateTime.Now.ToShortDateString().Replace("/", " ") + ".txt", strRTX3090 + Environment.NewLine + "All GPUs are working properly." + Environment.NewLine + DateTime.Now.ToString() + Environment.NewLine + Environment.NewLine);
			//}
		}

		private void autoRestartToolStripMenuItem_Click(object sender, EventArgs e)
		{
			//autoRestartToolStripMenuItem.Checked = !autoRestartToolStripMenuItem.Checked;
		}

		private void autoRefreshToolStripMenuItem_Click(object sender, EventArgs e)
		{
			autoRefreshToolStripMenuItem.Checked = !autoRefreshToolStripMenuItem.Checked;
			if (autoRefreshToolStripMenuItem.Checked) timer1.Start();
			else timer1.Stop();
		}

		private void timerTickToolStripMenuItem_Click(object sender, EventArgs e)
		{
			timer1_Tick(null, null);
		}
		private void rx580ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			//rx580ToolStripMenuItem.Checked = true;
			//strMonitoringRig = "Rx580";
			//rTX3090ToolStripMenuItem.Checked = false;
			//refreshToolStripMenuItem_Click(null, null);
		}
	}
}

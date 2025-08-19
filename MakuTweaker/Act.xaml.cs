using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using Microsoft.Win32;
using ModernWpf.Controls;

namespace MakuTweakerNew
{
	// Token: 0x02000002 RID: 2
	public partial class Act : global::System.Windows.Controls.Page
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public Act()
		{
			this.InitializeComponent();
			this.LoadLang();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000207C File Offset: 0x0000027C
		private async void HWIDAct()
		{
			try
			{
				this.mw.Category.IsEnabled = false;
				this.mw.ABCB.IsEnabled = false;
				string languageCode = Settings.Default.lang ?? "en";
				Dictionary<string, Dictionary<string, string>> act = MainWindow.Localization.LoadLocalization(languageCode, "act");
				string cmdContent = await this.GetEmbeddedCmdContentAsync("MakuTweakerNew.HWID.cmd");
				string result = await this.ExecuteCommandAsync(cmdContent);
				if (result.Contains("Activation is not required"))
				{
					SystemSounds.Asterisk.Play();
					this.mw.ChSt(act["status"]["alrd"]);
				}
				else if (result.Contains("Evaluation editions cannot be activated"))
				{
					this.p.ShowError = true;
					this.mw.ChSt(act["status"]["err"]);
					MessageBox.Show(act["status"]["eval"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				else if (result.Contains("Not Connected"))
				{
					this.p.ShowError = true;
					this.mw.ChSt(act["status"]["err"]);
					MessageBox.Show(act["status"]["nocon"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				else if (result.Contains("permanently activated"))
				{
					SystemSounds.Asterisk.Play();
					this.mw.ChSt(act["status"]["success"]);
				}
				else if (result.Contains("missing"))
				{
					this.mw.ChSt(act["status"]["err"]);
					MessageBox.Show(act["status"]["hwerr"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				else
				{
					this.mw.ChSt(act["status"]["err"]);
					MessageBox.Show(act["status"]["hwerr"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				this.PostActAnim();
				this.mw.Category.IsEnabled = true;
				this.mw.ABCB.IsEnabled = true;
				act = null;
			}
			catch
			{
				Dictionary<string, Dictionary<string, string>> act2 = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "act");
				this.mw.ChSt(act2["status"]["err"]);
				MessageBox.Show(act2["status"]["hwerr"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
				this.PostActAnim();
				this.mw.Category.IsEnabled = true;
				this.mw.ABCB.IsEnabled = true;
			}
		}

		private async Task<string> GetEmbeddedCmdContentAsync(string resourceName)
		{
			string text;
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
			{
				using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
				{
					text = await reader.ReadToEndAsync();
				}
			}
			return text;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020F8 File Offset: 0x000002F8
		
		private async Task<string> ExecuteCommandAsync(string cmdContent)
		{
			string tempCmdFile = Path.Combine(Path.GetTempPath(), "hwid.cmd");
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "HWID_Activation_Log.txt");
			await File.WriteAllTextAsync(tempCmdFile, cmdContent, default(CancellationToken));
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = "cmd.exe",
				Arguments = "/C \"" + tempCmdFile + "\"",
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			string text;
			using (Process process = new Process())
			{
				process.StartInfo = startInfo;
				process.Start();
				string output = await process.StandardOutput.ReadToEndAsync();
				await process.StandardError.ReadToEndAsync();
				process.WaitForExit();
				text = output;
			}
			return text;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000213B File Offset: 0x0000033B
		
		private void Button_Click(object sender, RoutedEventArgs e)
		{
			this.HWIDAct();
			this.ActAnim();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000214C File Offset: 0x0000034C
		
		private void FadeIn(UIElement element, double durationSeconds)
		{
			DoubleAnimation fadeInAnimation = new DoubleAnimation
			{
				From = new double?(0.0),
				To = new double?(1.0),
				Duration = TimeSpan.FromMilliseconds(durationSeconds),
				EasingFunction = new QuadraticEase
				{
					EasingMode = EasingMode.EaseIn
				}
			};
			element.BeginAnimation(UIElement.OpacityProperty, fadeInAnimation);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021B8 File Offset: 0x000003B8
		
		private void FadeOut(UIElement element, double durationSeconds)
		{
			DoubleAnimation fadeOutAnimation = new DoubleAnimation
			{
				From = new double?(1.0),
				To = new double?(0.0),
				Duration = TimeSpan.FromMilliseconds(durationSeconds),
				EasingFunction = new QuadraticEase
				{
					EasingMode = EasingMode.EaseOut
				}
			};
			element.BeginAnimation(UIElement.OpacityProperty, fadeOutAnimation);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002224 File Offset: 0x00000424
		private void ActAnim()
		{
			this.FadeOut(this.mact1, 300.0);
			this.FadeOut(this.mact2, 300.0);
			this.FadeOut(this.mact3, 300.0);
			this.FadeOut(this.mact6, 300.0);
			this.FadeOut(this.mact7, 300.0);
			this.FadeOut(this.mact9, 300.0);
			this.FadeOut(this.offi, 300.0);
			this.FadeOut(this.autooffact, 300.0);
			this.FadeIn(this.p, 300.0);
			this.FadeIn(this.t, 300.0);
			this.autoact.IsEnabled = false;
			this.autooffact.IsEnabled = false;
			this.mact1.IsEnabled = false;
			this.mact2.IsEnabled = false;
			this.mact3.IsEnabled = false;
			this.mact6.IsEnabled = false;
			this.mact7.IsEnabled = false;
			this.mact9.IsEnabled = false;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002364 File Offset: 0x00000564
		private void OffiActAnim()
		{
			this.FadeOut(this.mact1, 300.0);
			this.FadeOut(this.mact2, 300.0);
			this.FadeOut(this.mact3, 300.0);
			this.FadeOut(this.mact6, 300.0);
			this.FadeOut(this.mact7, 300.0);
			this.FadeOut(this.mact9, 300.0);
			this.FadeIn(this.p, 300.0);
			this.FadeIn(this.t, 300.0);
			this.autoact.IsEnabled = false;
			this.autooffact.IsEnabled = false;
			this.mact1.IsEnabled = false;
			this.mact2.IsEnabled = false;
			this.mact3.IsEnabled = false;
			this.mact6.IsEnabled = false;
			this.mact7.IsEnabled = false;
			this.mact9.IsEnabled = false;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000247C File Offset: 0x0000067C
		private void PostOffiActAnim()
		{
			this.FadeIn(this.mact1, 300.0);
			this.FadeIn(this.mact2, 300.0);
			this.FadeIn(this.mact3, 300.0);
			this.FadeIn(this.mact6, 300.0);
			this.FadeIn(this.mact7, 300.0);
			this.FadeIn(this.mact9, 300.0);
			this.FadeOut(this.p, 300.0);
			this.FadeOut(this.t, 300.0);
			this.autoact.IsEnabled = true;
			this.autooffact.IsEnabled = true;
			this.mact1.IsEnabled = true;
			this.mact2.IsEnabled = true;
			this.mact3.IsEnabled = true;
			this.mact6.IsEnabled = true;
			this.mact7.IsEnabled = true;
			this.mact9.IsEnabled = true;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002594 File Offset: 0x00000794
		private void PostActAnim()
		{
			this.FadeIn(this.mact1, 300.0);
			this.FadeIn(this.mact2, 300.0);
			this.FadeIn(this.mact3, 300.0);
			this.FadeIn(this.mact6, 300.0);
			this.FadeIn(this.mact7, 300.0);
			this.FadeIn(this.mact9, 300.0);
			this.FadeIn(this.offi, 300.0);
			this.FadeIn(this.autooffact, 300.0);
			this.FadeOut(this.p, 300.0);
			this.FadeOut(this.t, 300.0);
			this.autoact.IsEnabled = true;
			this.autooffact.IsEnabled = true;
			this.mact1.IsEnabled = true;
			this.mact2.IsEnabled = true;
			this.mact3.IsEnabled = true;
			this.mact6.IsEnabled = true;
			this.mact7.IsEnabled = true;
			this.mact9.IsEnabled = true;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000026D4 File Offset: 0x000008D4
		private void ManualActAnim()
		{
			this.FadeIn(this.p, 300.0);
			this.FadeIn(this.t, 300.0);
			this.autoact.IsEnabled = false;
			this.autooffact.IsEnabled = false;
			this.mact1.IsEnabled = false;
			this.mact2.IsEnabled = false;
			this.mact3.IsEnabled = false;
			this.mact6.IsEnabled = false;
			this.mact7.IsEnabled = false;
			this.mact9.IsEnabled = false;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000276C File Offset: 0x0000096C
		private void ManualPostActAnim()
		{
			this.FadeOut(this.p, 300.0);
			this.FadeOut(this.t, 300.0);
			this.autoact.IsEnabled = true;
			this.autooffact.IsEnabled = true;
			this.mact1.IsEnabled = true;
			this.mact2.IsEnabled = true;
			this.mact3.IsEnabled = true;
			this.mact6.IsEnabled = true;
			this.mact7.IsEnabled = true;
			this.mact9.IsEnabled = true;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002804 File Offset: 0x00000A04
		
		private void mact3_Click(object sender, RoutedEventArgs e)
		{
			MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "act");
			switch (this.mact2.SelectedIndex)
			{
			case 0:
				this.kms = "kms.digiboy.ir";
				break;
			case 1:
				this.kms = "kms.ddns.net";
				break;
			case 2:
				this.kms = "k.zpale.com";
				break;
			case 3:
				this.kms = "mvg.zpale.com";
				break;
			}
			this.CMDAsync("cscript C:\\Windows\\System32\\slmgr.vbs /skms " + this.kms, 0);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000028A0 File Offset: 0x00000AA0
		
		private async Task CMDAsync(string command, int act)
		{
			string languageCode = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> actv = MainWindow.Localization.LoadLocalization(languageCode, "act");
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = "cmd.exe",
				Arguments = "/C " + command,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true,
				StandardOutputEncoding = Encoding.Default,
				StandardErrorEncoding = Encoding.Default
			};
			await Task.Run(delegate
			{
				using (Process process = new Process())
				{
					process.StartInfo = startInfo;
					process.Start();
					string output = process.StandardOutput.ReadToEnd();
					string error = process.StandardError.ReadToEnd();
					process.WaitForExit();
					string resultMessage = (string.IsNullOrEmpty(output) ? "" : output);
					if (!string.IsNullOrEmpty(error))
					{
						resultMessage = resultMessage + "\n\nError:\n" + error;
					}
					if (resultMessage.ToLower().Contains("error"))
					{
						MessageBox.Show("error");

					}
					else
					{
                        MessageBox.Show("success");
                    }
				}
			});
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000028F3 File Offset: 0x00000AF3
		
		private void mact5_Click(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000028F8 File Offset: 0x00000AF8
		
		private async void mact7_Click(object sender, RoutedEventArgs e)
		{
			this.mw.Category.IsEnabled = false;
			this.mw.ABCB.IsEnabled = false;
			this.ManualActAnim();
			MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "act");
			string keyPath = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion";
			string valueName = "EditionID";
			string ed = "Enterprise";
			using (RegistryKey key = Registry.LocalMachine.OpenSubKey(keyPath))
			{
				ed = key.GetValue(valueName).ToString();
			}
			if (ed != null)
			{
				switch (ed.Length)
				{
				case 4:
					if (ed == "Core")
					{
						this.kmskey = "TX9XD-98N7V-6WMQ6-BX7FG-H8Q99";
					}
					break;
				case 9:
					if (ed == "Education")
					{
						this.kmskey = "NW6C2-QMPVW-D7KKK-3GKT6-VCFB2";
					}
					break;
				case 10:
					if (ed == "Enterprise")
					{
						this.kmskey = "NPPR9-FWDCX-D2C8J-H872K-2YT43";
					}
					break;
				case 11:
					if (ed == "EnterpriseS")
					{
						this.kmskey = "M7XTQ-FN8P6-TTKYV-9D4CC-J462D";
					}
					break;
				case 12:
				{
					char c = ed[3];
					if (c != 'E')
					{
						if (c == 'f')
						{
							if (ed == "Professional")
							{
								this.kmskey = "W269N-WFGWX-YVC9B-4J6C9-T83GX";
							}
						}
					}
					else if (ed == "ProEducation")
					{
						this.kmskey = "NW6C2-QMPVW-D7KKK-3GKT6-VCFB2";
					}
					break;
				}
				case 13:
					if (ed == "IoTEnterprise")
					{
						this.kmskey = "NPPR9-FWDCX-D2C8J-H872K-2YT43";
					}
					break;
				case 14:
					if (ed == "IoTEnterpriseS")
					{
						this.kmskey = "KBN8V-HFGQ4-MGXVD-347P6-PDQGT";
					}
					break;
				case 18:
					if (ed == "CoreSingleLanguage")
					{
						this.kmskey = "TX9XD-98N7V-6WMQ6-BX7FG-H8Q99";
					}
					break;
				}
			}
			await this.CMDAsync("cscript C:\\Windows\\System32\\slmgr.vbs /ipk " + this.kmskey, 1);
			await this.CMDAsyncFinal("chcp 1251 && cscript C:\\Windows\\System32\\slmgr.vbs /ato", true);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002930 File Offset: 0x00000B30
		
		private async Task CMDAsyncFinal(string command, bool isfinal)
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
			string languageCode = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> act = MainWindow.Localization.LoadLocalization(languageCode, "act");
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = "cmd.exe",
				Arguments = "/C " + command,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true,
				StandardOutputEncoding = Encoding.GetEncoding(866),
				StandardErrorEncoding = Encoding.GetEncoding(866)
			};
			await Task.Run(delegate
			{
				using (Process process = new Process())
				{
					process.StartInfo = startInfo;
					process.Start();
					string output = process.StandardOutput.ReadToEnd();
					string error = process.StandardError.ReadToEnd();
					process.WaitForExit();
					string resultMessage = (string.IsNullOrEmpty(output) ? "" : output);
					if (!string.IsNullOrEmpty(error))
					{
						resultMessage = resultMessage + "\n\nError:\n" + error;
					}
					string resultLower = resultMessage.ToLower();
					if (resultLower.Contains("product activated successfully") || resultLower.Contains("успешно"))
					{
						Dispatcher dispatcher = this.Dispatcher;
                        MessageBox.Show("success");
                    }
					else if (resultLower.Contains("error") || resultLower.Contains("ошибка") || resultLower.Contains("0x"))
					{
                        MessageBox.Show("error");
                    }
					Dispatcher dispatcher3 = this.Dispatcher;
				}
			});
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000297C File Offset: 0x00000B7C
		private void LoadLang()
		{
			Dictionary<string, Dictionary<string, string>> act = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "act");
			this.label.Text = act["main"]["label"];
			this.hwid.Text = act["main"]["hwid"];
			this.autoact.Content = act["main"]["button20"];
			this.autooffact.Content = act["main"]["button20"];
			this.mact3.Content = act["main"]["button20"];
			this.mact7.Content = act["main"]["button20"];
			this.mact1.Text = act["main"]["step1"];
			this.mact6.Text = act["main"]["step3"];
			this.mact9.Text = act["main"]["kms"];
			this.offi.Text = act["main"]["offi"];
			this.t.Text = act["status"]["inprog"];
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002B07 File Offset: 0x00000D07
		
		private void autooffact_Click(object sender, RoutedEventArgs e)
		{
			this.OffiActAnim();
			this.OffiAct();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002B18 File Offset: 0x00000D18
		private async void OffiAct()
		{
			try
			{
				this.mw.Category.IsEnabled = false;
				this.mw.ABCB.IsEnabled = false;
				string languageCode = Settings.Default.lang ?? "en";
				Dictionary<string, Dictionary<string, string>> act = MainWindow.Localization.LoadLocalization(languageCode, "act");
				string cmdContent = await this.GetEmbeddedCmdContentAsync("MakuTweakerNew.Office.cmd");
				string result = await this.ExecuteCommandAsync(cmdContent);
				if (result.Contains("permanently activated"))
				{
					SystemSounds.Asterisk.Play();
					this.mw.ChSt(act["status"]["success"]);
				}
				else if (result.Contains("missing"))
				{
					this.mw.ChSt(act["status"]["err"]);
					MessageBox.Show(act["status"]["offierr"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				else
				{
					this.mw.ChSt(act["status"]["err"]);
					MessageBox.Show(act["status"]["offierr"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				this.PostOffiActAnim();
				this.mw.Category.IsEnabled = true;
				this.mw.ABCB.IsEnabled = true;
				act = null;
			}
			catch
			{
				Dictionary<string, Dictionary<string, string>> act2 = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "act");
				this.mw.ChSt(act2["status"]["err"]);
				MessageBox.Show(act2["status"]["offierr"], "MakuTweaker", MessageBoxButton.OK, MessageBoxImage.Hand);
				this.PostOffiActAnim();
				this.mw.Category.IsEnabled = true;
				this.mw.ABCB.IsEnabled = true;
			}
		}

		private MainWindow mw = (MainWindow)Application.Current.MainWindow;
		private string kms;
		private string kmskey;
	}
}

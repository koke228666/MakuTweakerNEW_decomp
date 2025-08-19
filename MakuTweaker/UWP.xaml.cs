using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using ModernWpf.Controls;

namespace MakuTweakerNew
{
	// Token: 0x02000012 RID: 18
	public partial class UWP : global::System.Windows.Controls.Page
	{
		// Token: 0x060000EF RID: 239 RVA: 0x0000E8C2 File Offset: 0x0000CAC2
		public UWP()
		{
			this.InitializeComponent();
			this.LoadLang();
			this.CheckInstalledUWPAppsAsync(true);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000E8F4 File Offset: 0x0000CAF4
		private void CheckInstalledUWPAppsAsync(bool anim)
		{
			// nihooya
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000E934 File Offset: 0x0000CB34
		
		private bool IsAppInstalled(string appId)
		{
			bool flag;
			try
			{
				flag = this.GetInstalledUWPApps().Contains(appId);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error checking app " + appId + ": " + ex.Message, "App Check Error", MessageBoxButton.OK, MessageBoxImage.Hand);
				flag = false;
			}
			return flag;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000E98C File Offset: 0x0000CB8C
		
		private List<string> GetInstalledUWPApps()
		{
			List<string> installedApps = new List<string>();
			try
			{
				string script = "\r\n                    Get-AppxPackage | Select-Object -ExpandProperty Name\r\n                ";
				using (Process process = Process.Start(new ProcessStartInfo
				{
					FileName = "powershell.exe",
					Arguments = "-Command \"" + script + "\"",
					RedirectStandardOutput = true,
					UseShellExecute = false,
					CreateNoWindow = true
				}))
				{
					using (StreamReader reader = process.StandardOutput)
					{
						string output = reader.ReadToEnd();
						if (string.IsNullOrEmpty(output))
						{
							MessageBox.Show("No output received from PowerShell.");
						}
						else
						{
							installedApps = output.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).ToList<string>();
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error executing PowerShell: " + ex.Message, "PowerShell Error", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			return installedApps;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000EA90 File Offset: 0x0000CC90
		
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

		// Token: 0x060000F4 RID: 244 RVA: 0x0000EAFC File Offset: 0x0000CCFC
		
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

		// Token: 0x060000F5 RID: 245 RVA: 0x0000EB68 File Offset: 0x0000CD68
		private void FadeInAll1()
		{
			this.FadeIn(this.u1, 300.0);
			this.FadeIn(this.u2, 300.0);
			this.FadeIn(this.u3, 300.0);
			this.FadeIn(this.u4, 300.0);
			this.FadeIn(this.u5, 300.0);
			this.FadeIn(this.u6, 300.0);
			this.FadeIn(this.u7, 300.0);
			this.FadeIn(this.u8, 300.0);
			this.FadeIn(this.u9, 300.0);
			this.FadeIn(this.u10, 300.0);
			this.FadeIn(this.u11, 300.0);
			this.FadeIn(this.u12, 300.0);
			this.FadeIn(this.u13, 300.0);
			this.FadeIn(this.u14, 300.0);
			this.FadeIn(this.u15, 300.0);
			this.FadeIn(this.u16, 300.0);
			this.FadeIn(this.u17, 300.0);
			this.FadeIn(this.u18, 300.0);
			this.FadeIn(this.u19, 300.0);
			this.FadeIn(this.u20, 300.0);
			this.FadeIn(this.u21, 300.0);
			this.FadeIn(this.u22, 300.0);
			this.FadeIn(this.u23, 300.0);
			this.FadeIn(this.u24, 300.0);
			this.FadeIn(this.u25, 300.0);
			this.FadeIn(this.u26, 300.0);
			this.FadeIn(this.u27, 300.0);
			this.FadeIn(this.u28, 300.0);
			this.FadeIn(this.b, 300.0);
			this.FadeIn(this.view, 300.0);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000EDEC File Offset: 0x0000CFEC
		private async void FadeOutAll1()
		{
			this.FadeOut(this.p, 300.0);
			this.FadeOut(this.t, 300.0);
			this.FadeOut(this.skip, 300.0);
			this.skip.IsEnabled = false;
			await Task.Delay(300);
			this.skip.Visibility = Visibility.Collapsed;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000EE23 File Offset: 0x0000D023
		private void FadeInAll2()
		{
			this.FadeIn(this.p, 300.0);
			this.FadeIn(this.t, 300.0);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000EE50 File Offset: 0x0000D050
		private void FadeOutAll2()
		{
			this.FadeOut(this.u1, 300.0);
			this.FadeOut(this.u2, 300.0);
			this.FadeOut(this.u3, 300.0);
			this.FadeOut(this.u4, 300.0);
			this.FadeOut(this.u5, 300.0);
			this.FadeOut(this.u6, 300.0);
			this.FadeOut(this.u7, 300.0);
			this.FadeOut(this.u8, 300.0);
			this.FadeOut(this.u9, 300.0);
			this.FadeOut(this.u10, 300.0);
			this.FadeOut(this.u11, 300.0);
			this.FadeOut(this.u12, 300.0);
			this.FadeOut(this.u13, 300.0);
			this.FadeOut(this.u14, 300.0);
			this.FadeOut(this.u15, 300.0);
			this.FadeOut(this.u16, 300.0);
			this.FadeOut(this.u17, 300.0);
			this.FadeOut(this.u18, 300.0);
			this.FadeOut(this.u19, 300.0);
			this.FadeOut(this.u20, 300.0);
			this.FadeOut(this.u21, 300.0);
			this.FadeOut(this.u22, 300.0);
			this.FadeOut(this.u23, 300.0);
			this.FadeOut(this.u24, 300.0);
			this.FadeOut(this.u25, 300.0);
			this.FadeOut(this.u26, 300.0);
			this.FadeOut(this.u27, 300.0);
			this.FadeOut(this.u28, 300.0);
			this.FadeOut(this.b, 300.0);
			this.FadeOut(this.view, 300.0);
			this.u1.IsEnabled = false;
			this.u2.IsEnabled = false;
			this.u3.IsEnabled = false;
			this.u4.IsEnabled = false;
			this.u5.IsEnabled = false;
			this.u6.IsEnabled = false;
			this.u7.IsEnabled = false;
			this.u8.IsEnabled = false;
			this.u9.IsEnabled = false;
			this.u10.IsEnabled = false;
			this.u11.IsEnabled = false;
			this.u12.IsEnabled = false;
			this.u13.IsEnabled = false;
			this.u14.IsEnabled = false;
			this.u15.IsEnabled = false;
			this.u16.IsEnabled = false;
			this.u17.IsEnabled = false;
			this.u18.IsEnabled = false;
			this.u19.IsEnabled = false;
			this.u20.IsEnabled = false;
			this.u21.IsEnabled = false;
			this.u22.IsEnabled = false;
			this.u23.IsEnabled = false;
			this.u24.IsEnabled = false;
			this.u25.IsEnabled = false;
			this.u26.IsEnabled = false;
			this.u27.IsEnabled = false;
			this.u28.IsEnabled = false;
			this.b.IsEnabled = false;
			this.view.IsEnabled = false;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000F23C File Offset: 0x0000D43C
		
		private async void b_Click(object sender, RoutedEventArgs e)
		{
			string languageCode = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> uwp = MainWindow.Localization.LoadLocalization(languageCode, "uwp");
			int count = 0;
			foreach (ModernWpf.Controls.ToggleSwitch toggle in new ModernWpf.Controls.ToggleSwitch[]
			{
				this.u1, this.u2, this.u3, this.u4, this.u5, this.u6, this.u7, this.u8, this.u9, this.u10,
				this.u11, this.u12, this.u13, this.u14, this.u15, this.u16, this.u17, this.u18, this.u19, this.u20,
				this.u21, this.u22, this.u23, this.u24, this.u25, this.u26, this.u27, this.u28
			})
			{
				if (toggle.IsOn)
				{
					if (toggle != this.u8)
					{
						if (toggle == this.u23)
						{
							ILOVEMAKUTWEAKERDialog dialog = new ILOVEMAKUTWEAKERDialog("Microsoft Store");
							await dialog.ShowAsync();
							TaskAwaiter<int> taskAwaiter = dialog.TaskCompletionSource.Task.GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
                                MessageBox.Show("error");
                            }
							if (taskAwaiter.GetResult() != 0)
							{
								count++;
								dialog = null;
								goto IL_03F3;
							}
						}
						else if (toggle == this.u24)
						{
							ILOVEMAKUTWEAKERDialog dialog = new ILOVEMAKUTWEAKERDialog("Xbox");
							await dialog.ShowAsync();
							TaskAwaiter<int> taskAwaiter = dialog.TaskCompletionSource.Task.GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
                                MessageBox.Show("error");
                            }
							if (taskAwaiter.GetResult() != 0)
							{
								count += 5;
								dialog = null;
								goto IL_03F3;
							}
						}
						else
						{
							if (toggle == this.u25)
							{
								count += 2;
								goto IL_03F3;
							}
							count++;
							goto IL_03F3;
						}
						return;
					}
					count += 3;
				}
				IL_03F3:;
			}
			ModernWpf.Controls.ToggleSwitch[] array = null;
			if (count > 0)
			{
				TextBlock textBlock = this.t;
                textBlock.Text = $"{uwp["status"]["started"]} 0/{count}";
                this.mw.Category.IsEnabled = false;
				this.mw.ABCB.IsEnabled = false;
				this.p.Maximum = (double)count;
				this.p.Value = 0.0;
				this.FadeInAll2();
				switch (this.mode)
				{
				case 0:
					this.FadeOutBloat();
					break;
				case 1:
					this.FadeOutBloat();
					this.FadeOutPopular();
					break;
				case 2:
					this.FadeInAll1();
					this.FadeOutAll2();
					break;
				}
				await Task.Delay(300);
				this.b.Visibility = Visibility.Collapsed;
				foreach (ValueTuple<ModernWpf.Controls.ToggleSwitch, string> valueTuple in new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>[]
				{
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u1, "Microsoft.MixedReality.Portal"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u2, "Microsoft.MicrosoftSolitaireCollection"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u3, "Microsoft.Messaging"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u4, "Microsoft.549981C3F5F10"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u5, "Microsoft.GetHelp"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u6, "Microsoft.WindowsFeedbackHub"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u7, "Microsoft.Windows.DevHome"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u8, "Microsoft.MSPaint"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u8, "Microsoft.3DBuilder"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u8, "Microsoft.Microsoft3DViewer"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u9, "Microsoft.YourPhone"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u10, "Microsoft.WindowsMaps"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u11, "Microsoft.PowerAutomateDesktop"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u12, "Clipchamp.Clipchamp"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u13, "microsoft.windowscommunicationsapps"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u14, "Microsoft.Office.OneNote"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u15, "Microsoft.ZuneMusic"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u16, "Microsoft.ZuneVideo"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u17, "Microsoft.WindowsCamera"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u18, "Microsoft.BingNews"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u19, "Microsoft.BingWeather"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u20, "Microsoft.MicrosoftStickyNotes"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u21, "Microsoft.Getstarted"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u22, "Microsoft.WindowsSoundRecorder"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u23, "Microsoft.WindowsStore"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u24, "Microsoft.XboxApp"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u24, "Microsoft.GamingApp"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u24, "Microsoft.Xbox.TCUI"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u24, "Microsoft.XboxSpeechToTextOverlay"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u24, "Microsoft.XboxGameCallableUI"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u25, "Microsoft.People"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u25, "Microsoft.Windows.PeopleExperienceHost"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u26, "Microsoft.SkypeApp"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u27, "Microsoft.WindowsAlarms"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.u28, "Microsoft.OutlookForWindows")
				})
				{
					ModernWpf.Controls.ToggleSwitch toggle2 = valueTuple.Item1;
					string packageName = valueTuple.Item2;
					if (toggle2.IsOn)
					{
						await this.RemovePackageAsync(packageName);
						this.p.Value += 1.0;
						TextBlock textBlock2 = this.t;
                        textBlock2.Text = $"{uwp["status"]["started"]} {this.p.Value}/{count}";
                    }
                }
				ValueTuple<ModernWpf.Controls.ToggleSwitch, string>[] array2 = null;
				this.p.Value = 0.0;
				this.p.Maximum = 27.0;
				this.isSkipped = false;
				this.view.SelectedIndex = 0;
				this.FadeInBloat();
				this.FadeOutAll1();
				SystemSounds.Asterisk.Play();
				this.mw.ChSt(uwp["status"]["complete"]);
				this.mw.Category.IsEnabled = true;
				this.mw.ABCB.IsEnabled = true;
				this.u1.IsOn = false;
				this.u2.IsOn = false;
				this.u3.IsOn = false;
				this.u4.IsOn = false;
				this.u5.IsOn = false;
				this.u6.IsOn = false;
				this.u7.IsOn = false;
				this.u8.IsOn = false;
				this.u9.IsOn = false;
				this.u10.IsOn = false;
				this.u11.IsOn = false;
				this.u12.IsOn = false;
				this.u13.IsOn = false;
				this.u14.IsOn = false;
				this.u15.IsOn = false;
				this.u16.IsOn = false;
				this.u17.IsOn = false;
				this.u18.IsOn = false;
				this.u19.IsOn = false;
				this.u20.IsOn = false;
				this.u21.IsOn = false;
				this.u22.IsOn = false;
				this.u23.IsOn = false;
				this.u24.IsOn = false;
				this.u25.IsOn = false;
				this.u26.IsOn = false;
				this.u27.IsOn = false;
				this.u28.IsOn = false;
				this.u1.IsEnabled = false;
				this.u2.IsEnabled = false;
				this.u3.IsEnabled = false;
				this.u4.IsEnabled = false;
				this.u5.IsEnabled = false;
				this.u6.IsEnabled = false;
				this.u7.IsEnabled = false;
				this.u8.IsEnabled = false;
				this.u9.IsEnabled = false;
				this.u10.IsEnabled = false;
				this.u11.IsEnabled = false;
				this.u12.IsEnabled = false;
				this.u13.IsEnabled = false;
				this.u14.IsEnabled = false;
				this.u15.IsEnabled = false;
				this.u16.IsEnabled = false;
				this.u17.IsEnabled = false;
				this.u18.IsEnabled = false;
				this.u19.IsEnabled = false;
				this.u20.IsEnabled = false;
				this.u21.IsEnabled = false;
				this.u22.IsEnabled = false;
				this.u23.IsEnabled = false;
				this.u24.IsEnabled = false;
				this.u25.IsEnabled = false;
				this.u26.IsEnabled = false;
				this.u27.IsEnabled = false;
				this.u28.IsEnabled = false;
				this.b.IsEnabled = false;
				this.b.Visibility = Visibility.Visible;
				this.CheckInstalledUWPAppsAsync(false);
			}
			else
			{
				this.mw.ChSt(uwp["status"]["noapps"]);
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000F274 File Offset: 0x0000D474
		
		private async Task RemovePackageAsync(string packageName)
		{
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = "powershell.exe",
				Arguments = "-Command \"& {Get-AppxPackage -name \"" + packageName + "\" | Remove-AppxPackage}\"",
				WindowStyle = ProcessWindowStyle.Hidden,
				CreateNoWindow = true,
				UseShellExecute = false
			};
			Process process = new Process();
			process.StartInfo = startInfo;
			await Task.Run(delegate
			{
				process.Start();
				process.WaitForExit();
			});
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000F2B7 File Offset: 0x0000D4B7
		
		private void button1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000F2B9 File Offset: 0x0000D4B9
		
		private void skip_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.isSkipped = true;
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource;
			if (cancellationTokenSource == null)
			{
				return;
			}
			cancellationTokenSource.Cancel();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000F2D4 File Offset: 0x0000D4D4
		private void FadeInPopular()
		{
			this.u15.Visibility = Visibility.Visible;
			this.u16.Visibility = Visibility.Visible;
			this.u17.Visibility = Visibility.Visible;
			this.u9.Visibility = Visibility.Visible;
			this.FadeIn(this.u16, 300.0);
			this.FadeIn(this.u15, 300.0);
			this.FadeIn(this.u17, 300.0);
			this.FadeIn(this.u9, 300.0);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000F368 File Offset: 0x0000D568
		private void FadeInNecessary()
		{
			this.u23.Visibility = Visibility.Visible;
			this.u24.Visibility = Visibility.Visible;
			this.FadeIn(this.u23, 300.0);
			this.FadeIn(this.u24, 300.0);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
		private async void FadeOutPopular()
		{
			this.FadeOut(this.u16, 300.0);
			this.FadeOut(this.u15, 300.0);
			this.FadeOut(this.u17, 300.0);
			this.FadeOut(this.u9, 300.0);
			await Task.Delay(300);
			this.u15.Visibility = Visibility.Collapsed;
			this.u16.Visibility = Visibility.Collapsed;
			this.u17.Visibility = Visibility.Collapsed;
			this.u9.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000F3F0 File Offset: 0x0000D5F0
		private async void FadeOutNecessary()
		{
			this.FadeOut(this.u23, 300.0);
			this.FadeOut(this.u24, 300.0);
			await Task.Delay(300);
			this.u23.Visibility = Visibility.Collapsed;
			this.u24.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000F428 File Offset: 0x0000D628
		private void FadeInBloat()
		{
			this.FadeIn(this.u1, 300.0);
			this.FadeIn(this.u2, 300.0);
			this.FadeIn(this.u3, 300.0);
			this.FadeIn(this.u4, 300.0);
			this.FadeIn(this.u5, 300.0);
			this.FadeIn(this.u6, 300.0);
			this.FadeIn(this.u7, 300.0);
			this.FadeIn(this.u8, 300.0);
			this.FadeIn(this.u10, 300.0);
			this.FadeIn(this.u11, 300.0);
			this.FadeIn(this.u12, 300.0);
			this.FadeIn(this.u13, 300.0);
			this.FadeIn(this.u14, 300.0);
			this.FadeIn(this.u18, 300.0);
			this.FadeIn(this.u19, 300.0);
			this.FadeIn(this.u20, 300.0);
			this.FadeIn(this.u21, 300.0);
			this.FadeIn(this.u22, 300.0);
			this.FadeIn(this.u25, 300.0);
			this.FadeIn(this.u26, 300.0);
			this.FadeIn(this.u27, 300.0);
			this.FadeIn(this.u28, 300.0);
			this.FadeIn(this.b, 300.0);
			this.FadeIn(this.view, 300.0);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000F630 File Offset: 0x0000D830
		private void FadeOutBloat()
		{
			this.FadeOut(this.u1, 300.0);
			this.FadeOut(this.u2, 300.0);
			this.FadeOut(this.u3, 300.0);
			this.FadeOut(this.u4, 300.0);
			this.FadeOut(this.u5, 300.0);
			this.FadeOut(this.u6, 300.0);
			this.FadeOut(this.u7, 300.0);
			this.FadeOut(this.u8, 300.0);
			this.FadeOut(this.u10, 300.0);
			this.FadeOut(this.u11, 300.0);
			this.FadeOut(this.u12, 300.0);
			this.FadeOut(this.u13, 300.0);
			this.FadeOut(this.u14, 300.0);
			this.FadeOut(this.u18, 300.0);
			this.FadeOut(this.u19, 300.0);
			this.FadeOut(this.u20, 300.0);
			this.FadeOut(this.u21, 300.0);
			this.FadeOut(this.u22, 300.0);
			this.FadeOut(this.u25, 300.0);
			this.FadeOut(this.u26, 300.0);
			this.FadeOut(this.u27, 300.0);
			this.FadeOut(this.u28, 300.0);
			this.FadeOut(this.b, 300.0);
			this.FadeOut(this.view, 300.0);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000F838 File Offset: 0x0000DA38
		
		private async void view_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			switch (this.view.SelectedIndex)
			{
			case 0:
				if (this.mode == 1)
				{
					this.FadeOutPopular();
				}
				if (this.mode == 2)
				{
					this.FadeOutNecessary();
					this.FadeOutPopular();
				}
				this.mode = 0;
				this.view.IsEnabled = false;
				await Task.Delay(300);
				this.view.IsEnabled = true;
				break;
			case 1:
				if (this.mode == 0)
				{
					this.FadeInPopular();
				}
				else if (this.mode == 2)
				{
					this.FadeOutNecessary();
				}
				this.mode = 1;
				this.view.IsEnabled = false;
				await Task.Delay(300);
				this.view.IsEnabled = true;
				break;
			case 2:
				if (this.mode == 0)
				{
					this.FadeInNecessary();
					this.FadeInPopular();
				}
				else if (this.mode == 1)
				{
					this.FadeInNecessary();
				}
				this.mode = 2;
				this.view.IsEnabled = false;
				await Task.Delay(300);
				this.view.IsEnabled = true;
				break;
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000F870 File Offset: 0x0000DA70
		private void LoadLang()
		{
			Dictionary<string, Dictionary<string, string>> uwp = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "uwp");
			this.label.Text = uwp["main"]["label"];
			this.info1.Text = uwp["main"]["info1"];
			this.info2.Text = uwp["main"]["info2"];
			this.u3.OffContent = uwp["main"]["u3"];
			this.u5.OffContent = uwp["main"]["u5"];
			this.u6.OffContent = uwp["main"]["u6"];
			this.u9.OffContent = uwp["main"]["u9"];
			this.u10.OffContent = uwp["main"]["u10"];
			this.u13.OffContent = uwp["main"]["u13"];
			this.u15.OffContent = uwp["main"]["u15"];
			this.u16.OffContent = uwp["main"]["u16"];
			this.u17.OffContent = uwp["main"]["u17"];
			this.u18.OffContent = uwp["main"]["u18"];
			this.u19.OffContent = uwp["main"]["u19"];
			this.u20.OffContent = uwp["main"]["u20"];
			this.u22.OffContent = uwp["main"]["u22"];
			this.u27.OffContent = uwp["main"]["u27"];
			this.u3.OnContent = uwp["main"]["u3"];
			this.u5.OnContent = uwp["main"]["u5"];
			this.u6.OnContent = uwp["main"]["u6"];
			this.u9.OnContent = uwp["main"]["u9"];
			this.u10.OnContent = uwp["main"]["u10"];
			this.u13.OnContent = uwp["main"]["u13"];
			this.u15.OnContent = uwp["main"]["u15"];
			this.u16.OnContent = uwp["main"]["u16"];
			this.u17.OnContent = uwp["main"]["u17"];
			this.u18.OnContent = uwp["main"]["u18"];
			this.u19.OnContent = uwp["main"]["u19"];
			this.u20.OnContent = uwp["main"]["u20"];
			this.u22.OnContent = uwp["main"]["u22"];
			this.u27.OnContent = uwp["main"]["u27"];
			this.mode1.Content = uwp["main"]["mode1"];
			this.mode2.Content = uwp["main"]["mode2"];
			this.mode3.Content = uwp["main"]["mode3"];
			this.b.Content = uwp["main"]["b"];
			this.skip.Text = uwp["main"]["skip"];
			this.t.Text = uwp["main"]["chk"];
		}

		// Token: 0x04000120 RID: 288
		private bool isSkipped;

		// Token: 0x04000121 RID: 289
		
		private CancellationTokenSource cancellationTokenSource;

		// Token: 0x04000122 RID: 290
		
		private MainWindow mw = (MainWindow)Application.Current.MainWindow;

		// Token: 0x04000123 RID: 291
		private int mode;
	}
}

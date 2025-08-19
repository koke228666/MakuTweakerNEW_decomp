using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Media;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using ModernWpf.Controls;

namespace MakuTweakerNew
{
	// Token: 0x0200000A RID: 10
	public partial class Other : global::System.Windows.Controls.Page
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00007A8C File Offset: 0x00005C8C
		public Other()
		{
			this.InitializeComponent();
			this.checkReg();
			this.LoadLang();
			this.isLoaded = true;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00007AC2 File Offset: 0x00005CC2
		
		private void t3_Toggled(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00007AC4 File Offset: 0x00005CC4
		
		private void t5_Toggled(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00007AC6 File Offset: 0x00005CC6
		
		private void t6_Toggled(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00007AC8 File Offset: 0x00005CC8
		
		private void t7_Toggled(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00007ACA File Offset: 0x00005CCA
		
		private void t8_Toggled(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00007ACC File Offset: 0x00005CCC
		
		private void t9_Toggled(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00007AD0 File Offset: 0x00005CD0
		private void LoadLang()
		{
			string text = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> app = MainWindow.Localization.LoadLocalization(text, "app");
			MainWindow.Localization.LoadLocalization(text, "base");
			this.label.Text = app["main"]["label"];
			this.start.Content = app["main"]["start"];
			this.stop.Content = app["main"]["stop"];
			this.skip.Content = app["main"]["skip"];
			this.winget.Content = app["main"]["winget"];
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00007BA7 File Offset: 0x00005DA7
		private void checkReg()
		{
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00007BAC File Offset: 0x00005DAC
		
		private async void start_Click(object sender, RoutedEventArgs e)
		{
			string languageCode = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> app = MainWindow.Localization.LoadLocalization(languageCode, "app");
			int count = 0;
			ModernWpf.Controls.ToggleSwitch[] array = new ModernWpf.Controls.ToggleSwitch[]
			{
				this.a1, this.a2, this.a3, this.a4, this.a5, this.a6, this.a7, this.a8, this.a9, this.a10,
				this.a11, this.a12, this.a13, this.a14, this.a15, this.a16, this.a17, this.a18, this.a19, this.a20,
				this.a21, this.a22, this.a23, this.a24
			};
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].IsOn)
				{
					int num = count;
					count = num + 1;
				}
			}
			if (count > 0)
			{
				this.FadeOutAll();
				this.FadeIn(this.p, 300.0);
				this.FadeIn(this.t, 300.0);
				this.start.Visibility = Visibility.Collapsed;
				this.winget.Visibility = Visibility.Collapsed;
				this.skip.Visibility = Visibility.Visible;
				this.stop.Visibility = Visibility.Visible;
				this.cancl = new CancellationTokenSource();
				CancellationToken token = this.cancl.Token;
				TextBlock textBlock = this.t;
                textBlock.Text = $"{app["status"]["inst"]} | 0/{count}";
                this.mw.Category.IsEnabled = false;
				this.mw.ABCB.IsEnabled = false;
				this.p.Maximum = (double)count;
				this.p.Value = 0.0;
				await Task.Delay(300);
				ValueTuple<ModernWpf.Controls.ToggleSwitch, string>[] appPackages = new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>[]
				{
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a1, "Google.Chrome"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a2, "Telegram.TelegramDesktop"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a3, "7zip.7zip"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a4, "Valve.Steam"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a5, "Discord.Discord"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a6, "OBSProject.OBSStudio"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a7, "VideoLAN.VLC"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a8, "clsid2.mpc-hc"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a9, "voidtools.Everything"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a10, "Spotify.Spotify"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a11, "dotPDN.PaintDotNet"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a12, "qBittorrent.qBittorrent"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a13, "Mozilla.Firefox"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a14, "Vivaldi.Vivaldi"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a15, "64Gram.64Gram"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a16, "HandBrake.HandBrake"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a17, "ByteDance.CapCut"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a18, "Audacity.Audacity"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a19, "AnyDesk.AnyDesk"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a20, "ShareX.ShareX"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a21, "RamenSoftware.Windhawk"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a22, "CrystalDewWorld.CrystalDiskInfo"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a23, "PrismLauncher.PrismLauncher"),
					new ValueTuple<ModernWpf.Controls.ToggleSwitch, string>(this.a24, "Notepad++.Notepad++")
				};
				foreach (ValueTuple<ModernWpf.Controls.ToggleSwitch, string> valueTuple in appPackages)
				{
					ModernWpf.Controls.ToggleSwitch toggle = valueTuple.Item1;
					string packageName = valueTuple.Item2;
					if (token.IsCancellationRequested)
					{
						this.t.Text = app["status"]["instC"];
						break;
					}
					if (toggle.IsOn)
					{
						TextBlock textBlock2 = this.t;
                        textBlock2.Text = $"{app["status"]["inst"]} | {packageName} | {this.p.Value}/{count}";
                        TaskAwaiter<bool> taskAwaiter = this.InstallApp(packageName, token).GetAwaiter();
						if (!taskAwaiter.IsCompleted)
						{
                            MessageBox.Show("error");
                        }
						if (!taskAwaiter.GetResult())
						{
							this.t.Text = app["status"]["instC"];
							this.p.ShowError = true;
							break;
						}
						this.p.Value += 1.0;
					}
				}
				ValueTuple<ModernWpf.Controls.ToggleSwitch, string>[] array2 = null;
				this.FadeInAll();
				this.FadeOut(this.p, 300.0);
				this.FadeOut(this.t, 300.0);
				this.start.Visibility = Visibility.Visible;
				this.winget.Visibility = Visibility.Visible;
				this.skip.Visibility = Visibility.Collapsed;
				this.stop.Visibility = Visibility.Collapsed;
				this.mw.Category.IsEnabled = true;
				this.mw.ABCB.IsEnabled = true;
				if (!token.IsCancellationRequested)
				{
					this.t.Text = app["status"]["instS"];
					SystemSounds.Asterisk.Play();
				}
				token = default(CancellationToken);
			}
			else
			{
				this.mw.ChSt(app["status"]["havent"]);
				SystemSounds.Asterisk.Play();
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00007BE4 File Offset: 0x00005DE4
		
		private async Task<bool> InstallApp(string packageName, CancellationToken token)
		{
            MessageBox.Show("not today bro");
            return false;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00007C38 File Offset: 0x00005E38
		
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

		// Token: 0x0600007F RID: 127 RVA: 0x00007CA4 File Offset: 0x00005EA4
		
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

		// Token: 0x06000080 RID: 128 RVA: 0x00007D10 File Offset: 0x00005F10
		private void FadeOutAll()
		{
			foreach (ModernWpf.Controls.ToggleSwitch toggles in new ModernWpf.Controls.ToggleSwitch[]
			{
				this.a1, this.a2, this.a3, this.a4, this.a5, this.a6, this.a7, this.a8, this.a9, this.a10,
				this.a11, this.a12, this.a13, this.a14, this.a15, this.a16, this.a17, this.a18, this.a19, this.a20,
				this.a21, this.a22, this.a23, this.a24
			})
			{
				this.FadeOut(toggles, 300.0);
				toggles.IsEnabled = false;
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00007E38 File Offset: 0x00006038
		private void FadeInAll()
		{
			foreach (ModernWpf.Controls.ToggleSwitch toggles in new ModernWpf.Controls.ToggleSwitch[]
			{
				this.a1, this.a2, this.a3, this.a4, this.a5, this.a6, this.a7, this.a8, this.a9, this.a10,
				this.a11, this.a12, this.a13, this.a14, this.a15, this.a16, this.a17, this.a18, this.a19, this.a20,
				this.a21, this.a22, this.a23, this.a24
			})
			{
				this.FadeIn(toggles, 300.0);
				toggles.IsEnabled = true;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00007F5D File Offset: 0x0000615D
		
		private void stop_Click(object sender, RoutedEventArgs e)
		{
			CancellationTokenSource cancellationTokenSource = this.cancl;
			if (cancellationTokenSource == null)
			{
				return;
			}
			cancellationTokenSource.Cancel();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00007F70 File Offset: 0x00006170
		
		private async void skip_Click(object sender, RoutedEventArgs e)
		{
			this.skipcur = true;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00007FA8 File Offset: 0x000061A8
		
		private void winget_Click(object sender, RoutedEventArgs e)
		{
			ProcessStartInfo pcs = new ProcessStartInfo
			{
				FileName = "ms-windows-store://pdp/?productId=9NBLGGH4NNS1",
				UseShellExecute = true
			};
			new Process
			{
				StartInfo = pcs
			}.Start();
		}

		// Token: 0x04000071 RID: 113
		
		private CancellationTokenSource cancl;

		// Token: 0x04000072 RID: 114
		private bool skipcur;

		// Token: 0x04000073 RID: 115
		private bool skipped;

		// Token: 0x04000074 RID: 116
		private bool isLoaded;

		// Token: 0x04000075 RID: 117
		
		private MainWindow mw = (MainWindow)Application.Current.MainWindow;
	}
}

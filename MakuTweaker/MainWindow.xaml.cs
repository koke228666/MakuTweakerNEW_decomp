using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Hardcodet.Wpf.TaskbarNotification;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using MicaWPF.Core.Enums;
using MicaWPF.Core.Helpers;
using MicaWPF.Core.Services;
using Microsoft.Win32;
using ModernWpf.Controls;
using ModernWpf.Media.Animation;
using Newtonsoft.Json;

namespace MakuTweakerNew
{
	// Token: 0x02000009 RID: 9
	public partial class MainWindow : MicaWindow
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00006B60 File Offset: 0x00004D60
		public MainWindow()
		{
			this.InitializeComponent();
			if (this.checkWinVer() < 14393)
			{
				if (global::System.Windows.Forms.MessageBox.Show("Your version of Windows is not supported. To use MakuTweaker, update your system to Windows 10 1607 or higher. Do you want to download MakuTweaker Legacy Windows Edition?\n\nВаша версия Windows неподдерживается. Для использования MakuTweaker, обновитесь до Windows 10 1607 или выше. Вы хотите скачать MakuTweaker для старых Windows?", "MakuTweaker", MessageBoxButtons.YesNo, MessageBoxIcon.Hand) == global::System.Windows.Forms.DialogResult.Yes)
				{
					Process.Start(new ProcessStartInfo("https://adderly.top/mt")
					{
						UseShellExecute = true
					});
				}
				global::System.Windows.Application.Current.Shutdown();
			}
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("MakuTweakerNew.BuildLab.txt"))
			{
				using (StreamReader reader = new StreamReader(stream))
				{
					reader.ReadToEnd();
				}
			}
			if (MicaWPFServiceUtility.ThemeService.CurrentTheme.ToString() == "Light")
			{
				base.Dispatcher.Invoke(delegate
				{
					this.Separator.Stroke = new SolidColorBrush(Colors.Black);
				});
			}
			else
			{
				base.Dispatcher.Invoke(delegate
				{
					this.Separator.Stroke = new SolidColorBrush(Colors.White);
				});
			}
			WindowsTheme currentTheme = WindowsThemeHelper.GetCurrentWindowsTheme();
			base.Dispatcher.Invoke(delegate
			{
				if (currentTheme.ToString() == "Light")
				{
					this.Separator.Stroke = new SolidColorBrush(Colors.Black);
					this.Foreground = new SolidColorBrush(Colors.Black);
					this.MainFrame.Foreground = this.Foreground;
					return;
				}
				this.Separator.Stroke = new SolidColorBrush(Colors.White);
				this.Foreground = new SolidColorBrush(Colors.White);
				this.MainFrame.Foreground = this.Foreground;
			});
			MicaWPFServiceUtility.ThemeService.ThemeChanged.Subscribe(delegate(WindowsTheme windowsTheme)
			{
				string themeString = windowsTheme.ToString();
				base.Dispatcher.Invoke(delegate
				{
					if (themeString == "Light")
					{
						this.Separator.Stroke = new SolidColorBrush(Colors.Black);
						this.Foreground = new SolidColorBrush(Colors.Black);
						this.MainFrame.Foreground = this.Foreground;
						return;
					}
					this.Separator.Stroke = new SolidColorBrush(Colors.White);
					this.Foreground = new SolidColorBrush(Colors.White);
					this.MainFrame.Foreground = this.Foreground;
				});
			});
			this.ExpTimer();
			if (Settings.Default.firRun)
			{
				string lang = CultureInfo.CurrentCulture.Name;
				if (lang != null)
				{
					if (lang.StartsWith("uk-"))
					{
						Settings.Default.lang = "ua";
						Settings.Default.langSI = 2;
						goto IL_031E;
					}
					if (lang.StartsWith("ru-"))
					{
						Settings.Default.lang = "ru";
						Settings.Default.langSI = 1;
						goto IL_031E;
					}
					if (lang.StartsWith("en-"))
					{
						Settings.Default.lang = "en";
						Settings.Default.langSI = 0;
						goto IL_031E;
					}
					if (lang.StartsWith("es-"))
					{
						Settings.Default.lang = "es";
						Settings.Default.langSI = 3;
						goto IL_031E;
					}
					if (lang.StartsWith("pt-"))
					{
						Settings.Default.lang = "pt";
						Settings.Default.langSI = 4;
						goto IL_031E;
					}
					if (lang.StartsWith("de-"))
					{
						Settings.Default.lang = "de";
						Settings.Default.langSI = 5;
						goto IL_031E;
					}
					if (lang.StartsWith("kk-"))
					{
						Settings.Default.lang = "kz";
						Settings.Default.langSI = 6;
						goto IL_031E;
					}
					if (lang.StartsWith("ja-"))
					{
						Settings.Default.lang = "jp";
						Settings.Default.langSI = 7;
						goto IL_031E;
					}
					if (lang.StartsWith("zh-"))
					{
						Settings.Default.lang = "cn";
						Settings.Default.langSI = 8;
						goto IL_031E;
					}
					if (lang.StartsWith("hi-"))
					{
						Settings.Default.lang = "hi";
						Settings.Default.langSI = 9;
						goto IL_031E;
					}
				}
				Settings.Default.lang = "en";
				Settings.Default.langSI = 0;
				IL_031E:
				Settings.Default.firRun = false;
				Settings.Default.Save();
			}
			this.LoadLang(Settings.Default.lang);
			this.CheckForUpd();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00006ED4 File Offset: 0x000050D4
		private void ExpTimer()
		{
			this.ExpRestart = new DispatcherTimer();
			this.ExpRestart.Interval = TimeSpan.FromMilliseconds(1000.0);
			this.ExpRestart.Tick += this.ExpRestart_Tick;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00006F14 File Offset: 0x00005114
		
		private void MicaWindow_Closing(object sender, CancelEventArgs e)
		{
			Settings.Default.b1 = false;
			Settings.Default.b2 = false;
			Settings.Default.b3 = false;
			Settings.Default.b4 = false;
			Settings.Default.b5 = false;
			Settings.Default.b6 = false;
			Settings.Default.b7 = false;
			Settings.Default.b8 = false;
			Settings.Default.b9 = false;
			Settings.Default.b10 = false;
			Settings.Default.b11 = false;
			Settings.Default.pwsh = false;
			Settings.Default.Save();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00006FB0 File Offset: 0x000051B0
		
		private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			this._transitionInfo = new EntranceNavigationTransitionInfo();
			switch (this.Category.SelectedIndex)
			{
			case 0:
				this.MainFrame.Navigate(typeof(Explorer), null, this._transitionInfo);
				break;
			case 1:
				this.MainFrame.Navigate(typeof(WindowsUpdate), null, this._transitionInfo);
				break;
			case 2:
				this.MainFrame.Navigate(typeof(SysAndRec), null, this._transitionInfo);
				break;
			case 3:
				this.MainFrame.Navigate(typeof(UWP), null, this._transitionInfo);
				break;
			case 4:
				this.MainFrame.Navigate(typeof(Personalization), null, this._transitionInfo);
				break;
			case 5:
				this.MainFrame.Navigate(typeof(ContextMenu), null, this._transitionInfo);
				break;
			case 6:
				this.MainFrame.Navigate(typeof(Telemetry), null, this._transitionInfo);
				break;
			case 7:
				this.MainFrame.Navigate(typeof(StartMenuAndTaskbar), null, this._transitionInfo);
				break;
			case 8:
				this.MainFrame.Navigate(typeof(Act), null, this._transitionInfo);
				break;
			case 9:
				this.MainFrame.Navigate(typeof(Other), null, this._transitionInfo);
				break;
			case 10:
				this.MainFrame.Navigate(typeof(QuickSet), null, this._transitionInfo);
				break;
			case 11:
				this.MainFrame.Navigate(typeof(SAT), null, this._transitionInfo);
				break;
			}
			Settings.Default.lastPage = this.Category.SelectedIndex;
			Settings.Default.Save();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000071B5 File Offset: 0x000053B5
		
		private void MicaWindow_PreviewKeyDown(object sender, global::System.Windows.Input.KeyEventArgs e)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000071B7 File Offset: 0x000053B7
		
		private void MicaWindow_PreviewKeyUp(object sender, global::System.Windows.Input.KeyEventArgs e)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000071BC File Offset: 0x000053BC
		
		private void MicaWindow_Loaded(object sender, RoutedEventArgs e)
		{
			if (Settings.Default.satstart)
			{
				this.Category.SelectedIndex = 4;
				return;
			}
			if (Settings.Default.lastPage == -1)
			{
				this.Category.SelectedIndex = 0;
				return;
			}
			this.Category.SelectedIndex = Settings.Default.lastPage;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00007214 File Offset: 0x00005414
		
		public async void ChSt(string st)
		{
			if (!this.isAnimating)
			{
				try
				{
					this.isAnimating = true;
					this.AnimY(this.status, 300.0, 26.0, 0.0);
					this.status.Text = st;
					await Task.Delay(5000);
					this.AnimY(this.status, 300.0, 0.0, 33.0);
				}
				finally
				{
					this.isAnimating = false;
				}
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00007254 File Offset: 0x00005454
		
		public void LoadLang(string lang)
		{
			try
			{
				Dictionary<string, Dictionary<string, string>> basel = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "base");
				this.c1.Content = basel["catname"]["expl"];
				this.c2.Content = basel["catname"]["wu"];
				this.c3.Content = basel["catname"]["sr"];
				this.c4.Content = basel["catname"]["uwp"];
				this.c5.Content = basel["catname"]["per"];
				this.c6.Content = basel["catname"]["cm"];
				this.c7.Content = basel["catname"]["tel"];
				this.c8.Content = basel["catname"]["stask"];
				this.c9.Content = basel["catname"]["act"];
				this.c10.Content = basel["catname"]["oth"];
				this.c11.Content = basel["catname"]["quick"];
				this.c12.Content = basel["catname"]["sat"];
				this.rexplorer.Label = basel["lowtabs"]["rexp"];
				this.settingsButton.Label = basel["lowtabs"]["set"];
			}
			catch (Exception ex)
			{
				global::System.Windows.MessageBox.Show(ex.Message, "MakuTweaker Error", MessageBoxButton.OK, MessageBoxImage.Hand);
				global::System.Windows.Forms.Application.Restart();
				global::System.Windows.Application.Current.Shutdown();
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00007484 File Offset: 0x00005684
		
		private void AnimY(UIElement element, double durationMilliseconds, double from, double to)
		{
			if (element.RenderTransform != null)
			{
				TranslateTransform transform = element.RenderTransform as TranslateTransform;
				if (transform != null)
				{
					double y = transform.Y;
					goto IL_0046;
				}
			}
			if (element.RenderTransform != null)
			{
				MatrixTransform matrixTransform = element.RenderTransform as MatrixTransform;
				if (matrixTransform != null)
				{
					double offsetY = matrixTransform.Matrix.OffsetY;
				}
			}
			IL_0046:
			DoubleAnimation moveDownAnimation = new DoubleAnimation
			{
				From = new double?(from),
				To = new double?(to),
				Duration = TimeSpan.FromMilliseconds(durationMilliseconds),
				EasingFunction = new QuinticEase
				{
					EasingMode = EasingMode.EaseOut
				}
			};
			if (element.RenderTransform == null || !(element.RenderTransform is TranslateTransform))
			{
				element.RenderTransform = new TranslateTransform();
			}
			((TranslateTransform)element.RenderTransform).BeginAnimation(TranslateTransform.YProperty, moveDownAnimation);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00007550 File Offset: 0x00005750
		public void RebootNotify(int mode)
		{
			string message = string.Empty;
			Dictionary<string, Dictionary<string, string>> basel = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "base");
			Icon trayIcon = new Icon(this.GetResourceStream("MakuTweakerNew.MakuT.ico"));
			TaskbarIcon _trayIcon = new TaskbarIcon
			{
				ToolTipText = "MakuTweaker",
				Icon = trayIcon
			};
			if (mode == 1)
			{
				message = basel["def"]["rebnotify"];
			}
			else if (mode == 2)
			{
				message = basel["def"]["rebnotifyexplorer"];
			}
			else if (mode == 3)
			{
				message = basel["def"]["rebnotifysfc"];
			}
			_trayIcon.ShowBalloonTip("MakuTweaker", message, BalloonIcon.Warning);
			Task.Delay(8000).ContinueWith(delegate(Task t)
			{
				Dispatcher dispatcher = _trayIcon.Dispatcher;
				_trayIcon.Dispose();
			});
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00007635 File Offset: 0x00005835
		
		private Stream GetResourceStream(string resourceName)
		{
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
			if (manifestResourceStream == null)
			{
				throw new FileNotFoundException("Ресурс " + resourceName + " не найден.");
			}
			return manifestResourceStream;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000765B File Offset: 0x0000585B
		
		private void settingsButton_Click(object sender, RoutedEventArgs e)
		{
			this.Category.SelectedIndex = -1;
			this.MainFrame.Navigate(typeof(SettingsAbout), null, this._transitionInfo);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00007686 File Offset: 0x00005886
		
		private void MainFrame_Navigated(object sender, NavigationEventArgs e)
		{
			if (this.Category.SelectedIndex == -1)
			{
				this.settingsButton.IsEnabled = false;
				return;
			}
			this.settingsButton.IsEnabled = true;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000076B0 File Offset: 0x000058B0
		public void expk()
		{
			new Process
			{
				StartInfo = new ProcessStartInfo
				{
					FileName = "taskkill",
					Arguments = "/F /IM explorer.exe"
				}
			}.Start();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000076EB File Offset: 0x000058EB
		
		private void ExpRestart_Tick(object sender, EventArgs e)
		{
			Process.Start("explorer.exe");
			this.ExpRestart.Stop();
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00007703 File Offset: 0x00005903
		
		private void rexplorer_Click(object sender, RoutedEventArgs e)
		{
			this.expk();
			this.ExpRestart.Start();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00007718 File Offset: 0x00005918
		
		private async Task CheckForUpd()
		{
			int ThisBuild = int.Parse(new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("MakuTweakerNew.BuildNumber.txt")).ReadToEnd().Trim());
			string url = "https://raw.githubusercontent.com/AdderlyMark/MakuTweaker/refs/heads/main/ver.json";
			using (HttpClient _client = new HttpClient())
			{
				try
				{
					HttpResponseMessage httpResponseMessage = await _client.GetAsync(url);
					httpResponseMessage.EnsureSuccessStatusCode();
					string jsonString = await httpResponseMessage.Content.ReadAsStringAsync();
					try
					{
						Dictionary<string, string> jsonData = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonString);
						if (jsonData.ContainsKey("build") && int.Parse(jsonData["build"]) > ThisBuild)
						{
							Icon trayIcon = new Icon(this.GetResourceStream("MakuTweakerNew.MakuT.ico"));
							TaskbarIcon _trayIcon = new TaskbarIcon
							{
								ToolTipText = "MakuTweaker",
								Icon = trayIcon
							};
							if (Settings.Default.lang == "ru" || Settings.Default.lang == "ua" || Settings.Default.lang == "kz")
							{
								_trayIcon.ShowBalloonTip("MakuTweaker", "Доступно обновление MakuTweaker!\nНажмите на уведомление, чтобы перейти на страницу загрузки.", BalloonIcon.Info);
							}
							else
							{
								_trayIcon.ShowBalloonTip("MakuTweaker", "An update for MakuTweaker is available!\nClick the notification to go to the download page.", BalloonIcon.Info);
							}
							_trayIcon.TrayBalloonTipClicked += delegate(object sender, RoutedEventArgs args)
							{
								Process.Start(new ProcessStartInfo("https://adderly.top/mt")
								{
									UseShellExecute = true
								});
							};
							_trayIcon.Dispose();
						}
					}
					catch (JsonException)
					{
					}
				}
				catch (HttpRequestException)
				{
				}
			}
			HttpClient client = null;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000775C File Offset: 0x0000595C
		private int checkWinVer()
		{
			string keyPath = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion";
			string valueName = "CurrentBuild";
			using (RegistryKey key = Registry.LocalMachine.OpenSubKey(keyPath))
			{
				if (key != null)
				{
					object value = key.GetValue(valueName);
					int build;
					if (value != null && int.TryParse(value.ToString(), out build))
					{
						return build;
					}
				}
			}
			return 19045;
		}

		// Token: 0x0400005A RID: 90
		
		private NavigationTransitionInfo _transitionInfo;

		// Token: 0x0400005B RID: 91
		
		private DispatcherTimer ExpRestart;

		// Token: 0x0400005C RID: 92
		private bool isAnimating;

		// Token: 0x02000020 RID: 32
		public static class Localization
		{
			// Token: 0x060001DB RID: 475 RVA: 0x00013724 File Offset: 0x00011924
			
			public static Dictionary<string, Dictionary<string, string>> LoadLocalization(string language, string category)
			{
				string jsonFile = System.IO.Path.Combine(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "loc"), language + ".json");
				if (!File.Exists(jsonFile))
				{
					Settings.Default.lang = "en";
					throw new FileNotFoundException("Cannot find a " + jsonFile + " localization file.\nPlease reinstall MakuTweaker.\nLanguage has been changed to English.");
				}
				Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, string>>>> localizationData = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, string>>>>>(File.ReadAllText(jsonFile));
				if (localizationData.ContainsKey("categories"))
				{
					Dictionary<string, Dictionary<string, Dictionary<string, string>>> categories = localizationData["categories"];
					if (categories.ContainsKey(category))
					{
						return categories[category];
					}
				}
				Settings.Default.lang = "en";
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(120, 2);
				defaultInterpolatedStringHandler.AppendLiteral("Cannot find a \"");
				defaultInterpolatedStringHandler.AppendFormatted(category);
				defaultInterpolatedStringHandler.AppendLiteral("\" category in the ");
				defaultInterpolatedStringHandler.AppendFormatted(jsonFile);
				defaultInterpolatedStringHandler.AppendLiteral(" localization file.\nPlease reinstall MakuTweaker.\nLanguage has been changed to English.");
				throw new KeyNotFoundException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
	}
}

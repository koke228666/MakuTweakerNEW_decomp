using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;

namespace MakuTweakerNew
{
	// Token: 0x0200000E RID: 14
	public partial class SettingsAbout : Page
	{
		// Token: 0x060000AF RID: 175 RVA: 0x0000A9B8 File Offset: 0x00008BB8
		public SettingsAbout()
		{
			this.InitializeComponent();
			this.credN.Text = "Mark Adderly, Nikitori\nNikitori\nMassgrave";
			this.lang.SelectedIndex = Settings.Default.langSI;
			this.relang();
			if (this.isDevBuild)
			{
				this.build.Visibility = Visibility.Visible;
			}
			else
			{
				this.build.Visibility = Visibility.Collapsed;
			}
			this.isLoaded = true;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000AA3A File Offset: 0x00008C3A
		
		private void Button_Click(object sender, RoutedEventArgs e)
		{
			Process.Start(new ProcessStartInfo("https://adderly.top")
			{
				UseShellExecute = true
			});
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000AA53 File Offset: 0x00008C53
		
		private void Image_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			Process.Start(new ProcessStartInfo("https://boosty.to/adderly")
			{
				UseShellExecute = true
			});
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000AA6C File Offset: 0x00008C6C
		
		private void Image_MouseLeftButtonUp_2(object sender, MouseButtonEventArgs e)
		{
			Process.Start(new ProcessStartInfo("https://t.me/adderly324")
			{
				UseShellExecute = true
			});
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000AA85 File Offset: 0x00008C85
		
		private void Image_MouseLeftButtonUp_3(object sender, MouseButtonEventArgs e)
		{
			Process.Start(new ProcessStartInfo("https://youtube.com/@MakuAdarii")
			{
				UseShellExecute = true
			});
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000AA9E File Offset: 0x00008C9E
		
		private void theme_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000AAA0 File Offset: 0x00008CA0
		
		private void lang_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (this.isLoaded)
			{
				switch (this.lang.SelectedIndex)
				{
				case 0:
					Settings.Default.lang = "en";
					break;
				case 1:
					Settings.Default.lang = "ru";
					break;
				case 2:
					Settings.Default.lang = "ua";
					break;
				case 3:
					Settings.Default.lang = "es";
					break;
				case 4:
					Settings.Default.lang = "pt";
					break;
				case 5:
					Settings.Default.lang = "de";
					break;
				case 6:
					Settings.Default.lang = "kz";
					break;
				case 7:
					Settings.Default.lang = "jp";
					break;
				case 8:
					Settings.Default.lang = "cn";
					break;
				case 9:
					Settings.Default.lang = "hi";
					break;
				}
				Settings.Default.langSI = this.lang.SelectedIndex;
				this.mw.LoadLang(Settings.Default.lang);
				this.relang();
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000ABD8 File Offset: 0x00008DD8
		private void relang()
		{
			Dictionary<string, Dictionary<string, string>> ab = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "ab");
			this.credL.Text = ab["main"]["credL"];
			this.label.Text = ab["main"]["label"];
			this.web.Content = ab["main"]["atop"];
			this.langL.Text = ab["main"]["lang"];
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("MakuTweakerNew.BuildLab.txt"))
			{
				using (StreamReader reader = new StreamReader(stream))
				{
					this.build.Text = (this.isDevBuild ? ("shh... тише будь | build: " + reader.ReadToEnd()) : ("build: " + reader.ReadToEnd()));
				}
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000AD04 File Offset: 0x00008F04
		
		private void Image_MouseLeftButtonUp_1(object sender, MouseButtonEventArgs e)
		{
			this.build.Visibility = Visibility.Visible;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000AD12 File Offset: 0x00008F12
		
		private void Image_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.copyleft.Text = "\ud83d\udd2a\ud83d\udd2a\ud83d\udd2a\ud83d\udd2a\ud83d\udd2a / 2023 - 2025";
		}

		// Token: 0x040000DB RID: 219
		
		private MainWindow mw = (MainWindow)Application.Current.MainWindow;

		// Token: 0x040000DC RID: 220
		private bool isLoaded;

		// Token: 0x040000DD RID: 221
		private bool isDevBuild;
	}
}

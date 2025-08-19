using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using Microsoft.Win32;
using ModernWpf.Controls;

namespace MakuTweakerNew
{
	// Token: 0x0200000B RID: 11
	public partial class Personalization : global::System.Windows.Controls.Page
	{
		// Token: 0x06000087 RID: 135 RVA: 0x0000829C File Offset: 0x0000649C
		public Personalization()
		{
			this.InitializeComponent();
			this.color.SelectedIndex = Settings.Default.p3;
			this.checkReg();
			this.LoadLang();
			if (this.checkWinVer() < 22000)
			{
				this.p1.Visibility = Visibility.Collapsed;
			}
			this.sr2.IsOn = Settings.Default.sr2;
			this.sr3.IsOn = Settings.Default.sr3;
			this.isLoaded = true;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00008338 File Offset: 0x00006538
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

		// Token: 0x06000089 RID: 137 RVA: 0x000083A4 File Offset: 0x000065A4
		
		private void apN_Click(object sender, RoutedEventArgs e)
		{
			Dictionary<string, Dictionary<string, string>> per = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "per");
			Settings.Default.p2 = this.newname.Text;
			string folderName = this.newname.Text;
			string command = "reg add HKCU\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\NamingTemplates /v RenameNameTemplate /t REG_SZ /d \"" + folderName + "\" /f";
			Process.Start("cmd.exe", "/c " + command);
			this.mw.ChSt(per["status"]["apN"]);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00008438 File Offset: 0x00006638
		
		private void stN_Click(object sender, RoutedEventArgs e)
		{
			Dictionary<string, Dictionary<string, string>> per = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "per");
			Settings.Default.p2 = string.Empty;
			this.newname.Text = string.Empty;
			string command = "reg delete HKCU\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\NamingTemplates /v RenameNameTemplate /f";
			Process.Start("cmd.exe", "/c " + command);
			this.mw.ChSt(per["status"]["stN"]);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000084C0 File Offset: 0x000066C0
		
		private void p1_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.p1 = this.p1.IsOn;
				if (this.p1.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\PolicyManager\\current\\device\\Education").SetValue("EnableEduThemes", 1);
				}
				else
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\PolicyManager\\current\\device\\Education").SetValue("EnableEduThemes", 0);
				}
				this.mw.RebootNotify(1);
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00008544 File Offset: 0x00006744
		
		private void apC_Click(object sender, RoutedEventArgs e)
		{
			Dictionary<string, Dictionary<string, string>> per = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "per");
			Settings.Default.p3 = this.color.SelectedIndex;
			string regPath = "Control Panel\\Colors";
			string highlightValue;
			string hotTrackingColorValue;
			switch (this.color.SelectedIndex)
			{
			case 0:
				highlightValue = "51 153 255";
				hotTrackingColorValue = "0 102 204";
				break;
			case 1:
				highlightValue = "0 100 100";
				hotTrackingColorValue = "0 100 100";
				break;
			case 2:
				highlightValue = "180 0 180";
				hotTrackingColorValue = "110 0 110";
				break;
			case 3:
				highlightValue = "0 90 30";
				hotTrackingColorValue = "0 90 30";
				break;
			case 4:
				highlightValue = "100 40 0";
				hotTrackingColorValue = "100 40 0";
				break;
			case 5:
				highlightValue = "135 0 0";
				hotTrackingColorValue = "135 0 0";
				break;
			case 6:
				highlightValue = "15, 0, 120";
				hotTrackingColorValue = "15, 0, 120";
				break;
			case 7:
				highlightValue = "40 40 40";
				hotTrackingColorValue = "40 40 40";
				break;
			default:
				return;
			}
			RegistryKey key = Registry.CurrentUser.OpenSubKey(regPath, true);
			if (key != null)
			{
				key.SetValue("HightLight", highlightValue, RegistryValueKind.String);
				key.SetValue("Hilight", highlightValue, RegistryValueKind.String);
				key.SetValue("HotTrackingColor", hotTrackingColorValue, RegistryValueKind.String);
			}
			this.mw.ChSt(per["status"]["apC"]);
			this.mw.RebootNotify(1);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000086B4 File Offset: 0x000068B4
		
		private void p2_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.p4 = this.p2.IsOn;
				if (this.p2.IsOn)
				{
					Process.Start("cmd.exe", "/c \"reg add \"HKEY_CURRENT_USER\\Control Panel\\Desktop\\WindowMetrics\" /v CaptionHeight /t REG_SZ /d -270 /f\"");
					Process.Start("cmd.exe", "/c \"reg add \"HKEY_CURRENT_USER\\Control Panel\\Desktop\\WindowMetrics\" /v CaptionWidth /t REG_SZ /d -270 /f\"");
				}
				else
				{
					Process.Start("cmd.exe", "/c \"reg add \"HKEY_CURRENT_USER\\Control Panel\\Desktop\\WindowMetrics\" /v CaptionHeight /t REG_SZ /d -330 /f\"");
					Process.Start("cmd.exe", "/c \"reg add \"HKEY_CURRENT_USER\\Control Panel\\Desktop\\WindowMetrics\" /v CaptionWidth /t REG_SZ /d -330 /f\"");
				}
				this.mw.RebootNotify(1);
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000873C File Offset: 0x0000693C
		
		private void p3_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.o6 = this.p3.IsOn;
				if (this.p3.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System").SetValue("DisableAcrylicBackgroundOnLogon", 1);
					return;
				}
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System").SetValue("DisableAcrylicBackgroundOnLogon", 0);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000087B4 File Offset: 0x000069B4
		private void LoadLang()
		{
			string text = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> per = MainWindow.Localization.LoadLocalization(text, "per");
			Dictionary<string, Dictionary<string, string>> basel = MainWindow.Localization.LoadLocalization(text, "base");
			Dictionary<string, Dictionary<string, string>> sr = MainWindow.Localization.LoadLocalization(text, "sr");
			Dictionary<string, Dictionary<string, string>> oth = MainWindow.Localization.LoadLocalization(text, "oth");
			this.label.Text = per["main"]["label"];
			this.l1.Text = per["main"]["p1l"];
			this.newname.Watermark = per["main"]["newname"];
			this.apN.Content = per["main"]["b1"];
			this.apC.Content = per["main"]["b1"];
			this.stN.Content = per["main"]["b2"];
			this.l2.Text = per["main"]["p2l"];
			this.c1.Content = per["main"]["c1"];
			this.c2.Content = per["main"]["c2"];
			this.c3.Content = per["main"]["c3"];
			this.c4.Content = per["main"]["c4"];
			this.c5.Content = per["main"]["c5"];
			this.c6.Content = per["main"]["c6"];
			this.c7.Content = per["main"]["c7"];
			this.c8.Content = per["main"]["c8"];
			this.p1.Header = per["main"]["p3"];
			this.p2.Header = per["main"]["p4"];
			this.p3.Header = per["main"]["p5"];
			this.p4.Header = per["main"]["p7"];
			this.p5.Header = per["main"]["p8"];
			this.p6.Header = oth["main"]["o5"];
			this.sr2.Header = sr["main"]["sr2"];
			this.sr3.Header = sr["main"]["sr3"];
			this.p1.OffContent = basel["def"]["off"];
			this.p2.OffContent = basel["def"]["off"];
			this.p3.OffContent = basel["def"]["off"];
			this.p4.OffContent = basel["def"]["off"];
			this.p5.OffContent = basel["def"]["off"];
			this.sr2.OffContent = basel["def"]["off"];
			this.sr3.OffContent = basel["def"]["off"];
			this.p6.OffContent = basel["def"]["off"];
			this.p1.OnContent = basel["def"]["on"];
			this.p2.OnContent = basel["def"]["on"];
			this.p3.OnContent = basel["def"]["on"];
			this.p4.OnContent = basel["def"]["on"];
			this.p5.OnContent = basel["def"]["on"];
			this.sr2.OnContent = basel["def"]["on"];
			this.sr3.OnContent = basel["def"]["on"];
			this.p6.OnContent = basel["def"]["on"];
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00008CE4 File Offset: 0x00006EE4
		private void checkReg()
		{
			global::System.Windows.Controls.TextBox textBox = this.newname;
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\NamingTemplates");
			string text;
			if (registryKey == null)
			{
				text = null;
			}
			else
			{
				object value = registryKey.GetValue("RenameNameTemplate");
				text = ((value != null) ? value.ToString() : null);
			}
			textBox.Text = text;
			ModernWpf.Controls.ToggleSwitch toggleSwitch = this.p1;
			RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\PolicyManager\\current\\device\\Education");
			bool flag;
			if (registryKey2 == null)
			{
				flag = false;
			}
			else
			{
				object value2 = registryKey2.GetValue("EnableEduThemes");
				flag = ((value2 != null) ? new bool?(value2.Equals(1)) : null).GetValueOrDefault();
			}
			toggleSwitch.IsOn = flag;
			ModernWpf.Controls.ToggleSwitch toggleSwitch2 = this.p2;
			RegistryKey registryKey3 = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop\\WindowMetrics");
			bool flag2;
			if (registryKey3 == null)
			{
				flag2 = false;
			}
			else
			{
				object value3 = registryKey3.GetValue("CaptionHeight");
				flag2 = ((value3 != null) ? new bool?(value3.Equals(-270)) : null).GetValueOrDefault();
			}
			bool flag3;
			if (!flag2)
			{
				RegistryKey registryKey4 = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop\\WindowMetrics");
				if (registryKey4 == null)
				{
					flag3 = false;
				}
				else
				{
					object value4 = registryKey4.GetValue("CaptionWidth");
					flag3 = ((value4 != null) ? new bool?(value4.Equals(-270)) : null).GetValueOrDefault();
				}
			}
			else
			{
				flag3 = true;
			}
			toggleSwitch2.IsOn = flag3;
			ModernWpf.Controls.ToggleSwitch toggleSwitch3 = this.p3;
			RegistryKey registryKey5 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System");
			bool flag4;
			if (registryKey5 == null)
			{
				flag4 = false;
			}
			else
			{
				object value5 = registryKey5.GetValue("DisableAcrylicBackgroundOnLogon");
				flag4 = ((value5 != null) ? new bool?(value5.Equals(1)) : null).GetValueOrDefault();
			}
			toggleSwitch3.IsOn = flag4;
			ModernWpf.Controls.ToggleSwitch toggleSwitch4 = this.p4;
			RegistryKey registryKey6 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize");
			bool flag5;
			if (registryKey6 == null)
			{
				flag5 = false;
			}
			else
			{
				object value6 = registryKey6.GetValue("EnableTransparency");
				flag5 = ((value6 != null) ? new bool?(value6.Equals(0)) : null).GetValueOrDefault();
			}
			toggleSwitch4.IsOn = flag5;
			ModernWpf.Controls.ToggleSwitch toggleSwitch5 = this.p5;
			RegistryKey registryKey7 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize");
			object obj = ((registryKey7 != null) ? registryKey7.GetValue("AppsUseLightTheme") : null);
			bool flag6;
			if (obj is int && (int)obj == 0)
			{
				RegistryKey registryKey8 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize");
				obj = ((registryKey8 != null) ? registryKey8.GetValue("SystemUsesLightTheme") : null);
				if (obj is int)
				{
					int b = (int)obj;
					flag6 = b == 0;
				}
				else
				{
					flag6 = false;
				}
			}
			else
			{
				flag6 = false;
			}
			toggleSwitch5.IsOn = flag6;
			ModernWpf.Controls.ToggleSwitch toggleSwitch6 = this.p6;
			RegistryKey registryKey9 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System");
			bool? flag7;
			if (registryKey9 == null)
			{
				flag7 = null;
			}
			else
			{
				object value7 = registryKey9.GetValue("verbosestatus");
				flag7 = ((value7 != null) ? new bool?(value7.Equals(1)) : null);
			}
			bool? flag8 = flag7;
			toggleSwitch6.IsOn = flag8.GetValueOrDefault();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00008F98 File Offset: 0x00007198
		
		private void p4_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				if (this.p4.IsOn)
				{
					Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("EnableTransparency", 0);
					return;
				}
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("EnableTransparency", 1);
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00008FFC File Offset: 0x000071FC
		
		private void p5_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				if (this.p5.IsOn)
				{
					Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("AppsUseLightTheme", 0);
					Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("SystemUsesLightTheme", 0);
				}
				else
				{
					Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("AppsUseLightTheme", 1);
					Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize").SetValue("SystemUsesLightTheme", 1);
				}
				this.mw.RebootNotify(2);
				global::System.Windows.Forms.Application.Restart();
				global::System.Windows.Application.Current.Shutdown();
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000090BC File Offset: 0x000072BC
		
		private void p6_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				if (this.p6.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("verbosestatus", 1);
					return;
				}
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("verbosestatus", 0);
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00009120 File Offset: 0x00007320
		
		private void sr2_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.sr2 = this.sr2.IsOn;
				if (this.sr2.IsOn)
				{
					Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" custom:16000067 true\"");
					return;
				}
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" custom:16000067 false\"");
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00009178 File Offset: 0x00007378
		
		private void sr3_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.sr3 = this.sr3.IsOn;
				if (this.sr3.IsOn)
				{
					Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" custom:16000069 true\"");
					return;
				}
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" custom:16000069 false\"");
			}
		}

		// Token: 0x04000096 RID: 150
		private bool isLoaded;

		// Token: 0x04000097 RID: 151
		
		private MainWindow mw = (MainWindow)global::System.Windows.Application.Current.MainWindow;
	}
}

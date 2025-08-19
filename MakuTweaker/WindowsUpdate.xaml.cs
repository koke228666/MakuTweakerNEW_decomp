using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using Microsoft.Win32;
using ModernWpf.Controls;

namespace MakuTweakerNew
{
	// Token: 0x02000013 RID: 19
	public partial class WindowsUpdate : global::System.Windows.Controls.Page
	{
		// Token: 0x06000107 RID: 263 RVA: 0x0001006C File Offset: 0x0000E26C
		public WindowsUpdate()
		{
			this.InitializeComponent();
			this.checkReg();
			if (Settings.Default.wu4 == 2312)
			{
				int num = this.checkWinVer();
				if (num <= 18363)
				{
					if (num <= 14393)
					{
						if (num != 10240)
						{
							if (num == 14393)
							{
								Settings.Default.wu4 = 1;
							}
						}
						else
						{
							Settings.Default.wu4 = 0;
						}
					}
					else if (num != 17763)
					{
						if (num == 18363)
						{
							Settings.Default.wu4 = 3;
						}
					}
					else
					{
						Settings.Default.wu4 = 2;
					}
				}
				else if (num <= 22000)
				{
					switch (num)
					{
					case 19042:
						Settings.Default.wu4 = 4;
						break;
					case 19043:
						break;
					case 19044:
						Settings.Default.wu4 = 5;
						break;
					case 19045:
						Settings.Default.wu4 = 6;
						break;
					default:
						if (num == 22000)
						{
							Settings.Default.wu4 = 5;
						}
						break;
					}
				}
				else if (num != 22621)
				{
					if (num == 26100)
					{
						Settings.Default.wu4 = 7;
					}
				}
				else
				{
					Settings.Default.wu4 = 6;
				}
			}
			this.pause.IsEnabled = !Settings.Default.b9;
			this.wu4.SelectedIndex = Settings.Default.wu4;
			this.wu6.IsOn = Settings.Default.wu6;
			this.LoadLang("ilovemakutweaker");
			this.wupd.IsEnabled = !Settings.Default.b7;
			this.isLoaded = true;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00010228 File Offset: 0x0000E428
		
		private void ToggleSwitch_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.wu1 = this.wu1.IsOn;
				if (this.wu1.IsOn)
				{
					try
					{
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU").SetValue("NoAutoUpdate", 1);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("DoNotConnectToWindowsUpdateInternetLocations", 1);
						return;
					}
					catch
					{
						return;
					}
				}
				try
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU").SetValue("NoAutoUpdate", 0);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("DoNotConnectToWindowsUpdateInternetLocations", 0);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00010308 File Offset: 0x0000E508
		
		private void ToggleSwitch_Toggled_1(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.wu2 = this.wu2.IsOn;
				if (this.wu2.IsOn)
				{
					try
					{
						Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\HideDesktopIcons\\NewStartPanel").SetValue("{20D04FE0-3AEA-1069-A2D8-08002B30309D}", 0);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("ExcludeWUDriversInQualityUpdate", 1);
						return;
					}
					catch
					{
						return;
					}
				}
				try
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("ExcludeWUDriversInQualityUpdate", 0);
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000103C8 File Offset: 0x0000E5C8
		
		private void ToggleSwitch_Toggled_2(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.wu3 = this.wu3.IsOn;
				if (this.wu3.IsOn)
				{
					try
					{
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\clipchamp.clipchamp_yxz26nhyzhsrt");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.549981C3F5F10_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.bingnews_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.bingweather_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.ECApp_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.gethelp_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.getstarted_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.MicrosoftEdgeDevToolsClient_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.microsoftsolitairecollection_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.microsoftstickynotes_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.people_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.powerautomatedesktop_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.todos_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.Windows.NarratorQuickStart_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.Windows.PeopleExperienceHost_cw5n1h2txyewy");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.Windows.SecureAssessmentBrowser_cw5n1h2txyewy");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowscamera_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowscommunicationsapps_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowsfeedbackhub_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowsmaps_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowssoundrecorder_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.yourphone_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoftcorporationii.quickassist_8wekyb3d8bbwe");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoftwindows.client.webexperience_cw5n1h2txyewy");
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\DeliveryOptimization").SetValue("DODownloadMode", 0);
						return;
					}
					catch
					{
						return;
					}
				}
				try
				{
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\clipchamp.clipchamp_yxz26nhyzhsrt", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.549981C3F5F10_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.bingnews_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.bingweather_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.ECApp_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.gethelp_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.getstarted_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.MicrosoftEdgeDevToolsClient_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.microsoftsolitairecollection_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.microsoftstickynotes_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.people_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.powerautomatedesktop_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.todos_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.Windows.NarratorQuickStart_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.Windows.PeopleExperienceHost_cw5n1h2txyewy", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.Windows.SecureAssessmentBrowser_cw5n1h2txyewy", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowscamera_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowscommunicationsapps_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowsfeedbackhub_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowsmaps_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowssoundrecorder_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.yourphone_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoftcorporationii.quickassist_8wekyb3d8bbwe", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoftwindows.client.webexperience_cw5n1h2txyewy", false);
					Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Windows.CBSPreview_cw5n1h2txyewy", false);
					Registry.LocalMachine.DeleteSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned", false);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\DeliveryOptimization").SetValue("DODownloadMode", 1);
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000107BC File Offset: 0x0000E9BC
		
		private void wu4_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000107C0 File Offset: 0x0000E9C0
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

		// Token: 0x0600010D RID: 269 RVA: 0x0001082C File Offset: 0x0000EA2C
		
		private void Button_Click(object sender, RoutedEventArgs e)
		{
			Settings.Default.wu4 = this.wu4.SelectedIndex;
			switch (this.wu4.SelectedIndex)
			{
			case 0:
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "1607");
				break;
			case 1:
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "1809");
				break;
			case 2:
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "1909");
				break;
			case 3:
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "20H2");
				break;
			case 4:
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "21H2");
				break;
			case 5:
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "22H2");
				break;
			case 6:
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate").SetValue("TargetReleaseVersionInfo", "24H2");
				break;
			}
			Dictionary<string, Dictionary<string, string>> wul = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "wu");
			this.mw.ChSt(wul["status"]["wu4"]);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000109A4 File Offset: 0x0000EBA4
		
		private void pause_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				Process.Start("cmd.exe", "/c \"reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v ActiveHoursStart /t REG_DWORD /d 9 /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v ActiveHoursEnd /t REG_DWORD /d 2 /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseFeatureUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseQualityUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseUpdatesExpiryTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseFeatureUpdatesEndTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseQualityUpdatesEndTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f\"");
				Dictionary<string, Dictionary<string, string>> wul = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "wu");
				this.pause.IsEnabled = false;
				Settings.Default.b9 = !this.pause.IsEnabled;
				this.mw.ChSt(wul["status"]["wu5"]);
			}
			catch
			{
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00010A38 File Offset: 0x0000EC38
		
		private void wu6_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.wu6 = this.wu6.IsOn;
				if (this.wu6.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\ReserveManager").SetValue("ShippedWithReserves", 0);
					return;
				}
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\ReserveManager").SetValue("ShippedWithReserves", 1);
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00010AB0 File Offset: 0x0000ECB0
		
		private void LoadLang(string lang)
		{
			string text = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> basel = MainWindow.Localization.LoadLocalization(text, "base");
			Dictionary<string, Dictionary<string, string>> wu = MainWindow.Localization.LoadLocalization(text, "wu");
			Dictionary<string, Dictionary<string, string>> sr = MainWindow.Localization.LoadLocalization(text, "sr");
			this.wu1.Header = wu["main"]["wu1"];
			this.wu2.Header = wu["main"]["wu3"];
			this.wu3.Header = wu["main"]["wu4"];
			this.wu6.Header = wu["main"]["wu6"];
			this.pausel.Text = wu["main"]["wu5"];
			this.blockL.Text = wu["main"]["wu2"];
			this.l7.Text = sr["main"]["sr7l"];
			this.pause.Content = wu["main"]["wu5b"];
			this.block.Content = wu["main"]["wu6b"];
			this.wupd.Content = sr["main"]["b4"];
			this.wu1.OffContent = basel["def"]["off"];
			this.wu2.OffContent = basel["def"]["off"];
			this.wu3.OffContent = basel["def"]["off"];
			this.wu6.OffContent = basel["def"]["off"];
			this.wu1.OnContent = basel["def"]["on"];
			this.wu2.OnContent = basel["def"]["on"];
			this.wu3.OnContent = basel["def"]["on"];
			this.wu6.OnContent = basel["def"]["on"];
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00010D34 File Offset: 0x0000EF34
		private void checkReg()
		{
			bool? flag2;
			if (Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\clipchamp.clipchamp_yxz26nhyzhsrt") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.549981C3F5F10_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.bingnews_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.bingweather_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.ECApp_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.gethelp_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.getstarted_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.MicrosoftEdgeDevToolsClient_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.microsoftsolitairecollection_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.microsoftstickynotes_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.people_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.powerautomatedesktop_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.todos_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.Windows.NarratorQuickStart_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.Windows.PeopleExperienceHost_cw5n1h2txyewy") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\Microsoft.Windows.SecureAssessmentBrowser_cw5n1h2txyewy") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowscamera_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowscommunicationsapps_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowsfeedbackhub_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowsmaps_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.windowssoundrecorder_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoft.yourphone_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoftcorporationii.quickassist_8wekyb3d8bbwe") == null && Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Appx\\AppxAllUserStore\\Deprovisioned\\microsoftwindows.client.webexperience_cw5n1h2txyewy") == null)
			{
				ModernWpf.Controls.ToggleSwitch toggleSwitch = this.wu3;
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\DeliveryOptimization", true);
				bool? flag;
				if (registryKey == null)
				{
					flag = null;
				}
				else
				{
					object value = registryKey.GetValue("DODownloadMode");
					flag = ((value != null) ? new bool?(!value.Equals(0)) : null);
				}
				flag2 = flag;
				toggleSwitch.IsOn = flag2.GetValueOrDefault();
			}
			ModernWpf.Controls.ToggleSwitch toggleSwitch2 = this.wu1;
			RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate\\AU", true);
			bool? flag3;
			if (registryKey2 == null)
			{
				flag3 = null;
			}
			else
			{
				object value2 = registryKey2.GetValue("NoAutoUpdate");
				flag3 = ((value2 != null) ? new bool?(value2.Equals(1)) : null);
			}
			flag2 = flag3;
			toggleSwitch2.IsOn = flag2.GetValueOrDefault();
			ModernWpf.Controls.ToggleSwitch toggleSwitch3 = this.wu2;
			RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate", true);
			bool? flag4;
			if (registryKey3 == null)
			{
				flag4 = null;
			}
			else
			{
				object value3 = registryKey3.GetValue("ExcludeWUDriversInQualityUpdate");
				flag4 = ((value3 != null) ? new bool?(value3.Equals(1)) : null);
			}
			flag2 = flag4;
			toggleSwitch3.IsOn = flag2.GetValueOrDefault();
			ModernWpf.Controls.ToggleSwitch toggleSwitch4 = this.wu6;
			RegistryKey registryKey4 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\ReserveManage", true);
			bool? flag5;
			if (registryKey4 == null)
			{
				flag5 = null;
			}
			else
			{
				object value4 = registryKey4.GetValue("ShippedWithReserves");
				flag5 = ((value4 != null) ? new bool?(value4.Equals(0)) : null);
			}
			flag2 = flag5;
			toggleSwitch4.IsOn = flag2.GetValueOrDefault();
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0001108A File Offset: 0x0000F28A
		
		private void wupd_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("cmd.exe", "/k del /f /s /q %windir%\\SoftwareDistribution\\Download\\*");
			this.wupd.IsEnabled = false;
			Settings.Default.b7 = !this.wupd.IsEnabled;
		}

		// Token: 0x0400014C RID: 332
		private bool isLoaded;

		// Token: 0x0400014D RID: 333
		
		private MainWindow mw = (MainWindow)Application.Current.MainWindow;
	}
}

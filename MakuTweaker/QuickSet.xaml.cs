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
	// Token: 0x0200000C RID: 12
	public partial class QuickSet : global::System.Windows.Controls.Page
	{
		// Token: 0x06000098 RID: 152 RVA: 0x000094B6 File Offset: 0x000076B6
		public QuickSet()
		{
			this.InitializeComponent();
			this.LoadLang();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000094E0 File Offset: 0x000076E0
		
		private void start_Click(object sender, RoutedEventArgs e)
		{
			if (this.t1.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("Hidden", 1);
			}
			if (this.t2.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("HideFileExt", 0);
			}
			if (this.t3.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("LaunchTo", 1);
			}
			if (this.t4.IsOn)
			{
				try
				{
					Registry.LocalMachine.DeleteSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Desktop\\NameSpace\\DelegateFolders\\{F5FB2C77-0E2F-4A16-A381-3E560C68BC83}");
					Registry.LocalMachine.DeleteSubKey("SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Desktop\\NameSpace\\DelegateFolders\\{F5FB2C77-0E2F-4A16-A381-3E560C68BC83}");
				}
				catch
				{
				}
			}
			if (this.t5.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\HideDesktopIcons\\NewStartPanel").SetValue("{20D04FE0-3AEA-1069-A2D8-08002B30309D}", 0);
			}
			if (this.t6.IsOn)
			{
				try
				{
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\HideDesktopIcons\\NewStartPanel").SetValue("{20D04FE0-3AEA-1069-A2D8-08002B30309D}", 0);
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\NamingTemplates").SetValue("ShortcutNameTemplate", "%s.lnk");
				}
				catch
				{
				}
			}
			if (this.t7.IsOn)
			{
				try
				{
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("ShowTaskViewButton", 0);
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("TaskbarDa", 0);
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("TaskbarMn", 0);
				}
				catch
				{
				}
			}
			if (this.t8.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\SearchSettings").SetValue("IsDynamicSearchBoxEnabled", 0);
			}
			if (this.t9.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("Software\\Policies\\Microsoft\\Windows\\Explorer").SetValue("DisableSearchBoxSuggestions", 1);
			}
			if (this.t10.IsOn)
			{
				Process.Start("cmd.exe", "/c \"reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v ActiveHoursStart /t REG_DWORD /d 9 /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v ActiveHoursEnd /t REG_DWORD /d 2 /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseFeatureUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseQualityUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseUpdatesExpiryTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseFeatureUpdatesEndTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseQualityUpdatesEndTime /t REG_SZ /d \"2077-01-01T00:00:00Z\" /f && reg add HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\WindowsUpdate\\UX\\Settings /v PauseUpdatesStartTime /t REG_SZ /d \"2015-01-01T00:00:00Z\" /f\"");
			}
			if (this.t11.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("EnableSmartScreen", 0);
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer").SetValue("SmartScreenEnabled", "Off", RegistryValueKind.String);
			}
			if (this.t12.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\StickyKeys").SetValue("Flags", "506");
				Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\Keyboard Response").SetValue("Flags", "122");
				Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\ToggleKeys").SetValue("Flags", "58");
			}
			if (this.t13.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Clipboard").SetValue("EnableClipboardHistory", 1);
			}
			if (this.t14.IsOn)
			{
				Registry.CurrentUser.CreateSubKey("Control Panel\\Desktop").SetValue("MenuShowDelay", "50");
			}
			if (this.t15.IsOn)
			{
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager").SetValue("AutoChkTimeout", 60);
			}
			if (this.t16.IsOn)
			{
				Process.Start("powershell.exe", "-Command \"& dism /online /Enable-Feature /FeatureName:DirectPlay /All\"");
			}
			if (this.t17.IsOn)
			{
				Process.Start("powershell.exe", "-Command \"& Add-WindowsCapability -Online -Name NetFx3~~~~\"");
			}
			if (this.t18.IsOn)
			{
				Process.Start("cmd.exe", "/c /k del /f /s /q %windir%\\SoftwareDistribution\\Download\\*");
			}
			if (this.t19.IsOn)
			{
				Process.Start("cmd.exe", "/c REG ADD HKLM\\SYSTEM\\CurrentControlSet\\Control\\BitLocker /v PreventDeviceEncryption /t REG_DWORD /d 1 /f");
			}
			this.mw.RebootNotify(3);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000098E0 File Offset: 0x00007AE0
		private void LoadLang()
		{
			string text = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> basel = MainWindow.Localization.LoadLocalization(text, "base");
			Dictionary<string, Dictionary<string, string>> quick = MainWindow.Localization.LoadLocalization(text, "quick");
			this.label.Text = quick["main"]["label"];
			this.info.Text = quick["main"]["info"];
			this.start.Content = quick["main"]["b"];
			this.t1.Header = quick["main"]["t1"];
			this.t2.Header = quick["main"]["t2"];
			this.t3.Header = quick["main"]["t3"];
			this.t4.Header = quick["main"]["t4"];
			this.t5.Header = quick["main"]["t5"];
			this.t6.Header = quick["main"]["t6"];
			this.t7.Header = quick["main"]["t8"];
			this.t8.Header = quick["main"]["t9"];
			this.t9.Header = quick["main"]["t10"];
			this.t10.Header = quick["main"]["t11"];
			this.t11.Header = quick["main"]["t12"];
			this.t12.Header = quick["main"]["t13"];
			this.t13.Header = quick["main"]["t14"];
			this.t14.Header = quick["main"]["t15"];
			this.t15.Header = quick["main"]["t16"];
			this.t16.Header = quick["main"]["t17"];
			this.t17.Header = quick["main"]["t18"];
			this.t18.Header = quick["main"]["t19"];
			this.t19.Header = quick["main"]["t20"];
			this.t1.OnContent = basel["def"]["on"];
			this.t2.OnContent = basel["def"]["on"];
			this.t3.OnContent = basel["def"]["on"];
			this.t4.OnContent = basel["def"]["on"];
			this.t5.OnContent = basel["def"]["on"];
			this.t6.OnContent = basel["def"]["on"];
			this.t7.OnContent = basel["def"]["on"];
			this.t8.OnContent = basel["def"]["on"];
			this.t9.OnContent = basel["def"]["on"];
			this.t10.OnContent = basel["def"]["on"];
			this.t11.OnContent = basel["def"]["on"];
			this.t12.OnContent = basel["def"]["on"];
			this.t13.OnContent = basel["def"]["on"];
			this.t14.OnContent = basel["def"]["on"];
			this.t15.OnContent = basel["def"]["on"];
			this.t16.OnContent = basel["def"]["on"];
			this.t17.OnContent = basel["def"]["on"];
			this.t18.OnContent = basel["def"]["on"];
			this.t19.OnContent = basel["def"]["on"];
			this.t1.OffContent = basel["def"]["off"];
			this.t2.OffContent = basel["def"]["off"];
			this.t3.OffContent = basel["def"]["off"];
			this.t4.OffContent = basel["def"]["off"];
			this.t5.OffContent = basel["def"]["off"];
			this.t6.OffContent = basel["def"]["off"];
			this.t7.OffContent = basel["def"]["off"];
			this.t8.OffContent = basel["def"]["off"];
			this.t9.OffContent = basel["def"]["off"];
			this.t10.OffContent = basel["def"]["off"];
			this.t11.OffContent = basel["def"]["off"];
			this.t12.OffContent = basel["def"]["off"];
			this.t13.OffContent = basel["def"]["off"];
			this.t14.OffContent = basel["def"]["off"];
			this.t15.OffContent = basel["def"]["off"];
			this.t16.OffContent = basel["def"]["off"];
			this.t17.OffContent = basel["def"]["off"];
			this.t18.OffContent = basel["def"]["off"];
			this.t19.OffContent = basel["def"]["off"];
		}

		// Token: 0x040000B1 RID: 177
		
		private MainWindow mw = (MainWindow)Application.Current.MainWindow;
	}
}

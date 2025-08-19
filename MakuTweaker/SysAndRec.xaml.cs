using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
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
	// Token: 0x02000010 RID: 16
	public partial class SysAndRec : global::System.Windows.Controls.Page
	{
		// Token: 0x060000C5 RID: 197 RVA: 0x0000B7D0 File Offset: 0x000099D0
		public SysAndRec()
		{
			this.InitializeComponent();
			this.sr1.IsOn = Settings.Default.sr1;
			this.sr4.IsOn = Settings.Default.sr4;
			this.sr5.IsOn = Settings.Default.sr5;
			this.t13.IsOn = Settings.Default.powercfgsl;
			this.pv.IsEnabled = !Settings.Default.b10;
			this.dp.IsEnabled = !Settings.Default.b1;
			this.dnet.IsEnabled = !Settings.Default.b2;
			this.sfc.IsEnabled = !Settings.Default.b3;
			this.dism.IsEnabled = !Settings.Default.b4;
			this.sxs.IsEnabled = !Settings.Default.b5;
			this.temp.IsEnabled = !Settings.Default.b6;
			this.lgp.IsEnabled = !Settings.Default.b8;
			this.pwsh.IsEnabled = !Settings.Default.pwsh;
			this.checkReg();
			if (this.checkWinEd() == "Core" || this.checkWinEd() == "CoreSingleLanguage" || this.checkWinEd() == "CoreCountrySpecific" || this.checkWinEd() == "CoreN")
			{
				this.sr8L.Visibility = Visibility.Visible;
				this.lgp.Visibility = Visibility.Visible;
			}
			this.LoadLang();
			this.isLoaded = true;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		
		private string checkWinEd()
		{
			string keyPath = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion";
			string valueName = "EditionID";
			string text;
			using (RegistryKey key = Registry.LocalMachine.OpenSubKey(keyPath))
			{
				text = key.GetValue(valueName).ToString();
			}
			return text;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000B9F0 File Offset: 0x00009BF0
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

		// Token: 0x060000C8 RID: 200 RVA: 0x0000BA5C File Offset: 0x00009C5C
		
		private void sr1_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.sr1 = this.sr1.IsOn;
				if (this.sr1.IsOn)
				{
					Process.Start("cmd.exe", "/c \"bcdedit /set \"{current}\" bootmenupolicy legacy\"");
					return;
				}
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{current}\" bootmenupolicy standard\"");
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000BAB4 File Offset: 0x00009CB4
		
		private void sr4_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.sr4 = this.sr4.IsOn;
				if (this.sr4.IsOn)
				{
					Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" advancedoptions true\"");
					return;
				}
				Process.Start("cmd.exe", "/c \"bcdedit /set \"{globalsettings}\" advancedoptions false\"");
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000BB0C File Offset: 0x00009D0C
		
		private void sr5_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.sr5 = this.sr5.IsOn;
				if (this.sr5.IsOn)
				{
					Process.Start("cmd.exe", "/k compact /compactos:always");
				}
				else
				{
					Process.Start("cmd.exe", "/k compact /compactos:never");
				}
				this.sr5.IsEnabled = false;
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000BB74 File Offset: 0x00009D74
		
		private void sr6_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.sr6 = this.sr6.IsOn;
				if (this.sr6.IsOn)
				{
					Process.Start("cmd.exe", "/c REG ADD HKLM\\SYSTEM\\CurrentControlSet\\Control\\BitLocker /v PreventDeviceEncryption /t REG_DWORD /d 1 /f");
					return;
				}
				Process.Start("cmd.exe", "/c REG ADD HKLM\\SYSTEM\\CurrentControlSet\\Control\\BitLocker /v PreventDeviceEncryption /t REG_DWORD /d 0 /f");
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000BBCC File Offset: 0x00009DCC
		
		private void dp_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("cmd.exe", "/C dism /online /Enable-Feature /FeatureName:DirectPlay /All");
			this.dp.IsEnabled = false;
			Settings.Default.b1 = !this.dp.IsEnabled;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000BC02 File Offset: 0x00009E02
		
		private void dnet_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("powershell.exe", "/C Add-WindowsCapability -Online -Name NetFx3~~~~\"");
			this.dnet.IsEnabled = false;
			Settings.Default.b2 = !this.dnet.IsEnabled;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000BC38 File Offset: 0x00009E38
		
		private void sfc_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("cmd.exe", "/k sfc /scannow");
			this.mw.RebootNotify(3);
			this.sfc.IsEnabled = false;
			Settings.Default.b3 = !this.sfc.IsEnabled;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000BC88 File Offset: 0x00009E88
		
		private void dism_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("cmd.exe", "/C DISM /Online /Cleanup-Image /RestoreHealth");
			this.mw.RebootNotify(3);
			this.dism.IsEnabled = false;
			Settings.Default.b4 = !this.dism.IsEnabled;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000BCD8 File Offset: 0x00009ED8
		
		private void sxs_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("cmd.exe", "/C dism /Online /Cleanup-Image /StartComponentCleanup /ResetBase");
			this.mw.RebootNotify(3);
			this.sxs.IsEnabled = false;
			Settings.Default.b5 = !this.sxs.IsEnabled;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000BD25 File Offset: 0x00009F25
		
		private void temp_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("cmd.exe", "/k del /q /f %temp%");
			this.temp.IsEnabled = false;
			Settings.Default.b6 = !this.temp.IsEnabled;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000BD5C File Offset: 0x00009F5C
		
		private void lgp_Click(object sender, RoutedEventArgs e)
		{
			Dictionary<string, Dictionary<string, string>> sr = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "sr");
			string batContent = "\r\n            pushd \"%~dp0\"\r\n\r\n            dir /b %SystemRoot%\\servicing\\Packages\\Microsoft-Windows-GroupPolicy-ClientExtensions-Package~3*.mum >List.txt \r\n            dir /b %SystemRoot%\\servicing\\Packages\\Microsoft-Windows-GroupPolicy-ClientTools-Package~3*.mum >>List.txt \r\n\r\n            for /f %%i in ('findstr /i . List.txt 2^>nul') do dism /online /norestart /add-package:\"%SystemRoot%\\servicing\\Packages\\%%i\"";
			string tempBatFilePath = Path.Combine(Path.GetTempPath(), "script.bat");
			File.WriteAllText(tempBatFilePath, batContent);
			Process process = new Process();
			process.StartInfo.FileName = "cmd.exe";
			process.StartInfo.Arguments = "/c \"" + tempBatFilePath + "\"";
			process.StartInfo.UseShellExecute = true;
			process.StartInfo.CreateNoWindow = false;
			this.mw.ChSt(sr["status"]["sr8"]);
			try
			{
				process.Start();
			}
			catch
			{
			}
			this.lgp.IsEnabled = false;
			Settings.Default.b8 = !this.lgp.IsEnabled;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000BE50 File Offset: 0x0000A050
		
		private void t9_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.o9 = this.t9.IsOn;
				if (this.t9.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager").SetValue("AutoChkTimeout", 60);
					return;
				}
				Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager").SetValue("AutoChkTimeout", 8);
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000BEC8 File Offset: 0x0000A0C8
		private void LoadLang()
		{
			string text = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> sr = MainWindow.Localization.LoadLocalization(text, "sr");
			Dictionary<string, Dictionary<string, string>> basel = MainWindow.Localization.LoadLocalization(text, "base");
			Dictionary<string, Dictionary<string, string>> oth = MainWindow.Localization.LoadLocalization(text, "oth");
			this.label.Text = sr["main"]["label"];
			this.l1.Text = sr["main"]["sr1l"];
			this.l2.Text = sr["main"]["sr2l"];
			this.l3.Text = sr["main"]["sr3l"];
			this.l4.Text = sr["main"]["sr4l"];
			this.l5.Text = sr["main"]["sr5l"];
			this.l6.Text = sr["main"]["sr6l"];
			this.l8.Text = oth["main"]["o11"];
			this.l9.Text = oth["main"]["o10"];
			this.sr8L.Text = sr["main"]["sr8l"];
			this.l10.Text = sr["main"]["pwsh"];
			this.dp.Content = sr["main"]["b1"];
			this.dnet.Content = sr["main"]["b1"];
			this.sfc.Content = sr["main"]["b2"];
			this.dism.Content = sr["main"]["b2"];
			this.sxs.Content = sr["main"]["b3"];
			this.temp.Content = sr["main"]["b4"];
			this.lgp.Content = sr["main"]["b5"];
			this.pv.Content = oth["main"]["o11b"];
			this.pwsh.Content = oth["main"]["o11b"];
			this.report.Content = oth["main"]["o10b"];
			this.sr1.Header = sr["main"]["sr1"];
			this.sr4.Header = sr["main"]["sr4"];
			this.sr5.Header = sr["main"]["sr5"];
			this.sr6.Header = sr["main"]["sr6"];
			this.t9.Header = oth["main"]["o9"];
			this.t10.Header = sr["main"]["sr7"];
			this.t11.Header = sr["main"]["sr8"];
			this.t12.Header = sr["main"]["sr11"];
			this.t13.Header = sr["main"]["sr10"];
			this.t14.Header = oth["main"]["o1"];
			this.t15.Header = oth["main"]["o2"];
			this.t16.Header = oth["main"]["o3"];
			this.t18.Header = sr["main"]["sr9"];
			this.sr1.OffContent = basel["def"]["off"];
			this.sr4.OffContent = basel["def"]["off"];
			this.sr5.OffContent = basel["def"]["off"];
			this.sr6.OffContent = basel["def"]["off"];
			this.t9.OffContent = basel["def"]["off"];
			this.t10.OffContent = basel["def"]["off"];
			this.t11.OffContent = basel["def"]["off"];
			this.t12.OffContent = basel["def"]["off"];
			this.t13.OffContent = basel["def"]["off"];
			this.t14.OffContent = basel["def"]["off"];
			this.t15.OffContent = basel["def"]["off"];
			this.t16.OffContent = basel["def"]["off"];
			this.t18.OffContent = basel["def"]["off"];
			this.sr1.OnContent = basel["def"]["on"];
			this.sr4.OnContent = basel["def"]["on"];
			this.sr5.OnContent = basel["def"]["on"];
			this.sr6.OnContent = basel["def"]["on"];
			this.t9.OnContent = basel["def"]["on"];
			this.t10.OnContent = basel["def"]["on"];
			this.t11.OnContent = basel["def"]["on"];
			this.t12.OnContent = basel["def"]["on"];
			this.t13.OnContent = basel["def"]["on"];
			this.t14.OnContent = basel["def"]["on"];
			this.t15.OnContent = basel["def"]["on"];
			this.t16.OnContent = basel["def"]["on"];
			this.t18.OnContent = basel["def"]["on"];
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000C68C File Offset: 0x0000A88C
		private void checkReg()
		{
			ModernWpf.Controls.ToggleSwitch toggleSwitch = this.sr6;
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\BitLocker");
			bool? flag;
			if (registryKey == null)
			{
				flag = null;
			}
			else
			{
				object value = registryKey.GetValue("PreventDeviceEncryption");
				flag = ((value != null) ? new bool?(value.Equals(1)) : null);
			}
			bool? flag2 = flag;
			toggleSwitch.IsOn = flag2.GetValueOrDefault();
			ModernWpf.Controls.ToggleSwitch toggleSwitch2 = this.t9;
			RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager");
			bool? flag3;
			if (registryKey2 == null)
			{
				flag3 = null;
			}
			else
			{
				object value2 = registryKey2.GetValue("AutoChkTimeout");
				flag3 = ((value2 != null) ? new bool?(value2.Equals(60)) : null);
			}
			flag2 = flag3;
			toggleSwitch2.IsOn = flag2.GetValueOrDefault();
			ModernWpf.Controls.ToggleSwitch toggleSwitch3 = this.t10;
			RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios");
			bool? flag4;
			if (registryKey3 == null)
			{
				flag4 = null;
			}
			else
			{
				object value3 = registryKey3.GetValue("HypervisorEnforcedCodeIntegrity");
				flag4 = ((value3 != null) ? new bool?(value3.Equals(0)) : null);
			}
			flag2 = flag4;
			toggleSwitch3.IsOn = flag2.GetValueOrDefault();
			ModernWpf.Controls.ToggleSwitch toggleSwitch4 = this.t11;
			RegistryKey registryKey4 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Power");
			bool? flag5;
			if (registryKey4 == null)
			{
				flag5 = null;
			}
			else
			{
				object value4 = registryKey4.GetValue("HibernateEnabled");
				flag5 = ((value4 != null) ? new bool?(value4.Equals(0)) : null);
			}
			flag2 = flag5;
			toggleSwitch4.IsOn = flag2.GetValueOrDefault();
			ModernWpf.Controls.ToggleSwitch toggleSwitch5 = this.t12;
			RegistryKey registryKey5 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management");
			string[] arr = ((registryKey5 != null) ? registryKey5.GetValue("PagingFiles") : null) as string[];
			bool flag6;
			if (arr == null)
			{
				flag6 = true;
			}
			else
			{
				flag6 = arr.All((string s) => string.IsNullOrWhiteSpace(s));
			}
			toggleSwitch5.IsOn = flag6;
			ModernWpf.Controls.ToggleSwitch toggleSwitch6 = this.t14;
			RegistryKey registryKey6 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", true);
			bool? flag7;
			if (registryKey6 == null)
			{
				flag7 = null;
			}
			else
			{
				object value5 = registryKey6.GetValue("EnableSmartScreen");
				flag7 = ((value5 != null) ? new bool?(value5.Equals(0)) : null);
			}
			flag2 = flag7;
			bool flag9;
			if (!flag2.GetValueOrDefault())
			{
				RegistryKey registryKey7 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer", true);
				bool? flag8;
				if (registryKey7 == null)
				{
					flag8 = null;
				}
				else
				{
					object value6 = registryKey7.GetValue("SmartScreenEnabled");
					flag8 = ((value6 != null) ? new bool?(value6.Equals("Off")) : null);
				}
				flag2 = flag8;
				flag9 = flag2.GetValueOrDefault();
			}
			else
			{
				flag9 = true;
			}
			toggleSwitch6.IsOn = flag9;
			ModernWpf.Controls.ToggleSwitch toggleSwitch7 = this.t15;
			RegistryKey registryKey8 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", true);
			bool? flag10;
			if (registryKey8 == null)
			{
				flag10 = null;
			}
			else
			{
				object value7 = registryKey8.GetValue("EnableLUA");
				flag10 = ((value7 != null) ? new bool?(value7.Equals(0)) : null);
			}
			flag2 = flag10;
			toggleSwitch7.IsOn = flag2.GetValueOrDefault();
			ModernWpf.Controls.ToggleSwitch toggleSwitch8 = this.t16;
			RegistryKey registryKey9 = Registry.CurrentUser.OpenSubKey("Control Panel\\Accessibility\\StickyKeys", true);
			bool? flag11;
			if (registryKey9 == null)
			{
				flag11 = null;
			}
			else
			{
				object value8 = registryKey9.GetValue("Flags");
				flag11 = ((value8 != null) ? new bool?(value8.Equals("506")) : null);
			}
			flag2 = flag11;
			bool flag14;
			if (!flag2.GetValueOrDefault())
			{
				RegistryKey registryKey10 = Registry.CurrentUser.OpenSubKey("Control Panel\\Accessibility\\ToggleKeys", true);
				bool? flag12;
				if (registryKey10 == null)
				{
					flag12 = null;
				}
				else
				{
					object value9 = registryKey10.GetValue("Flags");
					flag12 = ((value9 != null) ? new bool?(value9.Equals("58")) : null);
				}
				flag2 = flag12;
				if (!flag2.GetValueOrDefault())
				{
					RegistryKey registryKey11 = Registry.CurrentUser.OpenSubKey("Control Panel\\Accessibility\\Keyboard Response", true);
					bool? flag13;
					if (registryKey11 == null)
					{
						flag13 = null;
					}
					else
					{
						object value10 = registryKey11.GetValue("Flags");
						flag13 = ((value10 != null) ? new bool?(value10.Equals("122")) : null);
					}
					flag2 = flag13;
					flag14 = flag2.GetValueOrDefault();
					goto IL_03CC;
				}
			}
			flag14 = true;
			IL_03CC:
			toggleSwitch8.IsOn = flag14;
			ModernWpf.Controls.ToggleSwitch toggleSwitch9 = this.t18;
			RegistryKey registryKey12 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard");
			bool? flag15;
			if (registryKey12 == null)
			{
				flag15 = null;
			}
			else
			{
				object value11 = registryKey12.GetValue("EnableVirtualizationBasedSecurity");
				flag15 = ((value11 != null) ? new bool?(value11.Equals(0)) : null);
			}
			flag2 = flag15;
			toggleSwitch9.IsOn = flag2.GetValueOrDefault();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000CAC4 File Offset: 0x0000ACC4
		
		private void t10_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				if (this.t10.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios").SetValue("HypervisorEnforcedCodeIntegrity", 0);
				}
				else
				{
					Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios").SetValue("HypervisorEnforcedCodeIntegrity", 1);
				}
				this.mw.RebootNotify(1);
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000CB34 File Offset: 0x0000AD34
		
		private void t11_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				if (this.t11.IsOn)
				{
					Process.Start("cmd.exe", "/C powercfg /h off");
				}
				else
				{
					Process.Start("cmd.exe", "/C powercfg /h on");
				}
				this.mw.RebootNotify(1);
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000CB84 File Offset: 0x0000AD84
		
		private void t12_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				if (this.t12.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management").SetValue("PagingFiles", new string[0], RegistryValueKind.MultiString);
				}
				else
				{
					Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management").SetValue("PagingFiles", new string[] { "?:\\pagefile.sys" }, RegistryValueKind.MultiString);
				}
				this.mw.RebootNotify(1);
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000CBFC File Offset: 0x0000ADFC
		
		private void t13_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				if (this.t13.IsOn)
				{
					Process.Start("cmd.exe", "/C powercfg -change -monitor-timeout-ac 0");
					Process.Start("cmd.exe", "/C powercfg -change -monitor-timeout-dc 0");
					Process.Start("cmd.exe", "/C powercfg -change -standby-timeout-ac 0");
					Process.Start("cmd.exe", "/C powercfg -change -standby-timeout-dc 0");
					Settings.Default.powercfgsl = true;
				}
				else
				{
					Process.Start("cmd.exe", "/C powercfg -change -monitor-timeout-ac 10");
					Process.Start("cmd.exe", "/C powercfg -change -monitor-timeout-dc 5");
					Process.Start("cmd.exe", "/C powercfg -change -standby-timeout-ac 30");
					Process.Start("cmd.exe", "/C powercfg -change -standby-timeout-dc 15");
					Settings.Default.powercfgsl = false;
				}
				Settings.Default.Save();
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000CCC4 File Offset: 0x0000AEC4
		
		private void t14_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				if (this.t14.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("EnableSmartScreen", 0);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer").SetValue("SmartScreenEnabled", "Off", RegistryValueKind.String);
					return;
				}
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("EnableSmartScreen", 1);
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer").SetValue("SmartScreenEnabled", "Warn", RegistryValueKind.String);
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000CD68 File Offset: 0x0000AF68
		
		private void t15_Toggled(object sender, RoutedEventArgs e)
		{
			Dictionary<string, Dictionary<string, string>> sr = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "sr");
			if (this.isLoaded)
			{
				if (this.checkWinVer() >= 22621 && this.t15.IsOn && global::System.Windows.Forms.MessageBox.Show(sr["status"]["uacwarn"], "MakuTweaker", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
				{
					this.t15.IsOn = false;
					return;
				}
				if (this.t15.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("EnableLUA", 0);
					RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Attachments");
					if (registryKey != null)
					{
						registryKey.SetValue("SaveZoneInformation", 1, RegistryValueKind.DWord);
					}
					RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Associations");
					if (registryKey2 == null)
					{
						return;
					}
					registryKey2.SetValue("LowRiskFileTypes", ".exe;.msi;.bat;", RegistryValueKind.String);
					return;
				}
				else
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System").SetValue("EnableLUA", 1);
				}
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000CE80 File Offset: 0x0000B080
		
		private void pv_Click(object sender, RoutedEventArgs e)
		{
			Dictionary<string, Dictionary<string, string>> oth = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "oth");
			try
			{
				using (RegistryKey key = Registry.ClassesRoot.CreateSubKey("Applications\\photoviewer.dll\\shell\\open"))
				{
					key.SetValue("MuiVerb", "@photoviewer.dll,-3043");
				}
				using (RegistryKey key2 = Registry.ClassesRoot.CreateSubKey("Applications\\photoviewer.dll\\shell\\open\\command"))
				{
					key2.SetValue("", "%SystemRoot%\\System32\\rundll32.exe \"%ProgramFiles%\\Windows Photo Viewer\\PhotoViewer.dll\", ImageViewer_Fullscreen %1", RegistryValueKind.String);
				}
				using (RegistryKey key3 = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows Photo Viewer\\Capabilities\\FileAssociations"))
				{
					key3.SetValue(".bmp", "PhotoViewer.FileAssoc.Tiff");
					key3.SetValue(".gif", "PhotoViewer.FileAssoc.Tiff");
					key3.SetValue(".jpeg", "PhotoViewer.FileAssoc.Tiff");
					key3.SetValue(".jpg", "PhotoViewer.FileAssoc.Tiff");
					key3.SetValue(".png", "PhotoViewer.FileAssoc.Tiff");
				}
				this.pv.IsEnabled = false;
				Settings.Default.b10 = true;
				this.mw.ChSt(oth["status"]["o2b"]);
			}
			catch (Exception ex)
			{
				global::System.Windows.MessageBox.Show("Ошибка: " + ex.Message);
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000CFF8 File Offset: 0x0000B1F8
		
		private void t16_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				if (this.t16.IsOn)
				{
					Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\StickyKeys").SetValue("Flags", "506");
					Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\Keyboard Response").SetValue("Flags", "122");
					Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\ToggleKeys").SetValue("Flags", "58");
				}
				else
				{
					Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\StickyKeys").SetValue("Flags", "510");
					Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\Keyboard Response").SetValue("Flags", "126");
					Registry.CurrentUser.CreateSubKey("Control Panel\\Accessibility\\ToggleKeys").SetValue("Flags", "62");
				}
				this.mw.RebootNotify(1);
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000D0E0 File Offset: 0x0000B2E0
		
		private void report_Click(object sender, RoutedEventArgs e)
		{
			Dictionary<string, Dictionary<string, string>> oth = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "oth");
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
			saveFileDialog.Filter = "HTML (*.html)|*.html";
			saveFileDialog.Title = "Microsoft Battery Report";
			saveFileDialog.FileName = "battery-report.html";
			if (saveFileDialog.ShowDialog().GetValueOrDefault())
			{
				string reportPath = saveFileDialog.FileName;
				try
				{
					Process.Start("cmd.exe", "/c powercfg /batteryreport /output \"" + reportPath + "\"");
					this.mw.ChSt(oth["status"]["o1b"]);
				}
				catch
				{
				}
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000D19C File Offset: 0x0000B39C
		
		private void t18_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				if (this.t18.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard").SetValue("EnableVirtualizationBasedSecurity", 0);
				}
				else
				{
					Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Control\\DeviceGuard").SetValue("EnableVirtualizationBasedSecurity", 1);
				}
				this.mw.RebootNotify(1);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000D20A File Offset: 0x0000B40A
		
		private void t17_Toggled(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000D20C File Offset: 0x0000B40C
		
		private void pwsh_Click(object sender, RoutedEventArgs e)
		{
			Process.Start(new ProcessStartInfo("powershell", "-Command Set-ExecutionPolicy RemoteSigned -Force")
			{
				CreateNoWindow = true,
				UseShellExecute = false
			});
			this.pwsh.IsEnabled = false;
			Settings.Default.pwsh = !this.pwsh.IsEnabled;
		}

		// Token: 0x040000EF RID: 239
		private bool isLoaded;

		// Token: 0x040000F0 RID: 240
		
		private MainWindow mw = (MainWindow)global::System.Windows.Application.Current.MainWindow;
	}
}

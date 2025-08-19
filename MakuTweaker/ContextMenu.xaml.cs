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
using Microsoft.Win32;
using ModernWpf.Controls;

namespace MakuTweakerNew
{
	// Token: 0x02000004 RID: 4
	public partial class ContextMenu : global::System.Windows.Controls.Page
	{
		// Token: 0x06000020 RID: 32 RVA: 0x0000301C File Offset: 0x0000121C
		public ContextMenu()
		{
			this.InitializeComponent();
			this.checkReg();
			this.LoadLang();
			if (this.checkWinVer() < 22000)
			{
				this.t15.Visibility = Visibility.Collapsed;
				this.t13.Visibility = Visibility.Collapsed;
				this.t4.Visibility = Visibility.Collapsed;
			}
			this.isLoaded = true;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003090 File Offset: 0x00001290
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

		// Token: 0x06000022 RID: 34 RVA: 0x000030FC File Offset: 0x000012FC
		
		private void t1_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.o8 = this.t1.IsOn;
				if (this.t1.IsOn)
				{
					Registry.CurrentUser.CreateSubKey("Control Panel\\Desktop").SetValue("MenuShowDelay", "50");
				}
				else
				{
					Registry.CurrentUser.CreateSubKey("Control Panel\\Desktop").SetValue("MenuShowDelay", "400");
				}
				this.mw.RebootNotify(2);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003180 File Offset: 0x00001380
		
		private void t2_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm2 = this.t2.IsOn;
				if (this.t2.IsOn)
				{
					try
					{
						Registry.ClassesRoot.DeleteSubKey("CLSID\\{09A47860-11B0-4DA5-AFA5-26D86198A780}\\InprocServer32");
						Registry.ClassesRoot.DeleteSubKey("CLSID\\{09A47860-11B0-4DA5-AFA5-26D86198A780}\\Version");
						return;
					}
					catch
					{
						return;
					}
				}
				Registry.ClassesRoot.CreateSubKey("CLSID\\{09A47860-11B0-4DA5-AFA5-26D86198A780}\\InprocServer32").SetValue("", "C:\\Program Files\\Windows Defender\\shellext.dll");
				Registry.ClassesRoot.CreateSubKey("CLSID\\{09A47860-11B0-4DA5-AFA5-26D86198A780}\\InprocServer32").SetValue("ThreadingModel", "Apartment");
				Registry.ClassesRoot.CreateSubKey("CLSID\\{09A47860-11B0-4DA5-AFA5-26D86198A780}\\Version").SetValue("", "10.0.22621.1");
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003248 File Offset: 0x00001448
		
		private void t3_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm3 = this.t3.IsOn;
				if (this.t3.IsOn)
				{
					try
					{
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked").SetValue("{9F156763-7844-4DC4-B2B1-901F640F5155}", "");
						goto IL_0063;
					}
					catch
					{
						goto IL_0063;
					}
				}
				try
				{
					Registry.LocalMachine.DeleteSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked");
				}
				catch
				{
				}
				IL_0063:
				this.mw.RebootNotify(2);
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000032E0 File Offset: 0x000014E0
		
		private void t4_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm4 = this.t4.IsOn;
				if (this.t4.IsOn)
				{
					try
					{
						Registry.ClassesRoot.CreateSubKey("*\\shell\\pintohomefile").SetValue("ProgrammaticAccessOnly", "");
						Registry.ClassesRoot.CreateSubKey("Drive\\shell\\pintohomefile").SetValue("ProgrammaticAccessOnly", "");
						Registry.ClassesRoot.CreateSubKey("Folder\\shell\\pintohomefile").SetValue("ProgrammaticAccessOnly", "");
						Registry.ClassesRoot.CreateSubKey("Network\\shell\\pintohomefile").SetValue("ProgrammaticAccessOnly", "");
						Registry.ClassesRoot.DeleteSubKeyTree("Drive\\shell\\pintohome");
						Registry.ClassesRoot.DeleteSubKeyTree("Folder\\shell\\pintohome");
						Registry.ClassesRoot.DeleteSubKeyTree("Network\\shell\\pintohome");
						goto IL_02E5;
					}
					catch
					{
						goto IL_02E5;
					}
				}
				try
				{
					Registry.ClassesRoot.CreateSubKey("AllFilesystemObjects\\shell\\pintohome").SetValue("CommandStateHandler", "{b455f46e-e4af-4035-b0a4-cf18d2f6f28e}");
					Registry.ClassesRoot.CreateSubKey("AllFilesystemObjects\\shell\\pintohome").SetValue("CommandStateSync", "");
					Registry.ClassesRoot.CreateSubKey("AllFilesystemObjects\\shell\\pintohome").SetValue("MUIVerb", "@shell32.dll,-51377");
					Registry.ClassesRoot.CreateSubKey("AllFilesystemObjects\\shell\\pintohome\\command").SetValue("DelegateExecute", "{b455f46e-e4af-4035-b0a4-cf18d2f6f28e}");
					Registry.ClassesRoot.CreateSubKey("Drive\\shell\\pintohome").SetValue("CommandStateHandler", "{b455f46e-e4af-4035-b0a4-cf18d2f6f28e}");
					Registry.ClassesRoot.CreateSubKey("Drive\\shell\\pintohome").SetValue("CommandStateSync", "");
					Registry.ClassesRoot.CreateSubKey("Drive\\shell\\pintohome").SetValue("MUIVerb", "@shell32.dll,-51377");
					Registry.ClassesRoot.CreateSubKey("Drive\\shell\\pintohome").SetValue("NeverDefault", "");
					Registry.ClassesRoot.CreateSubKey("Drive\\shell\\pintohome\\command").SetValue("DelegateExecute", "{b455f46e-e4af-4035-b0a4-cf18d2f6f28e}");
					Registry.ClassesRoot.CreateSubKey("Folder\\shell\\pintohome").SetValue("AppliesTo", "System.ParsingName:<>\"::{679f85cb-0220-4080-b29b-5540cc05aab6}\" AND System.ParsingName:<>\"::{645FF040-5081-101B-9F08-00AA002F954E}\" AND System.IsFolder:=System.StructuredQueryType.Boolean#True");
					Registry.ClassesRoot.CreateSubKey("Folder\\shell\\pintohome").SetValue("MUIVerb", "@shell32.dll,-51377");
					Registry.ClassesRoot.CreateSubKey("Folder\\shell\\pintohome\\command").SetValue("DelegateExecute", "{b455f46e-e4af-4035-b0a4-cf18d2f6f28e}");
					Registry.ClassesRoot.CreateSubKey("Network\\shell\\pintohome").SetValue("CommandStateHandler", "{b455f46e-e4af-4035-b0a4-cf18d2f6f28e}");
					Registry.ClassesRoot.CreateSubKey("Network\\shell\\pintohome").SetValue("CommandStateSync", "");
					Registry.ClassesRoot.CreateSubKey("Network\\shell\\pintohome").SetValue("MUIVerb", "@shell32.dll,-51377");
					Registry.ClassesRoot.CreateSubKey("Network\\shell\\pintohome").SetValue("NeverDefault", "");
					Registry.ClassesRoot.CreateSubKey("Network\\shell\\pintohome\\command").SetValue("DelegateExecute", "{b455f46e-e4af-4035-b0a4-cf18d2f6f28e}");
				}
				catch
				{
				}
				IL_02E5:
				this.mw.RebootNotify(2);
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003614 File Offset: 0x00001814
		
		private void t5_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm5 = this.t5.IsOn;
				if (this.t5.IsOn)
				{
					try
					{
						Registry.ClassesRoot.DeleteSubKey("AllFilesystemObjects\\shellex\\ContextMenuHandlers\\ModernSharing");
						return;
					}
					catch
					{
						return;
					}
				}
				Registry.ClassesRoot.CreateSubKey("AllFilesystemObjects\\shellex\\ContextMenuHandlers\\ModernSharing").SetValue("", "{e2bf9676-5f8f-435c-97eb-11607a5bedf7}");
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003690 File Offset: 0x00001890
		
		private void t6_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm6 = this.t6.IsOn;
				if (this.t6.IsOn)
				{
					try
					{
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked").SetValue("{596AB062-B4D2-4215-9F74-E9109B0A8153}", "");
						goto IL_0063;
					}
					catch
					{
						goto IL_0063;
					}
				}
				try
				{
					Registry.LocalMachine.DeleteSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked");
				}
				catch
				{
				}
				IL_0063:
				this.mw.RebootNotify(2);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003728 File Offset: 0x00001928
		
		private void t7_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm7 = this.t7.IsOn;
				if (this.t7.IsOn)
				{
					try
					{
						Registry.ClassesRoot.DeleteSubKey("Folder\\ShellEx\\ContextMenuHandlers\\Library Location");
						return;
					}
					catch
					{
						return;
					}
				}
				Registry.ClassesRoot.CreateSubKey("Folder\\ShellEx\\ContextMenuHandlers\\Library Location").SetValue("", "{3dad6c5d-2167-4cae-9914-f99e41c12cfa}");
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000037A4 File Offset: 0x000019A4
		
		private void t8_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm8 = this.t8.IsOn;
				if (this.t8.IsOn)
				{
					try
					{
						Registry.ClassesRoot.CreateSubKey("AllFilesystemObjects\\shellex\\ContextMenuHandlers\\SendTo").SetValue("", "");
						goto IL_006C;
					}
					catch
					{
						goto IL_006C;
					}
				}
				Registry.ClassesRoot.CreateSubKey("AllFilesystemObjects\\shellex\\ContextMenuHandlers\\SendTo").SetValue("", "{7BA4C740-9E81-11CF-99D3-00AA004AE837}");
				IL_006C:
				this.mw.RebootNotify(2);
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000383C File Offset: 0x00001A3C
		
		private void t9_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm9 = this.t9.IsOn;
				if (this.t9.IsOn)
				{
					try
					{
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked").SetValue("{f81e9010-6ea4-11ce-a7ff-00aa003ca9f6}", "");
						goto IL_0063;
					}
					catch
					{
						goto IL_0063;
					}
				}
				try
				{
					Registry.LocalMachine.DeleteSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked");
				}
				catch
				{
				}
				IL_0063:
				this.mw.RebootNotify(2);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000038D4 File Offset: 0x00001AD4
		
		private void t10_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm10 = this.t10.IsOn;
				if (this.t10.IsOn)
				{
					try
					{
						Registry.ClassesRoot.DeleteSubKey("AllFilesystemObjects\\shellex\\ContextMenuHandlers\\CopyAsPathMenu");
						return;
					}
					catch
					{
						return;
					}
				}
				Registry.ClassesRoot.CreateSubKey("AllFilesystemObjects\\shellex\\ContextMenuHandlers\\CopyAsPathMenu").SetValue("", "{f3d06e7c-1e45-4a26-847e-f9fcdee59be0}");
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003950 File Offset: 0x00001B50
		
		private void t11_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm11 = this.t11.IsOn;
				if (this.t11.IsOn)
				{
					try
					{
						Registry.LocalMachine.DeleteSubKey("SOFTWARE\\Classes\\Folder\\shellex\\ContextMenuHandlers\\PintoStartScreen");
						Registry.ClassesRoot.CreateSubKey("exefile\\shellex\\ContextMenuHandlers\\PintoStartScreen").SetValue("", "");
						return;
					}
					catch
					{
						return;
					}
				}
				Registry.LocalMachine.CreateSubKey("SOFTWARE\\Classes\\Folder\\shellex\\ContextMenuHandlers\\PintoStartScreen").SetValue("", "{470C0EBD-5D73-4d58-9CED-E91E22E23282}");
				Registry.ClassesRoot.CreateSubKey("exefile\\shellex\\ContextMenuHandlers\\PintoStartScreen").SetValue("", "{470C0EBD-5D73-4d58-9CED-E91E22E23282}");
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003A0C File Offset: 0x00001C0C
		
		private void t12_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm12 = this.t12.IsOn;
				if (this.t12.IsOn)
				{
					try
					{
						Registry.ClassesRoot.DeleteSubKey("*\\shellex\\ContextMenuHandlers\\{90AA3A4E-1CBA-4233-B8BB-535773D48449}");
						return;
					}
					catch
					{
						return;
					}
				}
				Registry.ClassesRoot.CreateSubKey("*\\shellex\\ContextMenuHandlers\\{90AA3A4E-1CBA-4233-B8BB-535773D48449}").SetValue("", "Taskband Pin");
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003A88 File Offset: 0x00001C88
		
		private void t13_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm13 = this.t13.IsOn;
				if (this.t13.IsOn)
				{
					try
					{
						Registry.ClassesRoot.DeleteSubKeyTree("Folder\\shell\\opennewtab");
						return;
					}
					catch
					{
						return;
					}
				}
				Registry.ClassesRoot.CreateSubKey("Folder\\shell\\opennewtab").SetValue("CommandStateHandler", "{11dbb47c-a525-400b-9e80-a54615a090c0}");
				Registry.ClassesRoot.CreateSubKey("Folder\\shell\\opennewtab").SetValue("CommandStateSync", "");
				Registry.ClassesRoot.CreateSubKey("Folder\\shell\\opennewtab").SetValue("LaunchExplorerFlags", 32);
				Registry.ClassesRoot.CreateSubKey("Folder\\shell\\opennewtab").SetValue("MUIVerb", "@windows.storage.dll,-8519");
				Registry.ClassesRoot.CreateSubKey("Folder\\shell\\opennewtab").SetValue("MultiSelectModel", "Document");
				Registry.ClassesRoot.CreateSubKey("Folder\\shell\\opennewtab").SetValue("OnlyInBrowserWindow", "");
				Registry.ClassesRoot.CreateSubKey("Folder\\shell\\opennewtab\\command").SetValue("DelegateExecute", "{11dbb47c-a525-400b-9e80-a54615a090c0}");
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003BC4 File Offset: 0x00001DC4
		
		private void t14_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm14 = this.t14.IsOn;
				if (this.t14.IsOn)
				{
					try
					{
						Registry.CurrentUser.CreateSubKey("Software\\NVIDIA Corporation\\Global\\NvCplApi\\Policies").SetValue("ContextUIPolicy", 0);
						return;
					}
					catch
					{
						return;
					}
				}
				try
				{
					Registry.CurrentUser.CreateSubKey("Software\\NVIDIA Corporation\\Global\\NvCplApi\\Policies").SetValue("ContextUIPolicy", 2);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003C64 File Offset: 0x00001E64
		
		private void t15_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.cm15 = this.t15.IsOn;
				if (this.t15.IsOn)
				{
					Process.Start("cmd.exe", "/c \"reg.exe add \"HKCU\\Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\\InprocServer32\" /f /ve\"");
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\HideDesktopIcons\\NewStartPanel").SetValue("{20D04FE0-3AEA-1069-A2D8-08002B30309D}", 0);
				}
				else
				{
					Process.Start("cmd.exe", "/c \"reg delete \"HKCU\\Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\\InprocServer32\" /f\"");
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\HideDesktopIcons\\NewStartPanel").SetValue("{20D04FE0-3AEA-1069-A2D8-08002B30309D}", 0);
				}
				this.mw.RebootNotify(2);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003D0C File Offset: 0x00001F0C
		private void LoadLang()
		{
			string text = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> cm = MainWindow.Localization.LoadLocalization(text, "cm");
			Dictionary<string, Dictionary<string, string>> basel = MainWindow.Localization.LoadLocalization(text, "base");
			this.label.Text = cm["main"]["label"];
			this.t15.Header = cm["main"]["t1"];
			this.t1.Header = cm["main"]["o8"];
			this.t2.Header = cm["main"]["t2"];
			this.t3.Header = cm["main"]["t3"];
			this.t4.Header = cm["main"]["t4"];
			this.t5.Header = cm["main"]["t5"];
			this.t6.Header = cm["main"]["t6"];
			this.t7.Header = cm["main"]["t7"];
			this.t8.Header = cm["main"]["t8"];
			this.t9.Header = cm["main"]["t9"];
			this.t10.Header = cm["main"]["t10"];
			this.t11.Header = cm["main"]["t11"];
			this.t12.Header = cm["main"]["t12"];
			this.t13.Header = cm["main"]["t13"];
			this.t14.Header = cm["main"]["t14"];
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
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004304 File Offset: 0x00002504
		private void checkReg()
		{
			ToggleSwitch toggleSwitch = this.t1;
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop");
			bool? flag;
			if (registryKey == null)
			{
				flag = null;
			}
			else
			{
				object value = registryKey.GetValue("MenuShowDelay");
				flag = ((value != null) ? new bool?(value.Equals("50")) : null);
			}
			bool? flag2 = flag;
			toggleSwitch.IsOn = flag2.GetValueOrDefault();
			ToggleSwitch toggleSwitch2 = this.t3;
			RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked");
			bool? flag3;
			if (registryKey2 == null)
			{
				flag3 = null;
			}
			else
			{
				object value2 = registryKey2.GetValue("{9F156763-7844-4DC4-B2B1-901F640F5155}");
				flag3 = ((value2 != null) ? new bool?(value2.Equals("")) : null);
			}
			flag2 = flag3;
			toggleSwitch2.IsOn = flag2.GetValueOrDefault();
			this.t5.IsOn = Registry.ClassesRoot.OpenSubKey("AllFilesystemObjects\\shellex\\ContextMenuHandlers\\ModernSharing") == null;
			ToggleSwitch toggleSwitch3 = this.t6;
			RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked");
			bool? flag4;
			if (registryKey3 == null)
			{
				flag4 = null;
			}
			else
			{
				object value3 = registryKey3.GetValue("{596AB062-B4D2-4215-9F74-E9109B0A8153}");
				flag4 = ((value3 != null) ? new bool?(value3.Equals("")) : null);
			}
			flag2 = flag4;
			toggleSwitch3.IsOn = flag2.GetValueOrDefault();
			this.t7.IsOn = Registry.ClassesRoot.OpenSubKey("Folder\\ShellEx\\ContextMenuHandlers\\Library Location") == null;
			ToggleSwitch toggleSwitch4 = this.t8;
			RegistryKey registryKey4 = Registry.ClassesRoot.OpenSubKey("AllFilesystemObjects\\shellex\\ContextMenuHandlers\\SendTo");
			bool? flag5;
			if (registryKey4 == null)
			{
				flag5 = null;
			}
			else
			{
				object value4 = registryKey4.GetValue("");
				flag5 = ((value4 != null) ? new bool?(value4.Equals("")) : null);
			}
			flag2 = flag5;
			toggleSwitch4.IsOn = flag2.GetValueOrDefault();
			ToggleSwitch toggleSwitch5 = this.t9;
			RegistryKey registryKey5 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Shell Extensions\\Blocked");
			bool? flag6;
			if (registryKey5 == null)
			{
				flag6 = null;
			}
			else
			{
				object value5 = registryKey5.GetValue("{f81e9010-6ea4-11ce-a7ff-00aa003ca9f6}");
				flag6 = ((value5 != null) ? new bool?(value5.Equals("")) : null);
			}
			flag2 = flag6;
			toggleSwitch5.IsOn = flag2.GetValueOrDefault();
			this.t10.IsOn = Registry.ClassesRoot.OpenSubKey("AllFilesystemObjects\\shellex\\ContextMenuHandlers\\CopyAsPathMenu") == null;
			ToggleSwitch toggleSwitch6 = this.t11;
			bool flag8;
			if (Registry.LocalMachine.OpenSubKey("SOFTWARE\\Classes\\Folder\\shellex\\ContextMenuHandlers\\PintoStartScreen") != null)
			{
				RegistryKey registryKey6 = Registry.ClassesRoot.CreateSubKey("exefile\\shellex\\ContextMenuHandlers\\PintoStartScreen");
				bool? flag7;
				if (registryKey6 == null)
				{
					flag7 = null;
				}
				else
				{
					object value6 = registryKey6.GetValue("");
					flag7 = ((value6 != null) ? new bool?(value6.Equals("")) : null);
				}
				flag2 = flag7;
				flag8 = flag2.GetValueOrDefault();
			}
			else
			{
				flag8 = true;
			}
			toggleSwitch6.IsOn = flag8;
			this.t12.IsOn = Registry.ClassesRoot.OpenSubKey("*\\shellex\\ContextMenuHandlers\\{90AA3A4E-1CBA-4233-B8BB-535773D48449}") == null;
			this.t13.IsOn = Registry.ClassesRoot.OpenSubKey("Folder\\shell\\opennewtab") == null;
			ToggleSwitch toggleSwitch7 = this.t14;
			RegistryKey registryKey7 = Registry.CurrentUser.OpenSubKey("Software\\NVIDIA Corporation\\Global\\NvCplApi\\Policies");
			bool? flag9;
			if (registryKey7 == null)
			{
				flag9 = null;
			}
			else
			{
				object value7 = registryKey7.GetValue("ContextUIPolicy");
				flag9 = ((value7 != null) ? new bool?(value7.Equals(0)) : null);
			}
			flag2 = flag9;
			toggleSwitch7.IsOn = flag2.GetValueOrDefault();
			ToggleSwitch toggleSwitch8 = this.t15;
			RegistryKey registryKey8 = Registry.CurrentUser.OpenSubKey("Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\\InprocServer32");
			bool? flag10;
			if (registryKey8 == null)
			{
				flag10 = null;
			}
			else
			{
				object value8 = registryKey8.GetValue("");
				flag10 = ((value8 != null) ? new bool?(value8.Equals("")) : null);
			}
			flag2 = flag10;
			toggleSwitch8.IsOn = flag2.GetValueOrDefault();
			this.t2.IsOn = Registry.ClassesRoot.OpenSubKey("CLSID\\{09A47860-11B0-4DA5-AFA5-26D86198A780}\\InprocServer32") == null || Registry.ClassesRoot.OpenSubKey("CLSID\\{09A47860-11B0-4DA5-AFA5-26D86198A780}\\Version") == null;
			ToggleSwitch toggleSwitch9 = this.t4;
			bool flag15;
			if (Registry.ClassesRoot.OpenSubKey("Network\\shell\\pintohome") != null && Registry.ClassesRoot.OpenSubKey("Drive\\shell\\pintohome") != null && Registry.ClassesRoot.OpenSubKey("Folder\\shell\\pintohome") != null)
			{
				RegistryKey registryKey9 = Registry.ClassesRoot.OpenSubKey("Drive\\shell\\pintohomefile");
				bool? flag11;
				if (registryKey9 == null)
				{
					flag11 = null;
				}
				else
				{
					object value9 = registryKey9.GetValue("ProgrammaticAccessOnly");
					flag11 = ((value9 != null) ? new bool?(value9.Equals("")) : null);
				}
				flag2 = flag11;
				if (!flag2.GetValueOrDefault())
				{
					RegistryKey registryKey10 = Registry.ClassesRoot.OpenSubKey("Folder\\shell\\pintohomefile");
					bool? flag12;
					if (registryKey10 == null)
					{
						flag12 = null;
					}
					else
					{
						object value10 = registryKey10.GetValue("ProgrammaticAccessOnly");
						flag12 = ((value10 != null) ? new bool?(value10.Equals("")) : null);
					}
					flag2 = flag12;
					if (!flag2.GetValueOrDefault())
					{
						RegistryKey registryKey11 = Registry.ClassesRoot.OpenSubKey("Network\\shell\\pintohomefile");
						bool? flag13;
						if (registryKey11 == null)
						{
							flag13 = null;
						}
						else
						{
							object value11 = registryKey11.GetValue("ProgrammaticAccessOnly");
							flag13 = ((value11 != null) ? new bool?(value11.Equals("")) : null);
						}
						flag2 = flag13;
						if (!flag2.GetValueOrDefault())
						{
							RegistryKey registryKey12 = Registry.ClassesRoot.OpenSubKey("*\\shell\\pintohomefile");
							bool? flag14;
							if (registryKey12 == null)
							{
								flag14 = null;
							}
							else
							{
								object value12 = registryKey12.GetValue("ProgrammaticAccessOnly");
								flag14 = ((value12 != null) ? new bool?(value12.Equals("")) : null);
							}
							flag2 = flag14;
							flag15 = flag2.GetValueOrDefault();
							goto IL_0528;
						}
					}
				}
			}
			flag15 = true;
			IL_0528:
			toggleSwitch9.IsOn = flag15;
		}

		// Token: 0x04000014 RID: 20
		
		private MainWindow mw = (MainWindow)Application.Current.MainWindow;

		// Token: 0x04000015 RID: 21
		private bool isLoaded;
	}
}

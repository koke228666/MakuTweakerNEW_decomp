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
	// Token: 0x0200000F RID: 15
	public partial class StartMenuAndTaskbar : global::System.Windows.Controls.Page
	{
		// Token: 0x060000BB RID: 187 RVA: 0x0000AEB4 File Offset: 0x000090B4
		public StartMenuAndTaskbar()
		{
			this.InitializeComponent();
			this.checkReg();
			if (this.checkWinVer() >= 22631)
			{
				this.st1.Visibility = Visibility.Collapsed;
			}
			if (this.checkWinVer() >= 26120)
			{
				this.st2.Visibility = Visibility.Collapsed;
				this.st3.Visibility = Visibility.Collapsed;
			}
			this.LoadLang(Settings.Default.lang);
			this.isLoaded = true;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000AF40 File Offset: 0x00009140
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

		// Token: 0x060000BD RID: 189 RVA: 0x0000AFAC File Offset: 0x000091AC
		
		private void st1_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.st1 = this.st1.IsOn;
				if (this.st1.IsOn)
				{
					try
					{
						Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("ShowTaskViewButton", 0);
						Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("TaskbarDa", 0);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\PolicyManager\\default\\NewsAndInterests\\AllowNewsAndInterests").SetValue("value", 0, RegistryValueKind.DWord);
						Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("TaskbarMn", 0);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Dsh").SetValue("AllowNewsAndInterests", 0);
						return;
					}
					catch (Exception)
					{
						return;
					}
				}
				try
				{
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("ShowTaskViewButton", 1);
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("TaskbarDa", 1);
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("TaskbarMn", 1);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\PolicyManager\\default\\NewsAndInterests\\AllowNewsAndInterests").SetValue("value", 1);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Dsh").SetValue("AllowNewsAndInterests", 1);
				}
				catch
				{
				}
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000B150 File Offset: 0x00009350
		
		private void st2_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.st2 = this.st2.IsOn;
				if (this.st2.IsOn)
				{
					try
					{
						Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Taskband").SetValue("MinThumbSizePX", 500);
						goto IL_007F;
					}
					catch
					{
						goto IL_007F;
					}
				}
				try
				{
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Taskband").SetValue("MinThumbSizePX", 170);
				}
				catch
				{
				}
				IL_007F:
				this.mw.RebootNotify(2);
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000B204 File Offset: 0x00009404
		
		private void st3_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.st3 = this.st3.IsOn;
				if (this.st3.IsOn)
				{
					try
					{
						Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\HideDesktopIcons\\NewStartPanel").SetValue("{20D04FE0-3AEA-1069-A2D8-08002B30309D}", 0);
						Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("ExtendedUIHoverTime", 10);
						goto IL_009B;
					}
					catch
					{
						goto IL_009B;
					}
				}
				try
				{
					Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced").SetValue("ExtendedUIHoverTime", 750);
				}
				catch
				{
				}
				IL_009B:
				this.mw.RebootNotify(2);
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000B2D4 File Offset: 0x000094D4
		
		private void st5_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.st5 = this.st5.IsOn;
				if (this.st5.IsOn)
				{
					try
					{
						Registry.CurrentUser.CreateSubKey("Software\\Policies\\Microsoft\\Windows\\Explorer").SetValue("DisableSearchBoxSuggestions", 1);
						return;
					}
					catch
					{
						return;
					}
				}
				try
				{
					Registry.CurrentUser.CreateSubKey("Software\\Policies\\Microsoft\\Windows\\Explorer").SetValue("DisableSearchBoxSuggestions", 0);
				}
				catch
				{
				}
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000B374 File Offset: 0x00009574
		
		private void LoadLang(string lang)
		{
			string text = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> basel = MainWindow.Localization.LoadLocalization(text, "base");
			Dictionary<string, Dictionary<string, string>> stask = MainWindow.Localization.LoadLocalization(text, "stask");
			this.label.Text = stask["main"]["label"];
			this.st1.Header = stask["main"]["st1"];
			this.st2.Header = stask["main"]["st2"];
			this.st3.Header = stask["main"]["st3"];
			this.st5.Header = stask["main"]["st5"];
			this.st1.OnContent = basel["def"]["on"];
			this.st2.OnContent = basel["def"]["on"];
			this.st3.OnContent = basel["def"]["on"];
			this.st5.OnContent = basel["def"]["on"];
			this.st1.OffContent = basel["def"]["off"];
			this.st2.OffContent = basel["def"]["off"];
			this.st3.OffContent = basel["def"]["off"];
			this.st5.OffContent = basel["def"]["off"];
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000B54C File Offset: 0x0000974C
		private void checkReg()
		{
			ToggleSwitch toggleSwitch = this.st1;
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", true);
			bool? flag;
			if (registryKey == null)
			{
				flag = null;
			}
			else
			{
				object value = registryKey.GetValue("ShowTaskViewButton");
				flag = ((value != null) ? new bool?(value.Equals(0)) : null);
			}
			bool? flag2 = flag;
			toggleSwitch.IsOn = flag2.GetValueOrDefault();
			ToggleSwitch toggleSwitch2 = this.st2;
			RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Taskband", true);
			bool? flag3;
			if (registryKey2 == null)
			{
				flag3 = null;
			}
			else
			{
				object value2 = registryKey2.GetValue("MinThumbSizePX");
				flag3 = ((value2 != null) ? new bool?(value2.Equals(500)) : null);
			}
			flag2 = flag3;
			toggleSwitch2.IsOn = flag2.GetValueOrDefault();
			ToggleSwitch toggleSwitch3 = this.st3;
			RegistryKey registryKey3 = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\HideDesktopIcons\\NewStartPanel", true);
			bool? flag4;
			if (registryKey3 == null)
			{
				flag4 = null;
			}
			else
			{
				object value3 = registryKey3.GetValue("{20D04FE0-3AEA-1069-A2D8-08002B30309D}");
				flag4 = ((value3 != null) ? new bool?(value3.Equals(0)) : null);
			}
			flag2 = flag4;
			toggleSwitch3.IsOn = flag2.GetValueOrDefault();
			ToggleSwitch toggleSwitch4 = this.st5;
			RegistryKey registryKey4 = Registry.CurrentUser.OpenSubKey("Software\\Policies\\Microsoft\\Windows\\Explorer", true);
			bool? flag5;
			if (registryKey4 == null)
			{
				flag5 = null;
			}
			else
			{
				object value4 = registryKey4.GetValue("DisableSearchBoxSuggestions");
				flag5 = ((value4 != null) ? new bool?(value4.Equals(1)) : null);
			}
			flag2 = flag5;
			toggleSwitch4.IsOn = flag2.GetValueOrDefault();
		}

		// Token: 0x040000E7 RID: 231
		private bool isLoaded;

		// Token: 0x040000E8 RID: 232
		
		private MainWindow mw = (MainWindow)Application.Current.MainWindow;
	}
}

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
	// Token: 0x02000011 RID: 17
	public partial class Telemetry : global::System.Windows.Controls.Page
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x0000D704 File Offset: 0x0000B904
		public Telemetry()
		{
			this.InitializeComponent();
			this.checkReg();
			this.LoadLang();
			this.isLoaded = true;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000D744 File Offset: 0x0000B944
		
		private void t1_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.t1 = this.t1.IsOn;
				if (this.t1.IsOn)
				{
					try
					{
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection").SetValue("AllowTelemetry", 0);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection").SetValue("AllowTelemetry", 0);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection").SetValue("MaxTelemetryAllowed", 0);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows NT\\CurrentVersion\\Software Protection Platform").SetValue("NoGenTicket", 1);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection").SetValue("DoNotShowFeedbackNotifications", 1);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("AITEnable", 0);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("AllowTelemetry", 0);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("DisableEngine", 1);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("DisableInventory", 1);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("DisablePCA", 1);
						Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("DisableUAR", 1);
					}
					catch
					{
					}
					this.isNotify = false;
					if (!this.isbycheck)
					{
						this.t2.IsOn = true;
						this.t3.IsOn = true;
						this.t4.IsOn = true;
						this.t5.IsOn = true;
						this.t6.IsOn = true;
						this.mw.RebootNotify(1);
					}
					this.isNotify = true;
					return;
				}
				try
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection").SetValue("AllowTelemetry", 1);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection").SetValue("AllowTelemetry", 1);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection").SetValue("MaxTelemetryAllowed", 1);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows NT\\CurrentVersion\\Software Protection Platform").SetValue("NoGenTicket", 0);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection").SetValue("DoNotShowFeedbackNotifications", 0);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("AITEnable", 1);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("AllowTelemetry", 1);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("DisableEngine", 0);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("DisableInventory", 0);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("DisablePCA", 0);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\AppCompat").SetValue("DisableUAR", 0);
				}
				catch
				{
				}
				this.isNotify = false;
				if (!this.isbycheck)
				{
					this.t2.IsOn = false;
					this.t3.IsOn = false;
					this.t4.IsOn = false;
					this.t5.IsOn = false;
					this.t6.IsOn = false;
					this.mw.RebootNotify(1);
				}
				this.isNotify = true;
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000DB28 File Offset: 0x0000BD28
		
		private void t2_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.t2 = this.t2.IsOn;
				if (this.t2.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\CapabilityAccessManager\\ConsentStore\\appDiagnostics").SetValue("Value", "Deny", RegistryValueKind.String);
				}
				else
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\CapabilityAccessManager\\ConsentStore\\appDiagnostics").SetValue("Value", "Allow", RegistryValueKind.String);
					this.isbycheck = true;
					this.t1.IsOn = false;
					this.isbycheck = false;
				}
				if (this.isNotify)
				{
					this.mw.RebootNotify(1);
				}
				if (this.t2.IsOn && this.t3.IsOn && this.t4.IsOn && this.t5.IsOn && this.t6.IsOn)
				{
					this.isbycheck = true;
					this.t1.IsOn = true;
					this.isbycheck = false;
				}
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000DC2C File Offset: 0x0000BE2C
		
		private void t3_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.t3 = this.t3.IsOn;
				if (this.t3.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System").SetValue("UploadUserActivities", 0);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System").SetValue("PublishUserActivities", 0);
				}
				else
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System").SetValue("UploadUserActivities", 1);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System").SetValue("PublishUserActivities", 1);
					this.isbycheck = true;
					this.t1.IsOn = false;
					this.isbycheck = false;
				}
				if (this.isNotify)
				{
					this.mw.RebootNotify(1);
				}
				if (this.t2.IsOn && this.t3.IsOn && this.t4.IsOn && this.t5.IsOn && this.t6.IsOn)
				{
					this.isbycheck = true;
					this.t1.IsOn = true;
					this.isbycheck = false;
				}
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000DD70 File Offset: 0x0000BF70
		
		private void t4_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.t4 = this.t4.IsOn;
				if (this.t4.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WDI\\{9c5a40da-b965-4fc3-8781-88dd50a6299d}").SetValue("ScenarioExecutionEnabled", 0);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\DeviceHealthAttestationService").SetValue("EnableDeviceHealthAttestationService", 0);
				}
				else
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WDI\\{9c5a40da-b965-4fc3-8781-88dd50a6299d}").SetValue("ScenarioExecutionEnabled", 1);
					this.isbycheck = true;
					this.t1.IsOn = false;
					this.isbycheck = false;
				}
				if (this.isNotify)
				{
					this.mw.RebootNotify(1);
				}
				if (this.t2.IsOn && this.t3.IsOn && this.t4.IsOn && this.t5.IsOn && this.t6.IsOn)
				{
					this.isbycheck = true;
					this.t1.IsOn = true;
					this.isbycheck = false;
				}
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000DE94 File Offset: 0x0000C094
		
		private void t5_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.t5 = this.t5.IsOn;
				if (this.t5.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\InputPersonalization").SetValue("RestrictImplicitTextCollection", 0);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\InputPersonalization").SetValue("RestrictImplicitInkCollection", 0);
				}
				else
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\InputPersonalization").SetValue("RestrictImplicitTextCollection", 1);
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\InputPersonalization").SetValue("RestrictImplicitInkCollection", 1);
					this.isbycheck = true;
					this.t1.IsOn = false;
					this.isbycheck = false;
				}
				if (this.isNotify)
				{
					this.mw.RebootNotify(1);
				}
				if (this.t2.IsOn && this.t3.IsOn && this.t4.IsOn && this.t5.IsOn && this.t6.IsOn)
				{
					this.isbycheck = true;
					this.t1.IsOn = true;
					this.isbycheck = false;
				}
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000DFD8 File Offset: 0x0000C1D8
		
		private void t6_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.t6 = this.t6.IsOn;
				if (this.t6.IsOn)
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Speech").SetValue("AllowSpeechModelUpdate", 0);
				}
				else
				{
					Registry.LocalMachine.CreateSubKey("SOFTWARE\\Policies\\Microsoft\\Speech").SetValue("AllowSpeechModelUpdate", 1);
					this.isbycheck = true;
					this.t1.IsOn = false;
					this.isbycheck = false;
				}
				if (this.isNotify)
				{
					this.mw.RebootNotify(1);
				}
				if (this.t2.IsOn && this.t3.IsOn && this.t4.IsOn && this.t5.IsOn && this.t6.IsOn)
				{
					this.isbycheck = true;
					this.t1.IsOn = true;
					this.isbycheck = false;
				}
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000E0DC File Offset: 0x0000C2DC
		private void LoadLang()
		{
			string text = Settings.Default.lang ?? "en";
			Dictionary<string, Dictionary<string, string>> tel = MainWindow.Localization.LoadLocalization(text, "tel");
			Dictionary<string, Dictionary<string, string>> basel = MainWindow.Localization.LoadLocalization(text, "base");
			this.label.Text = tel["main"]["label"];
			this.t1.Header = tel["main"]["t1"];
			this.t2.Header = tel["main"]["t2"];
			this.t3.Header = tel["main"]["t3"];
			this.t4.Header = tel["main"]["t4"];
			this.t5.Header = tel["main"]["t5"];
			this.t6.Header = tel["main"]["t6"];
			this.t1.OffContent = basel["def"]["off"];
			this.t2.OffContent = basel["def"]["off"];
			this.t3.OffContent = basel["def"]["off"];
			this.t4.OffContent = basel["def"]["off"];
			this.t5.OffContent = basel["def"]["off"];
			this.t6.OffContent = basel["def"]["off"];
			this.t1.OnContent = basel["def"]["on"];
			this.t2.OnContent = basel["def"]["on"];
			this.t3.OnContent = basel["def"]["on"];
			this.t4.OnContent = basel["def"]["on"];
			this.t5.OnContent = basel["def"]["on"];
			this.t6.OnContent = basel["def"]["on"];
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000E374 File Offset: 0x0000C574
		private void checkReg()
		{
			ToggleSwitch toggleSwitch = this.t1;
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection");
			bool flag;
			if (registryKey == null)
			{
				flag = false;
			}
			else
			{
				object value = registryKey.GetValue("AllowTelemetry");
				flag = ((value != null) ? new bool?(value.Equals(0)) : null).GetValueOrDefault();
			}
			bool flag4;
			if (flag)
			{
				RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection");
				bool flag2;
				if (registryKey2 == null)
				{
					flag2 = false;
				}
				else
				{
					object value2 = registryKey2.GetValue("AllowTelemetry");
					flag2 = ((value2 != null) ? new bool?(value2.Equals(0)) : null).GetValueOrDefault();
				}
				if (flag2)
				{
					RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\DataCollection");
					bool flag3;
					if (registryKey3 == null)
					{
						flag3 = false;
					}
					else
					{
						object value3 = registryKey3.GetValue("MaxTelemetryAllowed");
						flag3 = ((value3 != null) ? new bool?(value3.Equals(0)) : null).GetValueOrDefault();
					}
					if (flag3)
					{
						RegistryKey registryKey4 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows NT\\CurrentVersion\\Software Protection Platform");
						if (registryKey4 == null)
						{
							flag4 = false;
							goto IL_0131;
						}
						object value4 = registryKey4.GetValue("NoGenTicket");
						flag4 = ((value4 != null) ? new bool?(value4.Equals(1)) : null).GetValueOrDefault();
						goto IL_0131;
					}
				}
			}
			flag4 = false;
			IL_0131:
			toggleSwitch.IsOn = flag4;
			ToggleSwitch toggleSwitch2 = this.t2;
			RegistryKey registryKey5 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\CapabilityAccessManager\\ConsentStore\\appDiagnostics");
			string text;
			if (registryKey5 == null)
			{
				text = null;
			}
			else
			{
				object value5 = registryKey5.GetValue("Value");
				text = ((value5 != null) ? value5.ToString() : null);
			}
			toggleSwitch2.IsOn = text == "Deny";
			ToggleSwitch toggleSwitch3 = this.t3;
			RegistryKey registryKey6 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System");
			bool flag5;
			if (registryKey6 == null)
			{
				flag5 = false;
			}
			else
			{
				object value6 = registryKey6.GetValue("UploadUserActivities");
				flag5 = ((value6 != null) ? new bool?(value6.Equals(0)) : null).GetValueOrDefault();
			}
			bool flag6;
			if (!flag5)
			{
				RegistryKey registryKey7 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\System");
				if (registryKey7 == null)
				{
					flag6 = false;
				}
				else
				{
					object value7 = registryKey7.GetValue("PublishUserActivities");
					flag6 = ((value7 != null) ? new bool?(value7.Equals(0)) : null).GetValueOrDefault();
				}
			}
			else
			{
				flag6 = true;
			}
			toggleSwitch3.IsOn = flag6;
			ToggleSwitch toggleSwitch4 = this.t4;
			RegistryKey registryKey8 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows\\WDI\\{9c5a40da-b965-4fc3-8781-88dd50a6299d}");
			bool flag7;
			if (registryKey8 == null)
			{
				flag7 = false;
			}
			else
			{
				object value8 = registryKey8.GetValue("ScenarioExecutionEnabled");
				flag7 = ((value8 != null) ? new bool?(value8.Equals(0)) : null).GetValueOrDefault();
			}
			bool flag8;
			if (flag7)
			{
				RegistryKey registryKey9 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\DeviceHealthAttestationService");
				if (registryKey9 == null)
				{
					flag8 = false;
				}
				else
				{
					object value9 = registryKey9.GetValue("EnableDeviceHealthAttestationService");
					flag8 = ((value9 != null) ? new bool?(value9.Equals(0)) : null).GetValueOrDefault();
				}
			}
			else
			{
				flag8 = false;
			}
			toggleSwitch4.IsOn = flag8;
			ToggleSwitch toggleSwitch5 = this.t5;
			RegistryKey registryKey10 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\InputPersonalization");
			bool flag9;
			if (registryKey10 == null)
			{
				flag9 = false;
			}
			else
			{
				object value10 = registryKey10.GetValue("RestrictImplicitTextCollection");
				flag9 = ((value10 != null) ? new bool?(value10.Equals(0)) : null).GetValueOrDefault();
			}
			bool flag10;
			if (!flag9)
			{
				RegistryKey registryKey11 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\InputPersonalization");
				if (registryKey11 == null)
				{
					flag10 = false;
				}
				else
				{
					object value11 = registryKey11.GetValue("RestrictImplicitInkCollection");
					flag10 = ((value11 != null) ? new bool?(value11.Equals(0)) : null).GetValueOrDefault();
				}
			}
			else
			{
				flag10 = true;
			}
			toggleSwitch5.IsOn = flag10;
			ToggleSwitch toggleSwitch6 = this.t6;
			RegistryKey registryKey12 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Speech");
			bool flag11;
			if (registryKey12 == null)
			{
				flag11 = false;
			}
			else
			{
				object value12 = registryKey12.GetValue("AllowSpeechModelUpdate");
				flag11 = ((value12 != null) ? new bool?(value12.Equals(0)) : null).GetValueOrDefault();
			}
			toggleSwitch6.IsOn = flag11;
			if (this.t1.IsOn)
			{
				this.t2.IsOn = true;
				this.t3.IsOn = true;
				this.t4.IsOn = true;
				this.t5.IsOn = true;
				this.t6.IsOn = true;
			}
		}

		// Token: 0x04000114 RID: 276
		private bool isLoaded;

		// Token: 0x04000115 RID: 277
		private bool isNotify = true;

		// Token: 0x04000116 RID: 278
		private bool isbycheck;

		// Token: 0x04000117 RID: 279
		
		private MainWindow mw = (MainWindow)Application.Current.MainWindow;
	}
}

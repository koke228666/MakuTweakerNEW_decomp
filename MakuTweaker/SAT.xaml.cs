using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using MakuTweakerNew.Properties;
using MicaWPF.Controls;
using ModernWpf.Controls;

namespace MakuTweakerNew
{
	// Token: 0x0200000D RID: 13
	public partial class SAT : global::System.Windows.Controls.Page
	{
		// Token: 0x0600009D RID: 157 RVA: 0x0000A278 File Offset: 0x00008478
		public SAT()
		{
			this.InitializeComponent();
			this.LoadLang();
			this.satstart.IsOn = Settings.Default.satstart;
			Dictionary<string, Dictionary<string, string>> satl = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "sat");
			int number;
			int.TryParse(this.mins.Text, out number);
			this.hours.Text = satl["main"]["minho"] + Math.Round((double)number / 60.0, 2).ToString();
			this.isLoaded = true;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000A323 File Offset: 0x00008523
		
		private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
            e.Handled = !e.Text.All(char.IsDigit);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000A354 File Offset: 0x00008554
		
		private void time_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
			this.mins.Text = Math.Round(this.time.Value * 5.0).ToString();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000A390 File Offset: 0x00008590
		
		private void mins_TextChanged(object sender, TextChangedEventArgs e)
		{
			Dictionary<string, Dictionary<string, string>> satl = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "sat");
			int number;
			int.TryParse(this.mins.Text, out number);
			this.hours.Text = satl["main"]["minho"] + Math.Round((double)number / 60.0, 2).ToString();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000A40D File Offset: 0x0000860D
		
		private void mins_GotFocus(object sender, RoutedEventArgs e)
		{
			this.mins.Dispatcher.InvokeAsync(delegate
			{
				this.mins.SelectAll();
			}, DispatcherPriority.Input);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000A42D File Offset: 0x0000862D
		
		private void satstart_Toggled(object sender, RoutedEventArgs e)
		{
			if (this.isLoaded)
			{
				Settings.Default.satstart = this.satstart.IsOn;
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000A44C File Offset: 0x0000864C
		
		private void tenM_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 600");
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000A45E File Offset: 0x0000865E
		
		private void threeM_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 1800");
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000A470 File Offset: 0x00008670
		
		private void oneH_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 3600");
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000A482 File Offset: 0x00008682
		
		private void twoH_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 7200");
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000A494 File Offset: 0x00008694
		
		private void fourH_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 14400");
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000A4A6 File Offset: 0x000086A6
		
		private void sixH_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t 21600");
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000A4B8 File Offset: 0x000086B8
		
		private void shut_Click(object sender, RoutedEventArgs e)
		{
			double a = Convert.ToDouble(this.mins.Text);
			double b = Convert.ToDouble(60);
			Process.Start("C:\\Windows\\System32\\shutdown.exe", " -s -t " + Convert.ToString(a * b));
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000A4FB File Offset: 0x000086FB
		
		private void cancel_Click(object sender, RoutedEventArgs e)
		{
			Process.Start("C:\\Windows\\System32\\shutdown.exe", " -a");
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000A510 File Offset: 0x00008710
		private void LoadLang()
		{
			Dictionary<string, Dictionary<string, string>> satl = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "sat");
			this.label.Text = satl["main"]["label"];
			this.sat.Text = satl["main"]["info"];
			this.hours.Text = satl["main"]["minho"];
			this.os.Text = satl["main"]["os"];
			this.oned.Text = satl["main"]["oned"];
			this.tenM.Content = satl["main"]["tenM"];
			this.threeM.Content = satl["main"]["threeM"];
			this.oneH.Content = satl["main"]["oneH"];
			this.twoH.Content = satl["main"]["twoH"];
			this.fourH.Content = satl["main"]["fourH"];
			this.sixH.Content = satl["main"]["sixH"];
			this.shut.Content = satl["main"]["b1"];
			this.cancel.Content = satl["main"]["b2"];
			this.satstart.OnContent = satl["main"]["set"];
			this.satstart.OffContent = satl["main"]["set"];
		}

		// Token: 0x040000C9 RID: 201
		private bool isLoaded;
	}
}

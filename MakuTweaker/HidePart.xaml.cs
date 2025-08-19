using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using MakuTweakerNew.Properties;
using ModernWpf.Controls;

namespace MakuTweakerNew
{
	// Token: 0x02000007 RID: 7
	public partial class HidePart : ContentDialog
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00005F98 File Offset: 0x00004198
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00005FA0 File Offset: 0x000041A0
		
		public TaskCompletionSource<decimal> TaskCompletionSource
		{
			
			get;
			
			private set;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00005FAC File Offset: 0x000041AC
		public HidePart()
		{
			this.InitializeComponent();
			Dictionary<string, Dictionary<string, string>> expl = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "expl");
			Run run = new Run
			{
				Text = expl["status"]["hdInfo1"],
				FontSize = 18.0,
				FontFamily = new FontFamily("Segoe UI Semilight")
			};
			Run run2 = new Run
			{
				Text = expl["status"]["hdInfo2"],
				FontSize = 18.0,
				FontFamily = new FontFamily("Segoe UI Semibold")
			};
			base.CloseButtonText = expl["status"]["hide"];
			base.PrimaryButtonText = expl["status"]["cc"];
			this.textBlock.Inlines.Add(run);
			this.textBlock.Inlines.Add(new LineBreak());
			this.textBlock.Inlines.Add(run2);
			this.textBlock.TextAlignment = TextAlignment.Left;
			this.textBlock.MaxWidth = 500.0;
			this.TaskCompletionSource = new TaskCompletionSource<decimal>();
			if (string.IsNullOrEmpty(Settings.Default.hiddenDrives))
			{
				return;
			}
			foreach (object obj in this.checkboxpanel.Children)
			{
				CheckBox checkBox = obj as CheckBox;
				if (checkBox != null)
				{
					if (Settings.Default.hiddenDrives.Contains(checkBox.Content.ToString()))
					{
						checkBox.IsChecked = new bool?(true);
					}
					else
					{
						checkBox.IsChecked = new bool?(false);
					}
				}
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00006198 File Offset: 0x00004398
		
		private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000619A File Offset: 0x0000439A
		private void CloseDialog(decimal result)
		{
			this.TaskCompletionSource.SetResult(result);
			base.Hide();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000061AE File Offset: 0x000043AE
		
		private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
		{
			this.CloseDialog(-1m);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000061BC File Offset: 0x000043BC
		
		private void ContentDialog_CloseButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
		{
			decimal i = 0m;
			if (this.a.IsChecked.GetValueOrDefault())
			{
				i += 1m;
			}
			if (this.d.IsChecked.GetValueOrDefault())
			{
				i += 8m;
			}
			if (this.e.IsChecked.GetValueOrDefault())
			{
				i += 16m;
			}
			if (this.f.IsChecked.GetValueOrDefault())
			{
				i += 32m;
			}
			if (this.g.IsChecked.GetValueOrDefault())
			{
				i += 64m;
			}
			if (this.h.IsChecked.GetValueOrDefault())
			{
				i += 128m;
			}
			if (this.i.IsChecked.GetValueOrDefault())
			{
				i += 256m;
			}
			if (this.j.IsChecked.GetValueOrDefault())
			{
				i += 512m;
			}
			if (this.k.IsChecked.GetValueOrDefault())
			{
				i += 1024m;
			}
			if (this.l.IsChecked.GetValueOrDefault())
			{
				i += 2048m;
			}
			if (this.m.IsChecked.GetValueOrDefault())
			{
				i += 4096m;
			}
			if (this.n.IsChecked.GetValueOrDefault())
			{
				i += 8192m;
			}
			if (this.o.IsChecked.GetValueOrDefault())
			{
				i += 16384m;
			}
			if (this.p.IsChecked.GetValueOrDefault())
			{
				i += 32768m;
			}
			if (this.q.IsChecked.GetValueOrDefault())
			{
				i += 65536m;
			}
			if (this.r.IsChecked.GetValueOrDefault())
			{
				i += 131072m;
			}
			if (this.s.IsChecked.GetValueOrDefault())
			{
				i += 262144m;
			}
			if (this.t.IsChecked.GetValueOrDefault())
			{
				i += 524288m;
			}
			if (this.u.IsChecked.GetValueOrDefault())
			{
				i += 1048576m;
			}
			if (this.v.IsChecked.GetValueOrDefault())
			{
				i += 2097152m;
			}
			if (this.w.IsChecked.GetValueOrDefault())
			{
				i += 4194304m;
			}
			if (this.x.IsChecked.GetValueOrDefault())
			{
				i += 8388608m;
			}
			if (this.y.IsChecked.GetValueOrDefault())
			{
				i += 16777216m;
			}
			if (this.z.IsChecked.GetValueOrDefault())
			{
				i += 33554432m;
			}
			StringBuilder drives = new StringBuilder();
			foreach (object obj in this.checkboxpanel.Children)
			{
				CheckBox checkBox = obj as CheckBox;
				if (checkBox != null && checkBox.IsChecked.GetValueOrDefault())
				{
					drives.Append(checkBox.Content.ToString());
				}
			}
			Settings.Default.hiddenDrives = drives.ToString();
			this.CloseDialog(i);
		}
	}
}

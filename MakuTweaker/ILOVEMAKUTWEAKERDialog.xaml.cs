using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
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
	// Token: 0x02000008 RID: 8
	
	
	public partial class ILOVEMAKUTWEAKERDialog : ContentDialog
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00006833 File Offset: 0x00004A33
		// (set) Token: 0x06000053 RID: 83 RVA: 0x0000683B File Offset: 0x00004A3B
		public TaskCompletionSource<int> TaskCompletionSource { get; private set; }

		// Token: 0x06000054 RID: 84 RVA: 0x00006844 File Offset: 0x00004A44
		public ILOVEMAKUTWEAKERDialog(string app)
		{
			this.InitializeComponent();
			Dictionary<string, Dictionary<string, string>> uwp = MainWindow.Localization.LoadLocalization(Settings.Default.lang ?? "en", "uwp");
			Run run4 = new Run();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler.AppendFormatted(uwp["main"]["suredialogT1"]);
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendFormatted(app);
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendFormatted(uwp["main"]["suredialogT2"]);
			defaultInterpolatedStringHandler.AppendLiteral("\n");
			run4.Text = defaultInterpolatedStringHandler.ToStringAndClear();
			run4.FontSize = 14.0;
			run4.FontFamily = new FontFamily("Segoe UI");
			Run run = run4;
			Run run2 = new Run
			{
				Text = uwp["main"]["suredialogT3"] + "\n",
				FontSize = 14.0,
				FontFamily = new FontFamily("Segoe UI")
			};
			Run run3 = new Run
			{
				Text = (uwp["main"]["suredialogT4"] ?? ""),
				FontSize = 18.0,
				FontFamily = new FontFamily("Segoe UI Semibold")
			};
			base.CloseButtonText = uwp["main"]["suredialogNS"];
			this.textBlock.Inlines.Add(run);
			this.textBlock.Inlines.Add(new LineBreak());
			this.textBlock.Inlines.Add(run2);
			this.textBlock.Inlines.Add(new LineBreak());
			this.textBlock.Inlines.Add(run3);
			this.textBlock.TextAlignment = TextAlignment.Left;
			this.TaskCompletionSource = new TaskCompletionSource<int>();
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00006A3C File Offset: 0x00004C3C
		private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			if (this.ILOVEMAKUTWEAKER.Text == "ILOVEMAKUTWEAKER")
			{
				base.PrimaryButtonText = "OK";
				return;
			}
			base.PrimaryButtonText = string.Empty;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00006A6C File Offset: 0x00004C6C
		private void CloseDialog(int result)
		{
			this.TaskCompletionSource.SetResult(result);
			base.Hide();
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00006A80 File Offset: 0x00004C80
		private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
		{
			this.CloseDialog(1);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00006A89 File Offset: 0x00004C89
		private void ContentDialog_CloseButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
		{
			this.CloseDialog(0);
		}
	}
}

// =============================================================================
// Form1.cs —— uninstall.exe 的卸载流程入口窗体（后台隐形）
//
// 作为应用主窗体。加载时按日期派生一套卸载用文件名/路径，注入到
// RepositoryIssuer 的公有静态字段，随后自动检测卸载密码是否存在：
// 有则弹 Form2 走密码校验卸载，无密码则直接调用 CloneVisitor 卸载，
// 卸载完成后结束进程。窗体自身隐形（无边框、最小化、不在任务栏）。
// =============================================================================

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using uninstall.Internal;

namespace WindowsApplication1;

/// <summary>
/// 卸载流程入口窗体：负责准备卸载路径并决定是否进入 Form2 密码校验。
/// </summary>
[DesignerGenerated]
public class Form1 : Form
{
	private IContainer _Helper;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer2")]
	private System.Windows.Forms.Timer _Observer;

	// Timer2 属性 setter 同步挂载 ForgotVisitor（Tick）事件。
	internal virtual System.Windows.Forms.Timer Timer2
	{
		[CompilerGenerated]
		get
		{
			return _Observer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ForgotVisitor;
			System.Windows.Forms.Timer timer = _Observer;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_Observer = value;
			timer = _Observer;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	/// <summary>构造：挂载 Load 事件并初始化设计器控件。</summary>
	public Form1()
	{
		base.Load += WriteVisitor;
		ListVisitor();
	}

	/// <summary>
	/// Load 事件处理（核心初始化）：按当前日期派生随机卸载文件名/路径，
	/// 写入 RepositoryIssuer 静态字段；依据是否存在卸载密码（HKCU\Software\n）
	/// 决定直接卸载还是弹 Form2 密码校验。副作用：可能结束进程。
	/// </summary>
	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void WriteVisitor(object sender, EventArgs e)
	{
		// 以“月*日”为随机种子计算一组数值，用于派生卸载文件名。
		int num5 = DateAndTime.Month(DateAndTime.Now) * DateAndTime.Day(DateAndTime.Now);
		int num6 = num5 % 7;
		int num7 = num5 % 9;
		int num8 = num5 % 5;
		int num9 = num5 % 3;
		// 依据奇偶选择两组字符组合方式之一：由余数拼接 4 个英文字母作为窗体名
		// （形如 "abec"/"abbc"，均落在 a~i 区间，可用作进程名/文件名）。
		base.Name = ((num5 % 2 != 0)
			? (Conversions.ToString(Strings.Chr(97 + num7)) + Conversions.ToString(Strings.Chr(98 + num6)) + Conversions.ToString(Strings.Chr(101 + num9)) + Conversions.ToString(Strings.Chr(99 + num8)))
			: (Conversions.ToString(Strings.Chr(97 + num6)) + Conversions.ToString(Strings.Chr(98 + num7)) + Conversions.ToString(Strings.Chr(101 + num8)) + Conversions.ToString(Strings.Chr(99 + num9))));
		// 派生进程名（随机名）注入卸载核心，随后用于查杀；再派生可执行文件名。
		RepositoryIssuer._QueueIssuer = base.Name;
		RepositoryIssuer._RegIssuer = base.Name + ".exe";
		// 用该随机乘积作为随机数种子，生成 1~300001 之间的随机数，
		// 逐位取十进制位并映射到字母（105 + 位值 → 'j'..'s'）得 5 位字母名。
		VBMath.Randomize(num5);
		long num10 = (long)Math.Round((double)VBMath.Rnd() * 100000.0 * 3.0 + 1.0);
		string text = "";
		for (int i = 0; i < 5; i++)
		{
			text = Conversions.ToString(Strings.Chr((int)(num10 % 10L) + 105)) + text;
			num10 /= 10L;
		}
		// 覆盖为基于随机数的 5 位字母进程名 / 可执行名，并派生卸载副本所在路径：
		// C:\Program Files (x86)\<第2~5字符>。
		RepositoryIssuer._QueueIssuer = text;
		RepositoryIssuer._RegIssuer = text + ".exe";
		RepositoryIssuer._MapIssuer = "C:\\Program Files (x86)\\" + Strings.Mid(text, 2, 4);
		// 显示本窗体（隐形为主，此处 Show 保证加载流程正常）。
		Show();
		// 读取卸载密码哈希：HKCU\Software\n（空串表示未设密码）。
		string left = Conversions.ToString(RepositoryIssuer.AwakeVisitor(Registry.CurrentUser, "Software", "n", ""));
		if (Operators.CompareString(left, "", TextCompare: false) != 0)
		{
			// 密码存在：弹出 Form2（卸载密码窗体）并启动 1 秒定时器
			// （校验通过后由 Form2 调 CloneVisitor 完成卸载）。
			Account.InvokeVisitor.Form2.Show();
			Timer2.Enabled = true;
			return;
		}
		// 未设密码：直接执行整套卸载逻辑，完成后等待 7 秒再退出进程。
		RepositoryIssuer.CloneVisitor();
		Thread.Sleep(7000);
		ProjectData.EndApp();
	}

	/// <summary>
	/// 定时器 Tick：若 Form2（卸载密码窗体）不可见则重新显示，确保其始终在前台。
	/// </summary>
	private void ForgotVisitor(object sender, EventArgs e)
	{
		if (!Account.InvokeVisitor.Form2.Visible)
		{
			Account.InvokeVisitor.Form2.Show();
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && _Helper != null)
			{
				_Helper.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	/// <summary>设计器样板：初始化 Timer2 并配置窗体外观（隐形、最小化、无边框）。</summary>
	[DebuggerStepThrough]
	private void ListVisitor()
	{
		_Helper = new Container();
		Timer2 = new System.Windows.Forms.Timer(_Helper);
		SuspendLayout();
		Timer2.Interval = 1000;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(385, 224);
		base.ControlBox = false;
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "Form1";
		base.ShowInTaskbar = false;
		Text = "卸载";
		base.WindowState = FormWindowState.Minimized;
		ResumeLayout(performLayout: false);
	}
}

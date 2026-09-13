using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using przs.Internal;

// =============================================================================
// Form4 —— 惩罚窗（未启用的隐藏功能）
//
// 全屏最大化、无边框、蓝底、TopMost、不进任务栏的"锁机"窗体，行为：
//   1. 每秒定时器（Timer_frm4）通过 user32!ClipCursor 把鼠标光标锁死在
//      屏幕顶部 (0,0)-(800,100) 的 800x100 矩形内，并持续保持置顶；
//   2. 锁定累计 5 秒后 kernel32!Beep(2000Hz, 500ms) 蜂鸣报警；
//   3. FormClosing 时若静态开关 Val.tests 为 true 则禁止关闭（e.Cancel），
//      否则允许关闭并把光标恢复到全屏范围。
// 注意：当前工程内无任何代码实际 Show 本窗体（仅 Visitor 窗体工厂保留
// 访问器），应为原程序开发期遗留的惩罚/测试功能。
// =============================================================================
[DesignerGenerated]
public class Form4 : Form
{
	// Win32 RECT：ClipCursor 使用的光标限制矩形（左/上/右/下）。
	public struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	// 设计器组件容器（承载 Timer 等控件的生命周期）。
	private IContainer product;

	// 惩罚提示大字 Label（shuoming）的后备字段（原程序未赋值，留空）。
	[CompilerGenerated]
	[AccessedThroughProperty("shuoming")]
	private Label service;

	// 每秒触发的锁定定时器（Timer_frm4）的后备字段。
	[AccessedThroughProperty("Timer_frm4")]
	[CompilerGenerated]
	private Timer _Reader;

	// 副标题 Label（Label2，暗红色小字）的后备字段（原程序未赋值，留空）。
	[CompilerGenerated]
	[AccessedThroughProperty("Label2")]
	private Label m_Manager;

	// 光标锁定持续的秒数计数（每秒 +1，>=5 后开始蜂鸣）。
	private int _Authentication;

	// 惩罚提示大字（红色 26.25pt 宋体，未赋值留空）。
	internal virtual Label shuoming
	{
		[CompilerGenerated]
		get
		{
			return service;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			service = value;
		}
	}

	// 1 秒间隔定时器：Tick 挂接 CloneCandidate（锁光标 + 计数蜂鸣）。
	internal virtual Timer Timer_frm4
	{
		[CompilerGenerated]
		get
		{
			return _Reader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CloneCandidate;
			Timer timer = _Reader;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_Reader = value;
			timer = _Reader;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	// 副标题（暗红色 10.5pt 宋体，未赋值留空）。
	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return m_Manager;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_Manager = value;
		}
	}

	// 构造函数：挂接 Load/FormClosing 事件并装配 UI。
	public Form4()
	{
		base.Load += ResetCandidate;
		base.FormClosing += PushCandidate;
		ListCandidate();
	}

	// 标准Dispose模式：释放设计器组件容器。
	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && product != null)
			{
				product.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	// UI 装配（等价 Designer generated code / InitializeComponent）：
	// 1 秒定时器 + 2 个留空 Label，蓝底无边框最大化置顶窗体。
	[DebuggerStepThrough]
	private void ListCandidate()
	{
		product = new Container();
		shuoming = new Label();
		Timer_frm4 = new Timer(product);
		Label2 = new Label();
		SuspendLayout();
		shuoming.AutoSize = true;
		shuoming.Font = new Font("宋体", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming.ForeColor = Color.Red;
		shuoming.Location = new Point(95, 186);
		shuoming.Name = "shuoming";
		shuoming.Size = new Size(33, 35);
		shuoming.TabIndex = 12;
		shuoming.Text = " ";
		Timer_frm4.Interval = 1000;
		Label2.AutoSize = true;
		Label2.Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label2.ForeColor = Color.DarkRed;
		Label2.Location = new Point(26, 83);
		Label2.Name = "Label2";
		Label2.Size = new Size(0, 14);
		Label2.TabIndex = 16;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = SystemColors.Highlight;
		base.ClientSize = new Size(1023, 686);
		base.Controls.Add(Label2);
		base.Controls.Add(shuoming);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "Form4";
		base.ShowInTaskbar = false;
		Text = "Form4";
		base.TopMost = true;
		base.WindowState = FormWindowState.Maximized;
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	// user32!ClipCursor：把鼠标光标限制在指定矩形内（惩罚核心 P/Invoke）。
	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int ClipCursor(RECT lpRect);

	// kernel32!Beep：蜂鸣报警（2000Hz / 500ms）。
	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long Beep(long dwFreq, long dwDuration);

	// 定时器 Tick：保持置顶 + 把光标锁死在屏幕顶部 800x100 矩形；
	// 锁定累计满 5 秒后每秒蜂鸣一次（2kHz / 500ms）。
	private void CloneCandidate(object sender, EventArgs e)
	{
		base.TopMost = true;
		RECT lpRect = default(RECT);
		lpRect.Left = 0;
		lpRect.Top = 0;
		lpRect.Right = 800;
		lpRect.Bottom = 100;
		ClipCursor(lpRect);
		checked
		{
			_Authentication++;
			if (_Authentication >= 5)
			{
				Beep(2000L, 500L);
			}
		}
	}

	// 窗体 Load：启动锁定定时器。
	private void ResetCandidate(object sender, EventArgs e)
	{
		Timer_frm4.Enabled = true;
	}

	// 窗体关闭拦截：Val.tests 为 true（惩罚生效中）时禁止关闭；
	// 否则放行，并把光标限制矩形恢复为整个主屏（解除锁定）。
	private void PushCandidate(object sender, FormClosingEventArgs e)
	{
		if (!Val.tests)
		{
			e.Cancel = false;
			RECT lpRect = default(RECT);
			lpRect.Left = 0;
			lpRect.Top = 0;
			lpRect.Right = Screen.PrimaryScreen.Bounds.Width;
			lpRect.Bottom = Screen.PrimaryScreen.Bounds.Height;
			ClipCursor(lpRect);
		}
		else
		{
			e.Cancel = true;
		}
	}
}

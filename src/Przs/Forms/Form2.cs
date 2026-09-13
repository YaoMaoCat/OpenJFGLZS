// ============================================================================
// Form2.cs —— 退出校验/强制锁屏窗体（przs.exe 学生端组件）
//
// 全屏置顶的"退出小助手密码"对话框：用户不可关闭、鼠标被限制在输框区域，
// 密码正确则退出整个学生端（杀守护进程并结束自身），错误则提示重输。
// 双击高亮提示区显示"忘记密码"提示并转交 yz.exe 校验程序处理。
// ============================================================================
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using przs.Internal;

/// <summary>
/// 全屏锁屏窗体：覆盖桌面等待输入退出密码。
/// 由 Form1.Timer2(1s) 兜底拉起（锁屏被关则自动重开）。
/// </summary>
[DesignerGenerated]
public class Form2 : Form
{
	/// <summary>鼠标夹紧矩形（ClipCursor 入参）。</summary>
	public struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private IContainer _Property;

	[CompilerGenerated]
	[AccessedThroughProperty("shuoming")]
	// 大号红色说明文字 label（居中提示）。
	private Label advisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Button2")]
	// "重启电脑"按钮。
	private Button m_Filter;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	// "退出小助手密码："提示文字。
	private Label m_Proxy;

	[CompilerGenerated]
	[AccessedThroughProperty("Button1")]
	// "确 定"按钮。
	private Button _Server;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer_frm2")]
	// 每秒 tick 一次：持续夹紧鼠标并计数提示音。
	private System.Windows.Forms.Timer _Predicate;

	[CompilerGenerated]
	[AccessedThroughProperty("Label_pd")]
	// 高亮蓝底的忘记密码提示区（双击触发）。
	private Label _Registry;

	[AccessedThroughProperty("shuoming2")]
	[CompilerGenerated]
	// 大号红色辅助说明文字。
	private Label m_Parser;

	// 鼠标夹紧 tick 累计次数（>=5 开始响提示音）。
	private int m_Value;

	internal virtual Label shuoming
	{
		[CompilerGenerated]
		get
		{
			return advisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			advisor = value;
		}
	}

	internal virtual Button Button2
	{
		[CompilerGenerated]
		get
		{
			return m_Filter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ForgotCandidate;
			Button button = m_Filter;
			if (button != null)
			{
				button.Click -= value2;
			}
			m_Filter = value;
			button = m_Filter;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("Label2")]
	internal virtual Label Label2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return m_Proxy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_Proxy = value;
		}
	}

	[field: AccessedThroughProperty("TextBox1")]
	internal virtual TextBox TextBox1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return _Server;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = AwakeCandidate;
			Button button = _Server;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Server = value;
			button = _Server;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_frm2
	{
		[CompilerGenerated]
		get
		{
			return _Predicate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = PrepareCandidate;
			System.Windows.Forms.Timer timer = _Predicate;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_Predicate = value;
			timer = _Predicate;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual Label Label_pd
	{
		[CompilerGenerated]
		get
		{
			return _Registry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CompareCandidate;
			Label label = _Registry;
			if (label != null)
			{
				label.DoubleClick -= value2;
			}
			_Registry = value;
			label = _Registry;
			if (label != null)
			{
				label.DoubleClick += value2;
			}
		}
	}

	internal virtual Label shuoming2
	{
		[CompilerGenerated]
		get
		{
			return m_Parser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_Parser = value;
		}
	}

	[field: AccessedThroughProperty("shuoming3")]
	internal virtual Label shuoming3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	/// <summary>构造：绑定关闭拦截与 Load，初始化组件。</summary>
	public Form2()
	{
		// 禁止用户用 Alt+F4 等途径关闭本窗。
		base.FormClosing += InterruptCandidate;
		base.Load += SetCandidate;
		ValidateCandidate();
	}

	[DebuggerNonUserCode]
	/// <summary>设计器自动生成的释放逻辑。</summary>
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && _Property != null)
			{
				_Property.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[DebuggerStepThrough]
	private void ValidateCandidate()
	{
		_Property = new Container();
		shuoming = new Label();
		Button2 = new Button();
		Label2 = new Label();
		Label1 = new Label();
		TextBox1 = new TextBox();
		Button1 = new Button();
		Timer_frm2 = new System.Windows.Forms.Timer(_Property);
		Label_pd = new Label();
		shuoming2 = new Label();
		shuoming3 = new Label();
		SuspendLayout();
		shuoming.AutoSize = true;
		shuoming.Font = new Font("宋体", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming.ForeColor = Color.Red;
		shuoming.Location = new Point(160, 221);
		shuoming.Name = "shuoming";
		shuoming.Size = new Size(33, 35);
		shuoming.TabIndex = 11;
		shuoming.Text = " ";
		Button2.Location = new Point(382, 20);
		Button2.Name = "Button2";
		Button2.Size = new Size(82, 28);
		Button2.TabIndex = 10;
		Button2.Text = "重启电脑";
		Button2.UseVisualStyleBackColor = true;
		Label2.AutoSize = true;
		Label2.Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label2.ForeColor = Color.DarkRed;
		Label2.Location = new Point(27, 68);
		Label2.Name = "Label2";
		Label2.Size = new Size(0, 14);
		Label2.TabIndex = 9;
		Label1.AutoSize = true;
		Label1.Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label1.ForeColor = Color.White;
		Label1.Location = new Point(54, 26);
		Label1.Name = "Label1";
		Label1.Size = new Size(119, 14);
		Label1.TabIndex = 8;
		Label1.Text = "退出小助手密码：";
		TextBox1.Location = new Point(189, 22);
		TextBox1.Name = "TextBox1";
		TextBox1.PasswordChar = '*';
		TextBox1.Size = new Size(104, 21);
		TextBox1.TabIndex = 7;
		Button1.Location = new Point(304, 19);
		Button1.Name = "Button1";
		Button1.Size = new Size(54, 27);
		Button1.TabIndex = 6;
		Button1.Text = "确 定";
		Button1.UseVisualStyleBackColor = true;
		Timer_frm2.Interval = 1000;
		Label_pd.AutoSize = true;
		Label_pd.BackColor = SystemColors.Highlight;
		Label_pd.Font = new Font("宋体", 24f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label_pd.Location = new Point(470, 19);
		Label_pd.Name = "Label_pd";
		Label_pd.Size = new Size(95, 33);
		Label_pd.TabIndex = 12;
		Label_pd.Text = "     ";
		shuoming2.AutoSize = true;
		shuoming2.Font = new Font("宋体", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming2.ForeColor = Color.Red;
		shuoming2.Location = new Point(160, 301);
		shuoming2.Name = "shuoming2";
		shuoming2.Size = new Size(33, 35);
		shuoming2.TabIndex = 18;
		shuoming2.Text = " ";
		shuoming3.AutoSize = true;
		shuoming3.Location = new Point(173, 431);
		shuoming3.Name = "shuoming3";
		shuoming3.Size = new Size(0, 12);
		shuoming3.TabIndex = 22;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = SystemColors.Highlight;
		base.ClientSize = new Size(918, 727);
		base.Controls.Add(shuoming3);
		base.Controls.Add(shuoming2);
		base.Controls.Add(Label_pd);
		base.Controls.Add(shuoming);
		base.Controls.Add(Button2);
		base.Controls.Add(Label2);
		base.Controls.Add(Label1);
		base.Controls.Add(TextBox1);
		base.Controls.Add(Button1);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "Form2";
		base.ShowInTaskbar = false;
		Text = "Form2";
		base.TopMost = true;
		base.WindowState = FormWindowState.Maximized;
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int ClipCursor(RECT lpRect);

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long Beep(long dwFreq, long dwDuration);

	// “确 定”按钮：校验密码（SHA256(输入+盐) 对比 HKCU\Software\n），
	// 正确则进入解锁清理流程（IncludeCandidate，随后退出程序）。
	private void AwakeCandidate(object sender, EventArgs e)
	{
		// 输入不足 6 位：提示重输并清空。
		if (Strings.Len(TextBox1.Text) < 6)
		{
			Label2.Text = "密码应该是6位以上的字母或数字，请重新输入！";
			TextBox1.Text = "";
			return;
		}
		// 计算 SHA256(输入)（Val.PrintCandidate），与 HKCU\Software\n 基准哈希比对。
		string left = Val.PrintCandidate(Strings.Trim(TextBox1.Text));
		string right = Conversions.ToString(Val.NewCandidate(Registry.CurrentUser, "Software", "n", ""));
		if (Operators.CompareString(left, right, TextCompare: false) != 0)
		{
			// 比对失败：提示密码不正确并清空输入。
			Label2.Text = "密码不正确，请重新输入！";
			TextBox1.Text = "";
			return;
		}
		// 密码正确：清提示、禁用按钮并进入解锁清理流程。
		Label2.Text = "";
		Button1.Enabled = false;
		IncludeCandidate();
	}

	// 定时器 Tick（每秒）：保持置顶 + 把光标锁死在屏幕顶部 (0,0)-(500,100)
	// 矩形内；锁定秒数（m_Value）累计满 5 后每秒蜂鸣一次（2kHz/500ms）。
	private void PrepareCandidate(object sender, EventArgs e)
	{
		base.TopMost = true;
		RECT lpRect = default(RECT);
		lpRect.Left = 0;
		lpRect.Top = 0;
		lpRect.Right = 500;
		lpRect.Bottom = 100;
		ClipCursor(lpRect);
		checked
		{
			m_Value++;
			if (m_Value >= 5)
			{
				Beep(2000L, 500L);
			}
		}
	}

	// Label_pd 双击回调（隐藏维护入口）：把输入框内容写入 HKCU\Software\dtmm，
	// 写入 czmm=SHA256("111111"+盐) 作为默认备用口令，随后启动安装目录下的 yz.exe。
	// 原方法带 On Error Resume Next：单步失败跳过该步继续，故逐语句容错。
	private void CompareCandidate(object sender, EventArgs e)
	{
		void RunQuietly(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}
		Label2.Text = "ngfxd568bdh158" + Conversions.ToString(pc_num()) + "8bsdg45ybfdhg";
		// dtmm = 输入框内容；czmm = 默认口令 "111111" 的哈希。
		RunQuietly(() => Val.CalculateCandidate(Registry.CurrentUser, "Software", "dtmm", TextBox1.Text));
		RunQuietly(() => Val.CalculateCandidate(Registry.CurrentUser, "Software", "czmm", Val.PrintCandidate("111111")));
		// 启动主程序目录下的 yz.exe（原为 VB 后期绑定调用，exe 缺失则跳过）。
		RunQuietly(() => Process.Start(Val._Algo + "\\yz.exe"));
	}

	// 密码正确后的解锁清理流程（由 AwakeCandidate 调用，随后退出程序）：
	//   1. 每 500ms 轮询并 Kill jfglzsn 主监控进程，直到一个不剩；
	//   2. 恢复 CMD 可用（DisableCMD=0）；
	//   3. net stop zmserv 停守护服务，等 3 秒后 Kill 残余 zmserv 进程；
	//   4. ClipCursor 恢复光标至全屏，EndApp() 结束整个程序。
	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void IncludeCandidate()
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续，故逐语句容错。
		void RunQuietly(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}
		string processName = "zmserv";
		string processName2 = "jfglzsn";
		// 1. 轮询查杀 jfglzsn：每次抓到就 Kill 并等 500ms，直到进程列表不再出现。
		Process[] processesByName;
		do
		{
			processesByName = Process.GetProcessesByName(processName2);
			if (processesByName.Length != 0)
			{
				processesByName[0].Kill();
				Thread.Sleep(500);
			}
		}
		while (processesByName.Length != 0);
		// 2. 恢复 CMD 可用性（DisableCMD=0）。
		RunQuietly(() => Val.CalculateCandidate(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord));
		// 3. 停守护服务：net stop → 等 3 秒 → Kill 残余 zmserv（已不在则跳过）。
		RunQuietly(() => Interaction.Shell("net stop zmserv", AppWinStyle.Hide, Wait: true));
		RunQuietly(() => Thread.Sleep(3000));
		RunQuietly(delegate
		{
			Process[] array = Process.GetProcessesByName(processName);
			if (array.Length != 0)
			{
				array[0].Kill();
			}
		});
		// 4. 解除光标锁定（恢复全屏范围）并退出整个程序。
		RECT lpRect = default(RECT);
		lpRect.Left = 0;
		lpRect.Top = 0;
		lpRect.Right = Screen.PrimaryScreen.Bounds.Width;
		lpRect.Bottom = Screen.PrimaryScreen.Bounds.Height;
		ClipCursor(lpRect);
		ProjectData.EndApp();
	}

	// FormClosing：无条件阻止关闭（锁屏窗只能通过密码解锁或重启电脑退出）。
	private void InterruptCandidate(object sender, FormClosingEventArgs e)
	{
		e.Cancel = true;
	}

	// Load：启动每秒锁屏定时器。
	private void SetCandidate(object sender, EventArgs e)
	{
		Timer_frm2.Enabled = true;
	}

	// “重启电脑”按钮：立即强制重启。
	private void ForgotCandidate(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：异常静默忽略（粗粒度等价还原）。
		try
		{
			Interaction.Shell("shutdown /r /f /t 0");
		}
		catch
		{
		}
	}

	// 以计算机名最后一个字符的 ASCII 码作为本机数字标识（计算机名为空时返回 88）。
	public int pc_num()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("COMPUTERNAME");
		if (environmentVariable.Length <= 0)
		{
			return 88;
		}
		return Strings.Asc(environmentVariable[checked(environmentVariable.Length - 1)]);
	}
}

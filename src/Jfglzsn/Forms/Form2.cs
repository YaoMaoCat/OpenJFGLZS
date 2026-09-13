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
using WindowsApplication1.Internal;

namespace WindowsApplication1;

// =============================================================================
// Form2 —— 全屏锁屏警告窗（最终惩罚手段）
//
// 无边框最大化蓝底（SystemColors.Highlight）TopMost 置顶窗体，不进任务栏、
// 不可通过任何方式关闭（FormClosing 强制 Cancel）。当普通警告（Form3/
// Form4 级别）累计超限、或检测到“危害电子教室运行”的行为时全屏弹出：
//   - 大红字提示“你运行的软件危害电子教室运行！如有误判，请老师拍照与作者QQ联系。”
//   - 每秒定时器把鼠标光标锁死在屏幕顶部 (0,0)-(800,100) 区域，5 秒后蜂鸣；
//   - 只有输入管理员密码（SHA256 比对 HKCU\Software\n 基准值）才能解锁：
//     解锁流程会清理本程序的守护/隐藏副本进程、恢复 CMD 可用性后退出；
//   - 或点击“重启电脑”直接 shutdown /r /f /t 0。
//
// 说明：所有方法已手工剥离 ILSpy 还原 VB“On Error Resume Next”错误处理
// 产生的 try0001_dispatch/IL_XXXX goto 样板，重写为结构化代码；
// 带 On Error 的方法以整块 try/catch 吞异常做粗粒度等价还原。
// =============================================================================
[DesignerGenerated]
public class Form2 : Form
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
	private IContainer paramsStub;

	// “重启电脑”按钮（Button2）的后备字段。
	[CompilerGenerated]
	[AccessedThroughProperty("Button2")]
	private Button pageStub;

	// 密码错误提示 Label（Label2，暗红小字）的后备字段。
	[AccessedThroughProperty("Label2")]
	[CompilerGenerated]
	private Label m_ParamStub;

	// “退出小助手密码：”提示 Label（Label1）的后备字段。
	[AccessedThroughProperty("Label1")]
	[CompilerGenerated]
	private Label m_ListStub;

	// 密码输入框（TextBox1，回显 '*'）的后备字段。
	[AccessedThroughProperty("TextBox1")]
	[CompilerGenerated]
	private TextBox m_InitializerStub;

	// “确 定”按钮（Button1）的后备字段。
	[AccessedThroughProperty("Button1")]
	[CompilerGenerated]
	private Button m_QueueStub;

	// 每秒触发的锁屏定时器（Timer_frm2）的后备字段。
	[AccessedThroughProperty("Timer_frm2")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer m_TokenizerStub;

	// 警告副标题 Label（shuoming2，大红字，运行时赋值）的后备字段。
	[AccessedThroughProperty("shuoming2")]
	[CompilerGenerated]
	private Label utilsStub;

	// 左上角占位 Label（Label_pd，双击触发隐藏逻辑）的后备字段。
	[AccessedThroughProperty("Label_pd")]
	[CompilerGenerated]
	private Label errorStub;

	// 光标锁定持续的秒数计数（每秒 +1，>=5 后开始蜂鸣）。
	private int creatorStub;

	// “重启电脑”按钮：点击直接 shutdown /r /f /t 0。
	internal virtual Button Button2
	{
		[CompilerGenerated]
		get
		{
			return pageStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = WriteObject;
			Button button = pageStub;
			if (button != null)
			{
				button.Click -= value2;
			}
			pageStub = value;
			button = pageStub;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	// 密码错误提示（暗红小字）。
	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return m_ParamStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_ParamStub = value;
		}
	}

	// “退出小助手密码：”提示文字（白字）。
	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return m_ListStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_ListStub = value;
		}
	}

	// 密码输入框（回显 '*'）。
	internal virtual TextBox TextBox1
	{
		[CompilerGenerated]
		get
		{
			return m_InitializerStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_InitializerStub = value;
		}
	}

	// “确 定”按钮：校验密码，正确则进入解锁清理流程。
	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return m_QueueStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ForgotObject;
			Button button = m_QueueStub;
			if (button != null)
			{
				button.Click -= value2;
			}
			m_QueueStub = value;
			button = m_QueueStub;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	// 警告主标题（大红字，运行时由 Form1 等调用方赋值具体文案）。
	[field: AccessedThroughProperty("shuoming")]
	internal virtual Label shuoming
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	// 1 秒间隔锁屏定时器：Tick 挂接 LoginObject（锁光标 + 蜂鸣）。
	internal virtual System.Windows.Forms.Timer Timer_frm2
	{
		[CompilerGenerated]
		get
		{
			return m_TokenizerStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = LoginObject;
			System.Windows.Forms.Timer timer = m_TokenizerStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_TokenizerStub = value;
			timer = m_TokenizerStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	// 警告副标题（大红字，运行时赋值，如锁定原因/倒计时提示）。
	internal virtual Label shuoming2
	{
		[CompilerGenerated]
		get
		{
			return utilsStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			utilsStub = value;
		}
	}

	// 左上角占位 Label：双击触发 UpdateObject（当前为空实现，预留后门）。
	internal virtual Label Label_pd
	{
		[CompilerGenerated]
		get
		{
			return errorStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = UpdateObject;
			Label label = errorStub;
			if (label != null)
			{
				label.DoubleClick -= value2;
			}
			errorStub = value;
			label = errorStub;
			if (label != null)
			{
				label.DoubleClick += value2;
			}
		}
	}

	// 说明文字（shuoming3，第三行提示）。
	[field: AccessedThroughProperty("shuoming3")]
	internal virtual Label shuoming3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	// 构造函数：挂接 FormClosing/Load 事件并装配 UI。
	public Form2()
	{
		base.FormClosing += SelectObject;
		base.Load += ReadObject;
		ChangeObject();
	}

	// 标准Dispose模式：释放设计器组件容器。
	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && paramsStub != null)
			{
				paramsStub.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	// UI 装配（等价 Designer generated code / InitializeComponent）：
	// 密码输入区（Label1/TextBox1/Button1）+ “重启电脑”Button2 +
	// 三个提示 Label（shuoming 固定文案/shuoming2 留空/Label_pd 占位），
	// 蓝底无边框最大化置顶窗体。
	[DebuggerStepThrough]
	private void ChangeObject()
	{
		paramsStub = new Container();
		Button2 = new Button();
		Label2 = new Label();
		Label1 = new Label();
		TextBox1 = new TextBox();
		Button1 = new Button();
		shuoming = new Label();
		Timer_frm2 = new System.Windows.Forms.Timer(paramsStub);
		shuoming2 = new Label();
		Label_pd = new Label();
		shuoming3 = new Label();
		SuspendLayout();
		Button2.Location = new Point(389, 17);
		Button2.Name = "Button2";
		Button2.Size = new Size(82, 28);
		Button2.TabIndex = 15;
		Button2.Text = "重启电脑";
		Button2.UseVisualStyleBackColor = true;
		Label2.AutoSize = true;
		Label2.Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label2.ForeColor = Color.DarkRed;
		Label2.Location = new Point(34, 65);
		Label2.Name = "Label2";
		Label2.Size = new Size(0, 14);
		Label2.TabIndex = 14;
		Label1.AutoSize = true;
		Label1.Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label1.ForeColor = Color.White;
		Label1.Location = new Point(61, 23);
		Label1.Name = "Label1";
		Label1.Size = new Size(119, 14);
		Label1.TabIndex = 13;
		Label1.Text = "退出小助手密码：";
		TextBox1.Location = new Point(196, 19);
		TextBox1.Name = "TextBox1";
		TextBox1.PasswordChar = '*';
		TextBox1.Size = new Size(104, 21);
		TextBox1.TabIndex = 12;
		Button1.Location = new Point(311, 16);
		Button1.Name = "Button1";
		Button1.Size = new Size(54, 27);
		Button1.TabIndex = 11;
		Button1.Text = "确 定";
		Button1.UseVisualStyleBackColor = true;
		shuoming.AutoSize = true;
		shuoming.Font = new Font("宋体", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming.ForeColor = Color.Red;
		shuoming.Location = new Point(152, 299);
		shuoming.Name = "shuoming";
		shuoming.Size = new Size(1136, 35);
		shuoming.TabIndex = 16;
		shuoming.Text = "你运行的软件危害电子教室运行！如有误判，请老师拍照与作者QQ联系。";
		Timer_frm2.Interval = 1000;
		shuoming2.AutoSize = true;
		shuoming2.Font = new Font("宋体", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming2.ForeColor = Color.Red;
		shuoming2.Location = new Point(152, 372);
		shuoming2.Name = "shuoming2";
		shuoming2.Size = new Size(33, 35);
		shuoming2.TabIndex = 17;
		shuoming2.Text = " ";
		Label_pd.AutoSize = true;
		Label_pd.Font = new Font("宋体", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label_pd.Location = new Point(1, 2);
		Label_pd.Name = "Label_pd";
		Label_pd.Size = new Size(51, 35);
		Label_pd.TabIndex = 18;
		Label_pd.Text = "  ";
		shuoming3.AutoSize = true;
		shuoming3.Font = new Font("宋体", 14.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming3.ForeColor = SystemColors.ActiveCaptionText;
		shuoming3.Location = new Point(669, 125);
		shuoming3.Name = "shuoming3";
		shuoming3.Size = new Size(409, 19);
		shuoming3.TabIndex = 19;
		shuoming3.Text = "                                        ";
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = SystemColors.Highlight;
		base.ClientSize = new Size(1518, 1092);
		base.Controls.Add(shuoming3);
		base.Controls.Add(Label_pd);
		base.Controls.Add(shuoming2);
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

	// user32!ClipCursor：把鼠标光标限制在指定矩形内（锁屏核心 P/Invoke）。
	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int ClipCursor(RECT lpRect);

	// kernel32!Beep：蜂鸣报警（2000Hz / 500ms）。
	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long Beep(long dwFreq, long dwDuration);

	// Button1“确 定”点击：密码校验门。
	// 输入不足 6 位 → 提示重输；否则取 SHA256(输入)（ComposerStub.ResolveObject）
	// 与 HKCU\Software\n 中的基准哈希比对：不符提示“密码不正确”并清空；
	// 相符则禁用按钮并调用 CalculateObject() 执行解锁清理后退出程序。
	private void ForgotObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：异常静默忽略（粗粒度等价还原）。
		try
		{
			// 输入不足 6 位：提示重输并清空。
			if (Strings.Len(TextBox1.Text) < 6)
			{
				Label2.Text = "密码应该是6位以上的字母或数字，请重新输入！";
				TextBox1.Text = "";
				return;
			}
			// 计算 SHA256(输入)（ComposerStub.ResolveObject），
			// 与 HKCU\Software\n 中的基准哈希比对。
			string left = ComposerStub.ResolveObject(Strings.Trim(TextBox1.Text));
			string right = Conversions.ToString(ComposerStub.ManageObject(Registry.CurrentUser, "Software", "n", ""));
			if (Operators.CompareString(left, right, TextCompare: false) != 0)
			{
				// 比对失败：提示密码不正确并清空输入。
				Label2.Text = "密码不正确，请重新输入！";
				TextBox1.Text = "";
				return;
			}
			// 密码正确：禁用按钮并进入解锁清理流程（随后退出程序）。
			Button1.Enabled = false;
			CalculateObject();
			TextBox1.Text = "";
		}
		catch
		{
		}
	}

	// 定时器 Tick（每秒）：保持置顶 + 把光标锁死在屏幕顶部 (0,0)-(800,100)
	// 矩形内；锁定秒数（creatorStub）累计满 5 后每秒蜂鸣一次（2kHz/500ms）。
	private void LoginObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：异常静默忽略（粗粒度等价还原）。
		try
		{
			// 每秒保持置顶，并把光标锁死在屏幕顶部 (0,0)-(800,100) 矩形内。
			base.TopMost = true;
			RECT lpRect = default(RECT);
			lpRect.Left = 0;
			lpRect.Top = 0;
			lpRect.Right = 800;
			lpRect.Bottom = 100;
			ClipCursor(lpRect);
			creatorStub++;
			// 锁定累计满 5 秒：蜂鸣报警（2kHz / 500ms）。
			if (creatorStub >= 5)
			{
				Beep(2000L, 500L);
			}
		}
		catch
		{
		}
	}

	// Label_pd 双击回调：反编译后方法体为空（原程序预留的隐藏逻辑入口）。
	private void UpdateObject(object sender, EventArgs e)
	{
		// 反编译后方法体为空（原程序预留的隐藏逻辑入口）。
	}

	// 密码正确后的解锁清理流程（由 ForgotObject 调用，随后退出程序）：
	//   1. 反复 Kill 本进程名（ComposerStub.m_WatcherStub）的残余实例；
	//   2. 构造 ASCII 区间 [102,111]（'f'..'o'）作为特征，遍历系统进程，
	//      进程名全部由该区间小写字母组成（隐藏的随机命名副本）则 Kill；
	//   3. 恢复 HKCU\Software\Policies\...\System\DisableCMD=0（重新允许 CMD）；
	//   4. net stop zmserv 停守护服务，等 3 秒后 Kill 残余 zmserv 进程；
	//   5. ClipCursor 恢复光标至全屏，EndApp() 结束整个程序。
	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void CalculateObject()
	{
		// 原方法带 On Error Resume Next：异常静默忽略（粗粒度等价还原）。
		try
		{
			string processName = "zmserv";
			string processName2 = Conversions.ToString(ComposerStub.m_WatcherStub);
			// 1. 反复 Kill 本进程名的残余实例，直到一个不剩。
			Process[] processesByName;
			do
			{
				processesByName = Process.GetProcessesByName(processName2);
				if (processesByName.Length != 0)
				{
					processesByName[0].Kill();
				}
			}
			while (processesByName.Length != 0);
			// 2. 杀隐藏的随机命名副本：进程名长度 >= 4 且每个字符的
			//    ASCII 都落在 [102,111]（'f'..'o'）区间 → Kill。
			int num5 = 10 * 10 + 2;
			Process[] processes = Process.GetProcesses();
			for (int num6 = 0; num6 < processes.Length; num6++)
			{
				Process process = processes[num6];
				int num7 = Strings.Len(process.ProcessName);
				if (num7 < 4)
				{
					continue;
				}
				int num9;
				for (num9 = 1; num9 <= num7; num9++)
				{
					int num10 = Strings.Asc(Strings.Mid(process.ProcessName, num9, 1));
					if (num10 < num5 || num10 > num5 + 9)
					{
						break;
					}
				}
				if (num9 == num7 + 1)
				{
					process.Kill();
				}
			}
			// 3. 恢复 CMD 可用性（DisableCMD=0）。
			ComposerStub.RunObject(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord);
			// 4. 停守护服务：net stop → 等 3 秒 → Kill 残余 zmserv（已不在则跳过）。
			Interaction.Shell("net stop zmserv", AppWinStyle.Hide, Wait: true);
			Thread.Sleep(3000);
			Process[] processesByName2 = Process.GetProcessesByName(processName);
			if (processesByName2.Length != 0)
			{
				processesByName2[0].Kill();
			}
			// 5. 解除光标锁定（恢复全屏范围）并退出整个程序。
			RECT lpRect = default(RECT);
			lpRect.Left = 0;
			lpRect.Top = 0;
			lpRect.Right = Screen.PrimaryScreen.Bounds.Width;
			lpRect.Bottom = Screen.PrimaryScreen.Bounds.Height;
			ClipCursor(lpRect);
			ProjectData.EndApp();
		}
		catch
		{
		}
	}

	// FormClosing：无条件阻止关闭（锁屏窗只能通过密码解锁或重启电脑退出）。
	private void SelectObject(object sender, FormClosingEventArgs e)
	{
		e.Cancel = true;
	}

	// 窗体 Load：启动每秒锁屏定时器。
	private void ReadObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：异常静默忽略（粗粒度等价还原）。
		try
		{
			// 启动每秒锁屏定时器。
			Timer_frm2.Enabled = true;
		}
		catch
		{
		}
	}

	// Button2“重启电脑”点击：立即强制重启（shutdown /r /f /t 0）。
	private void WriteObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：异常静默忽略（粗粒度等价还原）。
		try
		{
			// 立即强制重启电脑。
			Interaction.Shell("shutdown /r /f /t 0");
		}
		catch
		{
		}
	}
}

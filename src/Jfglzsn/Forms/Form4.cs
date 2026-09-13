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
// Form4 —— 全屏锁屏警告窗（备用变体，双密码哈希校验）
//
// 与 Form2 同型的“锁机”窗体（无边框最大化蓝底 TopMost、不可关闭、
// 每秒锁光标至屏幕顶部 800x100、5 秒后蜂鸣），差异点：
//   - 密码校验接受两个基准哈希：HKCU\Software\n 与 HKCU\Software\jfglzs\n2
//     （即管理员密码与“第二密码”均可解锁）；
//   - 解锁流程（RevertObject）在停 zmserv 守护服务时，若 CMD 原本被本程序
//     禁用（DisableCMD=1），会临时恢复 CMD 停完服务后再设回 1。
//
// 说明：所有方法已手工剥离 ILSpy 还原 VB“On Error Resume Next”错误处理
// 产生的 try0001_dispatch/IL_XXXX goto 样板，重写为结构化代码；
// 带 On Error 的方法以整块 try/catch 吞异常做粗粒度等价还原。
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
	private IContainer _ConfigurationConfiguration;

	// “重启电脑”按钮（Button2）的后备字段。
	[CompilerGenerated]
	[AccessedThroughProperty("Button2")]
	private Button _RefConfiguration;

	// 密码错误提示 Label（Label2，暗红小字）的后备字段。
	[AccessedThroughProperty("Label1")]
	[CompilerGenerated]
	private Label systemConfiguration;

	// 密码输入框（TextBox1，回显 '*'）的后备字段。
	[AccessedThroughProperty("TextBox1")]
	[CompilerGenerated]
	private TextBox m_StructConfiguration;

	// “确 定”按钮（Button1）的后备字段。
	[CompilerGenerated]
	[AccessedThroughProperty("Button1")]
	private Button _InstanceConfiguration;

	// 警告主标题 Label（shuoming，大红字，运行时赋值）的后备字段。
	[AccessedThroughProperty("shuoming")]
	[CompilerGenerated]
	private Label prototypeConfiguration;

	// 每秒触发的锁屏定时器（Timer_frm4）的后备字段。
	[AccessedThroughProperty("Timer_frm4")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer m_TagConfiguration;

	// 左上角占位 Label（Label_pd，双击触发隐藏逻辑）的后备字段。
	[CompilerGenerated]
	[AccessedThroughProperty("Label_pd")]
	private Label _InvocationConfiguration;

	// 光标锁定持续的秒数计数（每秒 +1，>=5 后开始蜂鸣）。
	private int importerConfiguration;

	// “重启电脑”按钮：点击直接 shutdown /r /f /t 0。
	internal virtual Button Button2
	{
		[CompilerGenerated]
		get
		{
			return _RefConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = PopStub;
			Button button = _RefConfiguration;
			if (button != null)
			{
				button.Click -= value2;
			}
			_RefConfiguration = value;
			button = _RefConfiguration;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	// 密码错误提示（暗红小字）。
	[field: AccessedThroughProperty("Label2")]
	internal virtual Label Label2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	// “退出小助手密码：”提示文字（白字）。
	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return systemConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			systemConfiguration = value;
		}
	}

	// 密码输入框（回显 '*'）。
	internal virtual TextBox TextBox1
	{
		[CompilerGenerated]
		get
		{
			return m_StructConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_StructConfiguration = value;
		}
	}

	// “确 定”按钮：校验密码（双哈希），正确则进入解锁清理流程。
	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return _InstanceConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = EnableObject;
			Button button = _InstanceConfiguration;
			if (button != null)
			{
				button.Click -= value2;
			}
			_InstanceConfiguration = value;
			button = _InstanceConfiguration;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label shuoming
	{
		[CompilerGenerated]
		get
		{
			return prototypeConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			prototypeConfiguration = value;
		}
	}

	// 每秒触发的锁屏定时器：Tick 回调 ValidateObject。
	internal virtual System.Windows.Forms.Timer Timer_frm4
	{
		[CompilerGenerated]
		get
		{
			return m_TagConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ValidateObject;
			System.Windows.Forms.Timer timer = m_TagConfiguration;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_TagConfiguration = value;
			timer = m_TagConfiguration;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	[field: AccessedThroughProperty("shuoming2")]
	internal virtual Label shuoming2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Label Label_pd
	{
		[CompilerGenerated]
		get
		{
			return _InvocationConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ReflectObject;
			Label label = _InvocationConfiguration;
			if (label != null)
			{
				label.DoubleClick -= value2;
			}
			_InvocationConfiguration = value;
			label = _InvocationConfiguration;
			if (label != null)
			{
				label.DoubleClick += value2;
			}
		}
	}

	[field: AccessedThroughProperty("shuoming3")]
	internal virtual Label shuoming3
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	// 窗体构造：挂接 FormClosing/Load 事件并执行补丁初始化。
	public Form4()
	{
		base.FormClosing += AwakeStub;
		base.Load += InitStub;
		PatchObject();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && _ConfigurationConfiguration != null)
			{
				_ConfigurationConfiguration.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	// 设计器生成：初始化各控件属性与窗体布局（无边框最大化、蓝底置顶、
	// 密码输入区居中偏上、大红字警告 Label、隐藏占位 Label 等）。
	[DebuggerStepThrough]
	private void PatchObject()
	{
		_ConfigurationConfiguration = new Container();
		Button2 = new Button();
		Label2 = new Label();
		Label1 = new Label();
		TextBox1 = new TextBox();
		Button1 = new Button();
		shuoming = new Label();
		Timer_frm4 = new System.Windows.Forms.Timer(_ConfigurationConfiguration);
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
		shuoming.Size = new Size(33, 35);
		shuoming.TabIndex = 16;
		shuoming.Text = " ";
		Timer_frm4.Interval = 1000;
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
		Label_pd.Location = new Point(1, 3);
		Label_pd.Name = "Label_pd";
		Label_pd.Size = new Size(51, 35);
		Label_pd.TabIndex = 18;
		Label_pd.Text = "  ";
		shuoming3.AutoSize = true;
		shuoming3.Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming3.ForeColor = SystemColors.ActiveCaptionText;
		shuoming3.Location = new Point(922, 103);
		shuoming3.Name = "shuoming3";
		shuoming3.Size = new Size(245, 12);
		shuoming3.TabIndex = 19;
		shuoming3.Text = "                                        ";
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = SystemColors.Highlight;
		base.ClientSize = new Size(1254, 729);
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
		base.Name = "Form4";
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

	// “确 定”按钮：校验密码（双基准哈希），正确则进入解锁清理流程。
	private void EnableObject(object sender, EventArgs e)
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
			// 计算 SHA256(输入)（ComposerStub.ResolveObject），与两个基准哈希
			// 比对：HKCU\Software\n（管理员密码）或 HKCU\Software\jfglzs\n2
			// （第二密码），任一匹配即解锁。
			string left = ComposerStub.ResolveObject(Strings.Trim(TextBox1.Text));
			string right = Conversions.ToString(ComposerStub.ManageObject(Registry.CurrentUser, "Software", "n", ""));
			string right2 = Conversions.ToString(ComposerStub.ManageObject(Registry.CurrentUser, "Software\\jfglzs", "n2", ""));
			if (Operators.CompareString(left, right, TextCompare: false) != 0 && Operators.CompareString(left, right2, TextCompare: false) != 0)
			{
				// 比对失败：提示密码不正确并清空输入。
				Label2.Text = "密码不正确，请重新输入！";
				TextBox1.Text = "";
				return;
			}
			// 密码正确：禁用按钮并进入解锁清理流程（随后退出程序）。
			Button1.Enabled = false;
			RevertObject();
		}
		catch
		{
		}
	}

	// 定时器 Tick（每秒）：保持置顶 + 把光标锁死在屏幕顶部 (0,0)-(800,100)
	// 矩形内；锁定秒数（importerConfiguration）累计满 5 后每秒蜂鸣一次
	// （2kHz/500ms）。
	private void ValidateObject(object sender, EventArgs e)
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
			importerConfiguration++;
			// 锁定累计满 5 秒：蜂鸣报警（2kHz / 500ms）。
			if (importerConfiguration >= 5)
			{
				Beep(2000L, 500L);
			}
		}
		catch
		{
		}
	}

	// Label_pd 双击回调：反编译后方法体为空（原程序预留的隐藏逻辑入口）。
	private void ReflectObject(object sender, EventArgs e)
	{
		// 反编译后方法体为空（原程序预留的隐藏逻辑入口）。
	}

	// 密码正确后的解锁清理流程（由 EnableObject 调用，随后退出程序）：
	//   1. 反复 Kill 本进程名（ComposerStub.m_WatcherStub）的残余实例；
	//   2. 构造 ASCII 区间 [102,111]（'f'..'o'）作为特征，遍历系统进程，
	//      进程名全部由该区间小写字母组成（隐藏的随机命名副本）则 Kill；
	//   3. 停守护服务：若 HKCU\...\System\DisableCMD 原为 1（本程序禁用了
	//      CMD），先临时恢复 CMD=0，net stop zmserv 等 3 秒后再设回 1；
	//      否则直接 net stop zmserv 等 3 秒；
	//   4. Kill 残余 zmserv 进程；
	//   5. ClipCursor 恢复光标至全屏，EndApp() 结束整个程序。
	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void RevertObject()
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
			// 3. 停守护服务：CMD 原被本程序禁用（DisableCMD=1）时，
			//    先临时恢复 CMD（=0），停完服务后再设回 1。
			int num11 = Conversions.ToInteger(ComposerStub.ManageObject(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", ""));
			if (num11 == 1)
			{
				ComposerStub.RunObject(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord);
				Interaction.Shell("net stop zmserv", AppWinStyle.Hide, Wait: true);
				Thread.Sleep(3000);
				ComposerStub.RunObject(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 1, RegistryValueKind.DWord);
			}
			else
			{
				Interaction.Shell("net stop zmserv", AppWinStyle.Hide, Wait: true);
				Thread.Sleep(3000);
			}
			// 4. Kill 残余 zmserv 进程（已不在则跳过）。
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

	// FormClosing：_CodeStub 为 true（仍处于锁定状态）时强制取消关闭；
	// 解锁流程放行后允许关闭，并顺手把光标限制恢复为全屏
	// （清除锁屏期间的顶部小矩形限制）。
	private void AwakeStub(object sender, FormClosingEventArgs e)
	{
		if (!ComposerStub._CodeStub)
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

	// Load：启动每秒锁屏定时器。
	private void InitStub(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：异常静默忽略（粗粒度等价还原）。
		try
		{
			Timer_frm4.Enabled = true;
		}
		catch
		{
		}
	}

	// “重启电脑”按钮：立即强制重启。
	private void PopStub(object sender, EventArgs e)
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
}

// =============================================================================
// Form1.cs —— about.exe 的主窗体（机器码/关于 + 管理控制台小窗）
//
// 显示"学生机房管理助手 v13.5"关于窗体的外观，提供菜单：
// 设置(set.exe)、退出程序(Form3 密码门)、启动小助手(拉起监控组件)、访问官网。
// 同时负责：
//  - 周期（Timer）检测 jfglzsn 主进程是否存活，用 Label2 显示工作状态；
//  - 每次启动时按"当前月×日"生成随机伪装文件名（_FacadeWrapper/policyWrapper），
//    供 Form3 退出流程识别并结束监控进程。
// 窗体中部分事件为设计器 Hook（事件+=与会话属性样板），业务语义见方法注释。
// =============================================================================

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using about.Internal;

namespace WindowsApplication1;

[DesignerGenerated]
// 主窗体：机器码/关于 + 管理控制台小窗（见表单控件注释）。
public class Form1 : Form
{
	private long configWrapper;

	// 设计器组件容器：管理组件生命周期（资源释放）。
	private IContainer m_DispatcherWrapper;

	[AccessedThroughProperty("MenuStrip1")]
	[CompilerGenerated]
	// 主菜单条控件。
	private MenuStrip collectionWrapper;

	[AccessedThroughProperty("设置ToolStripMenuItem")]
	[CompilerGenerated]
	// 菜单"系统功能(F)"→"设置"：调起 set.exe。
	private ToolStripMenuItem m_WriterWrapper;

	[AccessedThroughProperty("退出程序ToolStripMenuItem")]
	[CompilerGenerated]
	// 菜单"系统功能(F)"→"退出程序"：按密码深入 Form3 做退出监控操作。
	private ToolStripMenuItem m_ClassWrapper;

	[CompilerGenerated]
	[AccessedThroughProperty("访问官网ToolStripMenuItem")]
	// 菜单"系统功能(F)"→"访问官网"：打开 www.jfglzs.com。
	private ToolStripMenuItem m_ParameterWrapper;

	[AccessedThroughProperty("Timer1")]
	[CompilerGenerated]
	// 500ms 周期定时器：轮询 jfglzsn 主进程状态并刷新界面。
	private Timer reponseWrapper;

	[AccessedThroughProperty("Label2")]
	[CompilerGenerated]
	// 状态标签：显示"正在运行中。。。"/"关 闭"。
	private Label rulesWrapper;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	// 状态提示标签："当前小助手工作状态："。
	private Label m_ContainerWrapper;

	[AccessedThroughProperty("LinkLabel1")]
	[CompilerGenerated]
	// 超链接"访问官网"。
	private LinkLabel m_CustomerWrapper;

	[AccessedThroughProperty("LinkLabel2")]
	[CompilerGenerated]
	// 超链接"查看帮助"：打开官网帮助页。
	private LinkLabel orderWrapper;

	[AccessedThroughProperty("启动小助手ToolStripMenuItem")]
	[CompilerGenerated]
	// 菜单"系统功能(F)"→"启动程序"：拉起监控组件并重启 explorer。
	private ToolStripMenuItem m_ProxyWrapper;

	// 主菜单属性：附带 ItemClicked 事件 Hook（设计器生成样板，事件处理见 ReadRepository）。
	internal virtual MenuStrip MenuStrip1
	{
		[CompilerGenerated]
		get
		{
			return collectionWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			ToolStripItemClickedEventHandler value2 = ReadRepository;
			MenuStrip menuStrip = collectionWrapper;
			if (menuStrip != null)
			{
				menuStrip.ItemClicked -= value2;
			}
			collectionWrapper = value;
			menuStrip = collectionWrapper;
			if (menuStrip != null)
			{
				menuStrip.ItemClicked += value2;
			}
		}
	}

	// 顶层菜单"系统功能（F）"（设计器属性存档样板）。
	[field: AccessedThroughProperty("系统功能FToolStripMenuItem")]
	internal virtual ToolStripMenuItem 系统功能FToolStripMenuItem
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	// 设置菜单项：Click 事件 Hook（处理见 ForgotRepository）。
	internal virtual ToolStripMenuItem 设置ToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return m_WriterWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ForgotRepository;
			ToolStripMenuItem toolStripMenuItem = m_WriterWrapper;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			m_WriterWrapper = value;
			toolStripMenuItem = m_WriterWrapper;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	// 退出程序菜单项：Click 事件 Hook（处理见 DestroyRepository，走密码门）。
	internal virtual ToolStripMenuItem 退出程序ToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return m_ClassWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = DestroyRepository;
			ToolStripMenuItem toolStripMenuItem = m_ClassWrapper;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			m_ClassWrapper = value;
			toolStripMenuItem = m_ClassWrapper;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	// 访问官网菜单项：Click 事件 Hook（处理见 MapRepository）。
	internal virtual ToolStripMenuItem 访问官网ToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return m_ParameterWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = MapRepository;
			ToolStripMenuItem toolStripMenuItem = m_ParameterWrapper;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			m_ParameterWrapper = value;
			toolStripMenuItem = m_ParameterWrapper;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	// 状态轮询定时器：Tick 事件 Hook（处理见 PrintRepository）。
	internal virtual Timer Timer1
	{
		[CompilerGenerated]
		get
		{
			return reponseWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = PrintRepository;
			Timer timer = reponseWrapper;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			reponseWrapper = value;
			timer = reponseWrapper;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	// 状态标签属性（Label2，设计器样板）。
	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return rulesWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			rulesWrapper = value;
		}
	}

	// 状态提示标签属性（Label1，设计器样板）。
	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return m_ContainerWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_ContainerWrapper = value;
		}
	}

	// 访问官网超链接：LinkClicked 事件 Hook（处理见 PrepareRepository）。
	internal virtual LinkLabel LinkLabel1
	{
		[CompilerGenerated]
		get
		{
			return m_CustomerWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = PrepareRepository;
			LinkLabel linkLabel = m_CustomerWrapper;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked -= value2;
			}
			m_CustomerWrapper = value;
			linkLabel = m_CustomerWrapper;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked += value2;
			}
		}
	}

	// 查看帮助超链接：LinkClicked 事件 Hook（处理见 CountRepository）。
	internal virtual LinkLabel LinkLabel2
	{
		[CompilerGenerated]
		get
		{
			return orderWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = CountRepository;
			LinkLabel linkLabel = orderWrapper;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked -= value2;
			}
			orderWrapper = value;
			linkLabel = orderWrapper;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked += value2;
			}
		}
	}

	// 启动小助手菜单项：Click 事件 Hook（处理见 ConnectRepository）。
	internal virtual ToolStripMenuItem 启动小助手ToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return m_ProxyWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ConnectRepository;
			ToolStripMenuItem toolStripMenuItem = m_ProxyWrapper;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			m_ProxyWrapper = value;
			toolStripMenuItem = m_ProxyWrapper;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	// 构造：挂载窗体 Load 事件（WriteRepository）并初始化设计器控件。
	public Form1()
	{
		base.Load += WriteRepository;
		VisitRepository();
	}

	// 菜单"退出程序"点击：密码门判断。
	// 若 HKCU\Software\n（密码哈希）已设置则弹出 Form3 密码窗体（深度退出监控）；
	// 否则视为未设置密码，直接调起 set.exe。
	// 副作用：读注册表；可能弹出新窗体或启动外部进程。
	private void DestroyRepository(object sender, EventArgs e)
	{
		// 读取已保存的密码哈希；空串表示从未设置密码。
		if (Operators.CompareString(Conversions.ToString(ModelWrapper.ComputeRepository(Registry.CurrentUser, "Software", "n", "")), "", TextCompare: false) != 0)
		{
			// 已设密码：进入密码校验窗体（Form3）。
			AnnotationWrapper.InterruptRepository.Form3.Show();
		}
		else
		{
			// 未设密码：直接打开设置中心。
			Process.Start(Application.StartupPath + "\\set.exe");
		}
	}

	// 菜单"设置"点击：直接调起 set.exe（参数 "1"）。
	// 副作用：启动外部进程。
	private void ForgotRepository(object sender, EventArgs e)
	{
		Process.Start(Application.StartupPath + "\\set.exe", Conversions.ToString(1));
	}

	// 菜单"访问官网"点击：用默认浏览器打开官网主页。
	// 副作用：启动浏览器进程。
	private void MapRepository(object sender, EventArgs e)
	{
		Process.Start("http://www.jfglzs.com/");
	}

	// 进程存在性判断：指定进程名是否正在运行。
	// 副作用：无。
	private bool CreateRepository(string processName)
	{
		if (Process.GetProcessesByName(processName).Length <= 0)
		{
			return false;
		}
		return true;
	}

	// Timer1 周期回调（500ms）：轮询 jfglzsn 主进程并刷新状态标签。
	// 正在运行 →"正在运行中。。。"，否则 →"关 闭"。
	// 副作用：读进程表、改 Label2 文本。
	private void PrintRepository(object sender, EventArgs e)
	{
		if (CreateRepository("jfglzsn"))
		{
			Label2.Text = "正在运行中。。。";
		}
		else
		{
			Label2.Text = "关 闭";
		}
	}

	// 菜单"启动小助手"点击：拉起整套监控程序并重启桌面（explorer）。
	// 流程：
	// 1) 若 HKCU\Software\n 密码已设置 → 启动 przs.exe（下载防护）与 jfglzsn.exe（主监控）；
	//    否则（未设密码）只启动 set.exe（设置中心）。
	// 2) 结束后所有 explorer 进程并重新拉起 explorer.exe，使资源管理器应用策略。
	// 副作用：读注册表、启动多个外部进程、杀掉并重启 explorer。
	private void ConnectRepository(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（各启动/查杀步骤
		// 相互独立，exe 可能缺失），故经局部 RunQuietly 逐语句容错。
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
		// 读取密码哈希（HKCU\Software\n）；为空表示尚未设置密码。
		string left = Conversions.ToString(ModelWrapper.ComputeRepository(Registry.CurrentUser, "Software", "n", ""));
		if (Operators.CompareString(left, "", TextCompare: false) != 0)
		{
			// 已设密码：先拉起下载防护 przs.exe，再拉起主监控 jfglzsn.exe。
			RunQuietly(() => Process.Start(Application.StartupPath + "\\przs.exe"));
			RunQuietly(() => Process.Start(Application.StartupPath + "\\jfglzsn.exe"));
		}
		else
		{
			// 未设密码：仅拉起设置中心，由管理员配置后再启动监控。
			RunQuietly(() => Process.Start(Application.StartupPath + "\\set.exe"));
		}
		// 先杀光所有 explorer，随后重启桌面以便应用新策略。
		Process[] processesByName = Process.GetProcessesByName("explorer");
		for (int i = 0; i < processesByName.Length; i++)
		{
			RunQuietly(processesByName[i].Kill);
		}
		// 重新拉起桌面资源管理器。
		RunQuietly(() => Process.Start("explorer.exe"));
	}

	// 超链接"访问官网"点击：打开官网主页。
	// 副作用：启动浏览器进程。
	private void PrepareRepository(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start("http://www.jfglzs.com");
	}

	// MenuStrip ItemClicked 事件：空实现（设计器挂钩样板，无实际业务）。
	private void ReadRepository(object sender, ToolStripItemClickedEventArgs e)
	{
	}

	// 更新器启动：调起同目录"更新器.exe"（当前未见挂接事件的菜单项，保留）。
	// 副作用：启动外部进程。
	private void MoveRepository(object sender, EventArgs e)
	{
		Process.Start(Application.StartupPath + "\\更新器.exe");
	}

	// 超链接"查看帮助"点击：打开官网帮助页 c1.html。
	// 副作用：启动浏览器进程。
	private void CountRepository(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start("http://www.jfglzs.com/c1.html");
	}

	// 窗体 Load 回调：基于当前日期生成随机"伪装进程名"，供 Form3 退出流程识别。
	// 算法：
	// 1) num = 当前月×当前日；
	// 2) 用 num%7,%9,%5,%3 从 'a'(97)/'b'(98)/'e'(101)/'c'(99) 起拼 4 字母基名，
	//    奇偶决定字母排列顺序；
	// 3) 再以 num 为随机种子产生 5 位数（每位数字+105 得 ASCII 字母），
	//    得到 _FacadeWrapper 伪装基名，policyWrapper=基名+".exe"。
	// 副作用：写入 ModelWrapper 两个全局字段（供进程查杀使用）。
	private void WriteRepository(object sender, EventArgs e)
	{
		// 用"月×日"做随机种子：使每天生成的伪装名不同。
		int num = checked(DateAndTime.Month(DateAndTime.Now) * DateAndTime.Day(DateAndTime.Now));
		int num2 = num % 7;
		int num3 = num % 9;
		int num4 = num % 5;
		int num5 = num % 3;
		checked
		{
			// 由奇偶决定字母拼接顺序（均落在 a~i 区间，可用作进程名/文件名）。
			ModelWrapper.policyWrapper = (ModelWrapper._FacadeWrapper = ((unchecked(num % 2) == 0) ? (Conversions.ToString(Strings.Chr(97 + num2)) + Conversions.ToString(Strings.Chr(98 + num3)) + Conversions.ToString(Strings.Chr(101 + num4)) + Conversions.ToString(Strings.Chr(99 + num5))) : (Conversions.ToString(Strings.Chr(97 + num3)) + Conversions.ToString(Strings.Chr(98 + num2)) + Conversions.ToString(Strings.Chr(101 + num5)) + Conversions.ToString(Strings.Chr(99 + num4))))) + ".exe";
			// 以日期数为种子，生成 5 位[105,114]字母串作为最终伪装基名。
			VBMath.Randomize(num);
			long num6 = (long)Math.Round((double)VBMath.Rnd() * 100000.0 * 3.0 + 1.0);
			string text = "";
			int num7 = 1;
			do
			{
				text = Conversions.ToString(Strings.Chr((int)(unchecked(num6 % 10L) + 105L))) + text;
				num6 = unchecked(num6 / 10L);
				num7++;
			}
			while (num7 <= 5);
			// 最终写入全局字段：基名（不带扩展名）与完整文件名（.exe）。
			ModelWrapper._FacadeWrapper = text;
			ModelWrapper.policyWrapper = text + ".exe";
		}
	}

	// 资源释放：释放设计器组件容器（标准 WinForms Dispose 样板）。
	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_DispatcherWrapper != null)
			{
				m_DispatcherWrapper.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[DebuggerStepThrough]
	private void VisitRepository()
	{
		// —— 设计器初始化：创建组件与资源管理器 ——
		m_DispatcherWrapper = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Form1));
		MenuStrip1 = new MenuStrip();
		系统功能FToolStripMenuItem = new ToolStripMenuItem();
		设置ToolStripMenuItem = new ToolStripMenuItem();
		退出程序ToolStripMenuItem = new ToolStripMenuItem();
		启动小助手ToolStripMenuItem = new ToolStripMenuItem();
		访问官网ToolStripMenuItem = new ToolStripMenuItem();
		Timer1 = new Timer(m_DispatcherWrapper);
		Label2 = new Label();
		Label1 = new Label();
		LinkLabel1 = new LinkLabel();
		LinkLabel2 = new LinkLabel();
		MenuStrip1.SuspendLayout();
		SuspendLayout();
		// —— 主菜单项与子菜单属性（属性值由设计器存档）——
		MenuStrip1.Items.AddRange(new ToolStripItem[1] { 系统功能FToolStripMenuItem });
		MenuStrip1.Location = new Point(0, 0);
		MenuStrip1.Name = "MenuStrip1";
		MenuStrip1.Size = new Size(682, 25);
		MenuStrip1.TabIndex = 0;
		MenuStrip1.Text = "MenuStrip1";
		系统功能FToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[4] { 设置ToolStripMenuItem, 退出程序ToolStripMenuItem, 启动小助手ToolStripMenuItem, 访问官网ToolStripMenuItem });
		系统功能FToolStripMenuItem.Name = "系统功能FToolStripMenuItem";
		系统功能FToolStripMenuItem.Size = new Size(98, 21);
		系统功能FToolStripMenuItem.Text = "系统功能（F）";
		设置ToolStripMenuItem.Name = "设置ToolStripMenuItem";
		设置ToolStripMenuItem.Size = new Size(124, 22);
		设置ToolStripMenuItem.Text = "设  置";
		退出程序ToolStripMenuItem.Name = "退出程序ToolStripMenuItem";
		退出程序ToolStripMenuItem.Size = new Size(124, 22);
		退出程序ToolStripMenuItem.Text = "退出程序";
		启动小助手ToolStripMenuItem.Name = "启动小助手ToolStripMenuItem";
		启动小助手ToolStripMenuItem.Size = new Size(124, 22);
		启动小助手ToolStripMenuItem.Text = "启动程序";
		访问官网ToolStripMenuItem.Name = "访问官网ToolStripMenuItem";
		访问官网ToolStripMenuItem.Size = new Size(124, 22);
		访问官网ToolStripMenuItem.Text = "访问官网";
		// —— 定时器：500ms 周期轮询监控进程状态 ——
		Timer1.Enabled = true;
		Timer1.Interval = 500;
		// —— 标签类控件外观 ——
		Label2.AutoSize = true;
		Label2.BackColor = Color.Transparent;
		Label2.ForeColor = Color.Red;
		Label2.Location = new Point(157, 413);
		Label2.Name = "Label2";
		Label2.Size = new Size(41, 12);
		Label2.TabIndex = 4;
		Label2.Text = "Label2";
		Label1.AutoSize = true;
		Label1.BackColor = Color.Transparent;
		Label1.Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label1.ForeColor = Color.Blue;
		Label1.Location = new Point(39, 412);
		Label1.Name = "Label1";
		Label1.Size = new Size(125, 12);
		Label1.TabIndex = 3;
		Label1.Text = "当前小助手工作状态：";
		LinkLabel1.AutoSize = true;
		LinkLabel1.BackColor = Color.Transparent;
		LinkLabel1.Location = new Point(538, 309);
		LinkLabel1.Name = "LinkLabel1";
		LinkLabel1.Size = new Size(71, 12);
		LinkLabel1.TabIndex = 5;
		LinkLabel1.TabStop = true;
		LinkLabel1.Text = ">>>访问官网";
		LinkLabel2.AutoSize = true;
		LinkLabel2.BackColor = Color.Transparent;
		LinkLabel2.Location = new Point(268, 412);
		LinkLabel2.Name = "LinkLabel2";
		LinkLabel2.Size = new Size(53, 12);
		LinkLabel2.TabIndex = 6;
		LinkLabel2.TabStop = true;
		LinkLabel2.Text = "查看帮助";
		// —— 窗体整体属性：背景图/图标取自内嵌资源，居中显示 ——
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackgroundImage = (Image)componentResourceManager.GetObject("$this.BackgroundImage");
		base.ClientSize = new Size(682, 486);
		base.Controls.Add(LinkLabel2);
		base.Controls.Add(LinkLabel1);
		base.Controls.Add(Label2);
		base.Controls.Add(Label1);
		base.Controls.Add(MenuStrip1);
		base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		base.MainMenuStrip = MenuStrip1;
		base.Name = "Form1";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "学生机房管理助手v13.5";
		// —— 恢复布局并执行 ——
		MenuStrip1.ResumeLayout(performLayout: false);
		MenuStrip1.PerformLayout();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}

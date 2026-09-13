// =============================================================================
// Form1.cs —— przs.exe 的主窗体（学生端下载防护 / 进程守护 / 自我持久化核心）
//
// 本窗体是学生端小助手的"大脑"，启动后隐藏，用多个 Timer 完成：
//   1. 启动编排（Timer_main）：按注册表开关启用游戏/编号等监控；
//   2. jfglzsn 进程守护（Timer1）：主程序被杀则从备份副本恢复并重启；
//   3. hosts 文件守护（Timer_jianchahosts）：被删除则从 hosts2 备份恢复；
//   4. 禁止下载强制恢复（Timer_jzxz）：检测并写回浏览器下载策略、
//      杀死 chrome/msedge/firefox 并重启 explorer；
//   5. 禁止游戏（Timer_youxi）：恢复 Chrome 恐龙/Edge 冲浪网页游戏策略并杀进程；
//   6. FileSystemWatcher 族（MapCandidate）：监控桌面/下载/本地盘，删除
//      新建的 exe/msi/zip/rar/脚本等高危文件；
//   7. 自我持久化（Load 事件 FlushCandidate）：把自身复制为随机名隐藏副本
//      放入 "C:\Program Files (x86)"，随注册表 Run 项常驻。
// =============================================================================

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using przs.Internal;

/// <summary>
/// 主窗体（混淆命名 Form1 恒久注释：学生端小助手主界面，实际上承载全部
/// 后台监控逻辑的隐藏宿主，不参与 UI 业务展示）。
/// </summary>
[DesignerGenerated]
public class Form1 : Form
{
	private long m_Error;

	// 混淆字段 _Container：随机生成的副本文件名根（与 iterator 一起构成隐藏副本名）。
	private string _Container;

	// 混淆字段 iterator：随机生成的隐藏副本 exe 名（如 "<随机4字母>.exe"）。
	private string iterator;

	private string page;

	// 混淆字段 m_Facade：HKCU\Software\jfglzs\xiazai 的值（"off"/"on"，禁止下载开关）。
	private string m_Facade;

	// 混淆字段 definition：HKCU\Software\jfglzs\gaowei 的值（0=关 1=开 2=默认）。
	private int definition;

	private int m_Proccesor;

	// 混淆字段 attr：高危文件（reg/bat 等）被删除次数计数。
	private int attr;

	// 混淆字段 bridge：jfglzsn 主程序被恢复/重启的次数计数（超过 40 次报警）。
	private long bridge;

	// 混淆字段 m_Utils：修改禁止下载注册表项的次数计数（超过 15 次报警重启）。
	private long m_Utils;

	// 混淆字段 _Issuer：是否检测到下载策略被篡改（决定 Form3 弹出/关闭）。
	private bool _Issuer;

	// 混淆字段 _Serializer：hosts 文件是否曾被打散/删除（恢复中标志）。
	private bool _Serializer;

	// 混淆字段 schema：是否检测到游戏策略被篡改（决定 Form3 弹出/关闭）。
	private bool schema;

	// 混淆字段 _Global：hosts 文件被删除次数计数（超过 5 次报警）。
	private long _Global;

	// 混淆字段 _Invocation：jfglzsn 主程序所在目录（C:\windows\jf，保存 .dat 备份）。
	private string _Invocation;

	// 混淆字段 m_Exporter：hosts 文件完整路径（C:\Windows\System32\drivers\etc\hosts）。
	private string m_Exporter;

	private string prototype;

	private long _Reg;

	private IContainer worker;

	[AccessedThroughProperty("NotifyIcon1")]
	[CompilerGenerated]
	private NotifyIcon _Watcher;

	[AccessedThroughProperty("Splitter1")]
	[CompilerGenerated]
	private Splitter m_Configuration;

	[AccessedThroughProperty("Timer_main")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer template;

	[AccessedThroughProperty("Timer2")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer m_Annotation;

	[AccessedThroughProperty("Timer1")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer _Customer;

	[AccessedThroughProperty("Timer4")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer m_Test;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer_jianchahosts")]
	private System.Windows.Forms.Timer stub;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer_jzxz")]
	private System.Windows.Forms.Timer adapter;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer_youxi")]
	private System.Windows.Forms.Timer m_Parameter;

	/// <summary>托盘图标（点击调起 about.exe 管理小窗）。</summary>
	internal virtual NotifyIcon NotifyIcon1
	{
		[CompilerGenerated]
		get
		{
			return _Watcher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = InsertCandidate;
			NotifyIcon notifyIcon = _Watcher;
			if (notifyIcon != null)
			{
				notifyIcon.Click -= value2;
			}
			_Watcher = value;
			notifyIcon = _Watcher;
			if (notifyIcon != null)
			{
				notifyIcon.Click += value2;
			}
		}
	}

	internal virtual Splitter Splitter1
	{
		[CompilerGenerated]
		get
		{
			return m_Configuration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_Configuration = value;
		}
	}

	/// <summary>启动编排定时器（10s，处理一次即停用）。</summary>
	internal virtual System.Windows.Forms.Timer Timer_main
	{
		[CompilerGenerated]
		get
		{
			return template;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = DisableCandidate;
			System.Windows.Forms.Timer timer = template;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			template = value;
			timer = template;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	/// <summary>兜底提示定时器（1s）：确保 Form2 弹出（违规/告警提示窗口）。</summary>
	internal virtual System.Windows.Forms.Timer Timer2
	{
		[CompilerGenerated]
		get
		{
			return m_Annotation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ConnectCandidate;
			System.Windows.Forms.Timer timer = m_Annotation;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_Annotation = value;
			timer = m_Annotation;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	/// <summary>jfglzsn 主程序守护定时器（3s）。</summary>
	internal virtual System.Windows.Forms.Timer Timer1
	{
		[CompilerGenerated]
		get
		{
			return _Customer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = GetCandidate;
			System.Windows.Forms.Timer timer = _Customer;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_Customer = value;
			timer = _Customer;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer4
	{
		[CompilerGenerated]
		get
		{
			return m_Test;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_Test = value;
		}
	}

	/// <summary>hosts 文件守护定时器（15s）。</summary>
	internal virtual System.Windows.Forms.Timer Timer_jianchahosts
	{
		[CompilerGenerated]
		get
		{
			return stub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = AddCandidate;
			System.Windows.Forms.Timer timer = stub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			stub = value;
			timer = stub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	/// <summary>禁止下载强制恢复定时器（5s）。</summary>
	internal virtual System.Windows.Forms.Timer Timer_jzxz
	{
		[CompilerGenerated]
		get
		{
			return adapter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = QueryCandidate;
			System.Windows.Forms.Timer timer = adapter;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			adapter = value;
			timer = adapter;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	/// <summary>禁止游戏强制恢复定时器（30s）。</summary>
	internal virtual System.Windows.Forms.Timer Timer_youxi
	{
		[CompilerGenerated]
		get
		{
			return m_Parameter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = WriteCandidate;
			System.Windows.Forms.Timer timer = m_Parameter;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_Parameter = value;
			timer = m_Parameter;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	/// <summary>
	/// 构造：挂载 Load 事件，初始化关键路径字段，并调用设计器初始化。
	/// </summary>
	public Form1()
	{
		base.Load += FlushCandidate;
		m_Error = 0L;
		m_Proccesor = 0;
		attr = 0;
		// jfglzsn 主程序目录（存放主程序及其 .dat 备份）。
		_Invocation = "C:\\windows\\jf";
		// hosts 系统文件路径（守护/恢复目标）。
		m_Exporter = "C:\\Windows\\System32\\drivers\\etc\\hosts";
		_Reg = 4194304L;
		ReflectCandidate();
	}

	/// <summary>
	/// Timer_main 触发（启动后 10s 执行一次即停用）：启动编排。
	/// 启用 Timer1（进程守护）后，按注册表开关启用"禁止游戏"与"机器编号"：
	///   games_jianche="on" → 开启 Timer_youxi（禁止游戏恢复）；
	///   bianhao="on"       → 显示机器编号悬浮窗 bianhao。
	/// 副作用：读注册表 HKCU\Software\jfglzs。
	/// </summary>
	private void DisableCandidate(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（启用定时器与
		// 读取注册表各步相互独立），故经局部 RunQuietly 逐语句容错。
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
		// 启用 3 秒守护定时器（Timer1 → GetCandidate）。
		RunQuietly(() => Timer1.Enabled = true);
		// 读取"禁止游戏"开关（"on" 才启用游戏策略恢复；读取失败视为关闭）。
		string text = null;
		RunQuietly(() => text = Conversions.ToString(Val.NewCandidate(Registry.CurrentUser, "Software\\jfglzs", "games_jianche", "")));
		if (Operators.CompareString(text, "on", TextCompare: false) == 0)
		{
			// games_jianche=on：开启 30 秒游戏策略恢复定时器。
			RunQuietly(() => Timer_youxi.Enabled = true);
		}
		// 读取"机房编号"开关（"on" 才显示编号悬浮窗；读取失败视为关闭）。
		string text2 = null;
		RunQuietly(() => text2 = Conversions.ToString(Val.NewCandidate(Registry.CurrentUser, "Software\\jfglzs", "bianhao", "")));
		if (Operators.CompareString(text2, "on", TextCompare: false) == 0)
		{
			// bianhao=on：显示桌面右上角机器编号悬浮窗。
			RunQuietly(() => Visitor.PublishCandidate.bianhao.Show());
		}
		// 启动编排只执行一次：停用本定时器。
		RunQuietly(() => Timer_main.Enabled = false);
	}

	/// <summary>
	/// Timer2 触发（1s）：兜底确保 Form2（警示/密码验证窗口）可见。
	/// 副作用：弹窗。
	/// </summary>
	private void ConnectCandidate(object sender, EventArgs e)
	{
		if (!Visitor.PublishCandidate.Form2.Visible)
		{
			Visitor.PublishCandidate.Form2.Show();
		}
	}

	/// <summary>
	/// Timer1 触发（3s）：守护 jfglzsn 主程序进程。
	/// 若主程序不在运行：从 C:\windows\jf\jfglzsn.dat 备份还原为
	/// &lt;主程序目录&gt;\jfglzsn.exe 并重新启动（自举副本方式）。
	/// 连续恢复 40 次（约 2 分钟）仍失败则弹 Form2 告警"进程被多次终止
	/// 或文件被杀毒软件清除"。
	/// 副作用：读写文件、启动进程、弹窗。
	/// </summary>
	private void GetCandidate(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（存在性检测、
		// 还原、启动各步相互独立），故经局部 RunQuietly 逐语句容错。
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
		// 主程序 jfglzsn 正在运行则本次无事（检测异常视为不在运行）。
		bool flag = false;
		RunQuietly(() => flag = EnableCandidate("jfglzsn"));
		if (flag)
		{
			return;
		}
		// 主程序缺失：累计恢复次数。
		RunQuietly(() => bridge++);
		// 副本目录已有 jfglzsn.exe 则无需还原（检测异常视为不存在，继续备份检测）。
		bool flag2 = false;
		RunQuietly(() => flag2 = File.Exists(Conversions.ToString(Operators.ConcatenateObject(Val._Algo, "\\jfglzsn.exe"))));
		// 若 C:\windows\jf\jfglzsn.dat 备份存在（检测异常视为不存在）。
		bool flag3 = false;
		RunQuietly(() => flag3 = File.Exists(_Invocation + "\\jfglzsn.dat"));
		if (!flag2 && flag3)
		{
			// 覆盖式还原主程序 exe（失败也继续尝试启动）。
			RunQuietly(() => File.Copy(_Invocation + "\\jfglzsn.dat", Conversions.ToString(Operators.ConcatenateObject(Val._Algo, "\\jfglzsn.exe")), overwrite: true));
		}
		// 启动（还原后的）主程序 jfglzsn.exe。
		RunQuietly(() => Process.Start(Conversions.ToString(Operators.ConcatenateObject(Val._Algo, "\\jfglzsn.exe"))));
		// 恢复次数未达 40 次：本次结束（不开兜底弹窗）。
		if (bridge < 40L)
		{
			return;
		}
		// 连续恢复 40 次仍被杀：弹 Form2 告警。
		RunQuietly(() => Visitor.PublishCandidate.Form2.shuoming.Text = "进程j被多次终止或文件会被杀毒软件（如win10自带的defender）清除！");
		RunQuietly(() => Visitor.PublishCandidate.Form2.Show());
		// 启用 1s 兜底定时器（Timer2）确保告警窗口持续可见。
		Timer2.Enabled = true;
	}

	/// <summary>
	/// Timer_jianchahosts 触发（15s）：守护系统 hosts 文件。
	/// 若 hosts 被删除，从 hosts2 备份覆盖恢复，并累计删除次数；
	/// 超过 5 次则改用 Form2 强调告警（说明备份文件也可能不存在）。
	/// 副作用：读写文件（%SystemRoot%\System32\drivers\etc\下）、弹窗。
	/// </summary>
	private void AddCandidate(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（存在性检测、
		// 还原、弹窗各步相互独立），故经局部 RunQuietly 逐语句容错。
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
		// hosts 文件存在：若处于恢复中（_Serializer）则关闭 Form3 提醒并复位
		// 标志（检测异常视为被删除，继续恢复逻辑）。
		bool flag = false;
		RunQuietly(() => flag = File.Exists(m_Exporter));
		if (flag)
		{
			if (_Serializer)
			{
				// hosts 已恢复：关掉"正在恢复"提醒窗。
				RunQuietly(() => Visitor.PublishCandidate.Form3.Close());
			}
			_Serializer = false;
			return;
		}
		// hosts 被删除：累计次数并置恢复标志。
		RunQuietly(() => _Global++);
		_Serializer = true;
		// 有 hosts2 备份才可覆盖还原（检测异常仍按存在处理，复制失败自然跳过）。
		bool flag2 = true;
		RunQuietly(() => flag2 = File.Exists(m_Exporter + "2"));
		if (flag2)
		{
			// 用备份 hosts2 覆盖还原 hosts，并弹 Form3 提示。
			RunQuietly(() => File.Copy(m_Exporter + "2", m_Exporter, overwrite: true));
			RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming.Text = "hosts文件被删除！现在恢复。");
			RunQuietly(() => Visitor.PublishCandidate.Form3.Show());
		}
		// 删除次数超过 5 次：升级为 Form2 强调告警（备份文件也可能不存在）。
		if (_Global > 5L)
		{
			RunQuietly(() => Visitor.PublishCandidate.Form3.Close());
			RunQuietly(() => Visitor.PublishCandidate.Form2.shuoming.Text = "hosts文件多次被删除或备份文件不存在！");
			RunQuietly(() => Visitor.PublishCandidate.Form2.Show());
			// 启用 1s 兜底定时器（Timer2）确保告警窗口持续可见。
			Timer2.Enabled = true;
		}
	}

	/// <summary>
	/// Timer_jzxz 触发（5s，禁止下载强制恢复）。
	/// 检查 IE 安全区（Zones\3 的 1803）与 Chrome/Edge 的 DownloadRestrictions
	/// 是否都被置为 3（阻止下载）；若被学生改回则立即写回全部下载策略键、
	/// 结束 chrome/msedge/firefox/iexplorer 进程并重启 explorer，
	/// 弹 Form3 提示"违规修改了注册表的禁止下载项，现在助手强制恢复"。
	/// 篡改累计 15 次后升级为 Form2 告警"请重新启动电脑"。
	/// 副作用：读写注册表；杀进程、启进程（explorer）；弹窗。
	/// </summary>
	private void QueryCandidate(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（读策略、写策略、
		// 杀进程各步相互独立），故经局部 RunQuietly 逐语句容错。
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
		// IE 安全区 Zones\3 的 1803 键（值为 3 表示禁止下载设置）。
		object objectValue = null;
		RunQuietly(() => objectValue = RuntimeHelpers.GetObjectValue(Val.NewCandidate(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "1803", "")));
		// Chrome 下载限制策略（值为 3 = 阻止所有下载）。
		object objectValue2 = null;
		RunQuietly(() => objectValue2 = RuntimeHelpers.GetObjectValue(Val.NewCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DownloadRestrictions", "")));
		// Edge 下载限制策略（值为 3 = 阻止所有下载）。
		object objectValue3 = null;
		RunQuietly(() => objectValue3 = RuntimeHelpers.GetObjectValue(Val.NewCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DownloadRestrictions", "")));
		// 只要三者任一不等于 "3" 即视为被篡改（比较异常也按篡改处理 → 强制恢复）。
		bool flag = true;
		RunQuietly(() => flag = Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.CompareObjectNotEqual(objectValue, "3", TextCompare: false), Operators.CompareObjectNotEqual(objectValue2, "3", TextCompare: false)), Operators.CompareObjectNotEqual(objectValue3, "3", TextCompare: false))));
		if (!flag)
		{
			// 未被篡改：若此前弹出过恢复提示（_Issuer=true）则关闭 Form3 并复位标志。
			if (_Issuer)
			{
				RunQuietly(() => Visitor.PublishCandidate.Form3.Close());
			}
			_Issuer = false;
			return;
		}
		// 检测到篡改：累计次数。
		RunQuietly(() => m_Utils++);
		// 篡改累计超过 15 次：升级为 Form2 告警并要求重启电脑。
		if (m_Utils > 15L)
		{
			RunQuietly(() => Visitor.PublishCandidate.Form3.Close());
			RunQuietly(() => Visitor.PublishCandidate.Form2.shuoming.Text = "你多次修改了注册表的禁止下载项！");
			RunQuietly(() => Visitor.PublishCandidate.Form2.shuoming2.Text = "请重新启动电脑！");
			RunQuietly(() => Visitor.PublishCandidate.Form2.Show());
			// 启用 1s 兜底定时器（Timer2）确保告警窗口持续可见。
			Timer2.Enabled = true;
			return;
		}
		// 未超阈值：强制写回浏览器的"禁止下载"策略键（阻止另存为/开发者工具等）。
		// IE 安全区 1803（阻止下载），DWORD 写回 3。
		RunQuietly(() => Val.CalculateCandidate(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "1803", 3, RegistryValueKind.DWord));
		// IE 安全区 2200（自动提示文件下载）。
		RunQuietly(() => Val.CalculateCandidate(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "2200", 1, RegistryValueKind.DWord));
		// IE 禁用"另存为"。
		RunQuietly(() => Val.CalculateCandidate(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Internet Explorer\\Restrictions", "NoBrowserSaveAs", 1, RegistryValueKind.DWord));
		// Edge 策略：下载限制 = 3、禁用另存为、禁用开发者工具。
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DownloadRestrictions", 3, RegistryValueKind.DWord));
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "SaveAs", 0, RegistryValueKind.DWord));
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DeveloperToolsAvailability", 2, RegistryValueKind.DWord));
		// Chrome 策略：下载限制 = 3、禁用另存为、禁用开发者工具。
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DownloadRestrictions", 3, RegistryValueKind.DWord));
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "SaveAs", 0, RegistryValueKind.DWord));
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DeveloperToolsAvailability", 2, RegistryValueKind.DWord));
		// Firefox 策略：禁用下载、阻止关于下载页、禁用开发者工具。
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "DisableDownloads", 1, RegistryValueKind.DWord));
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "BlockAboutDownloads", 1, RegistryValueKind.DWord));
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "DeveloperToolsAvailability", 2, RegistryValueKind.DWord));
		// 结束已打开的浏览器进程（防止继续下载）。
		Process[] array = Process.GetProcessesByName("chrome");
		for (int i = 0; i < array.Length; i++)
		{
			RunQuietly(array[i].Kill);
		}
		Process[] array2 = Process.GetProcessesByName("msedge");
		for (int j = 0; j < array2.Length; j++)
		{
			RunQuietly(array2[j].Kill);
		}
		Process[] array3 = Process.GetProcessesByName("firefox");
		for (int k = 0; k < array3.Length; k++)
		{
			RunQuietly(array3[k].Kill);
		}
		Process[] array4 = Process.GetProcessesByName("iexplorer");
		for (int l = 0; l < array4.Length; l++)
		{
			RunQuietly(array4[l].Kill);
		}
		// 结束 explorer（资源管理器）迫使下载弹窗统统关闭，再重启桌面。
		Process[] array5 = Process.GetProcessesByName("explorer");
		for (int m = 0; m < array5.Length; m++)
		{
			RunQuietly(array5[m].Kill);
		}
		RunQuietly(() => Process.Start("explorer"));
		// 置恢复提示标志并弹 Form3。
		_Issuer = true;
		RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming.Text = "你违规修改了注册表的禁止下载项！");
		RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming2.Text = "现在助手强制恢复！");
		RunQuietly(() => Visitor.PublishCandidate.Form3.Show());
	}

	/// <summary>
	/// 对指定目录挂一个 FileSystemWatcher，用于即时删除新建的高危文件。
	/// 桌面目录递归监控子目录，其余目录只监控本层。行为受两个注册表项控制：
	///   xiazai（禁止下载）：值为 "off" 时挂 Renamed（改名也删）；
	///   gaowei（高危模式）：值 != 1 时挂 Created/Changed（新建即删；
	///                       值为 1 表示"放行"，不挂删除钩子）。
	/// 副作用：读注册表 HKCU\Software\jfglzs；创建文件监视器。
	/// </summary>
	/// <param name="watchDirectory">要监控的目录路径。</param>
	private void MapCandidate(string watchDirectory)
	{
		if (Directory.Exists(watchDirectory))
		{
			// 监视该目录内所有文件的新建/修改/重命名。
			FileSystemWatcher fileSystemWatcher = new FileSystemWatcher();
			fileSystemWatcher.Path = watchDirectory;
			fileSystemWatcher.Filter = "*.*";
			// 桌面特殊处理：递归监控其所有子目录。
			if (Operators.CompareString(watchDirectory, Environment.GetFolderPath(Environment.SpecialFolder.Desktop), TextCompare: false) != 0)
			{
				fileSystemWatcher.IncludeSubdirectories = false;
			}
			else
			{
				fileSystemWatcher.IncludeSubdirectories = true;
			}
			fileSystemWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
			// 读取高危模式 gaowei（0=关 1=开 2=默认）。
			definition = Conversions.ToInteger(Val.NewCandidate(Registry.CurrentUser, "Software\\jfglzs", "gaowei", 2));
			// 读取禁止下载 xiazai（off = 未启用）。
			m_Facade = Conversions.ToString(Val.NewCandidate(Registry.CurrentUser, "Software\\jfglzs", "xiazai", "off"));
			if (Operators.CompareString(m_Facade, "off", TextCompare: false) == 0)
			{
				// xiazai=off：重命名也触发删除（VerifyCandidate）。
				fileSystemWatcher.Renamed += VerifyCandidate;
			}
			// gaowei != 1：新建/修改文件触发删除（CalcCandidate）。
			if (definition != 1)
			{
				fileSystemWatcher.Created += CalcCandidate;
				fileSystemWatcher.Changed += CalcCandidate;
			}
			// 开始监视。
			fileSystemWatcher.EnableRaisingEvents = true;
		}
	}

	/// <summary>
	/// Timer_youxi 触发（30s，禁止游戏强制恢复）。
	/// 检查 Chrome 的恐龙小游戏（AllowDinosaurEasterEgg）与 Edge 的冲浪游戏
	/// （AllowSurfGame）策略是否被设为 1；若被开启则立即写回 0 关闭、
	/// 结束 chrome/msedge 进程，弹 Form3 提示"违规修改了注册表的禁止游戏项，
	/// 现在助手强制恢复"。
	/// 副作用：读写注册表；杀进程；弹窗。
	/// </summary>
	private void WriteCandidate(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（读策略、写策略、
		// 杀进程各步相互独立），故经局部 RunQuietly 逐语句容错。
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
		// 读取 Chrome 恐龙小游戏允许开关（1 = 被学生开启）。
		int num = 0;
		RunQuietly(() => num = Conversions.ToInteger(Val.NewCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "AllowDinosaurEasterEgg", "")));
		// 读取 Edge 冲浪游戏允许开关（1 = 被学生开启）。
		int num2 = 0;
		RunQuietly(() => num2 = Conversions.ToInteger(Val.NewCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "AllowSurfGame", "")));
		// 两者都未开启（或读取失败按 0 处理）：复位提示标志即可。
		if (num == 0 && num2 == 0)
		{
			// 未被篡改：若此前弹出过恢复提示（schema=true）则关闭 Form3 并复位标志。
			if (schema)
			{
				RunQuietly(() => Visitor.PublishCandidate.Form3.Close());
			}
			schema = false;
			return;
		}
		// 检测到游戏策略被开启：写回关闭。
		// Chrome：关闭恐龙小游戏；Edge：关闭冲浪游戏。
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "AllowDinosaurEasterEgg", 0, RegistryValueKind.DWord));
		RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "AllowSurfGame", 0, RegistryValueKind.DWord));
		// 结束已打开的 chrome / msedge 进程。
		Process[] array = Process.GetProcessesByName("chrome");
		for (int i = 0; i < array.Length; i++)
		{
			RunQuietly(array[i].Kill);
		}
		Process[] array2 = Process.GetProcessesByName("msedge");
		for (int j = 0; j < array2.Length; j++)
		{
			RunQuietly(array2[j].Kill);
		}
		// 置恢复提示标志并弹 Form3。
		schema = true;
		RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming.Text = "你违规修改了注册表的禁止游戏项！");
		RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming2.Text = "现在助手强制恢复！");
		RunQuietly(() => Visitor.PublishCandidate.Form3.Show());
	}

	/// <summary>
	/// FileSystemWatcher.Renamed 处理：删除被改名成高危扩展名的文件。
	/// 命中 .zip/.rar/.7z/.arj/.exe/.com/.msi/.reg/.bat/.cmd/.vbs/.vbe/.scr/
	/// .dll/.ps1/.pif 时反复删除（最多 3 次，每次间隔 200ms），并弹 Form3
	/// 提示"本电脑禁止下载安装软件，再次操作会锁屏！"。
	/// 通过 BeginInvoke 切回 UI 线程处理。
	/// 副作用：删除磁盘文件；弹窗。
	/// </summary>
	private void VerifyCandidate(object sender, RenamedEventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（删除重试与弹窗
		// 各步相互独立），故经局部 RunQuietly 逐语句容错。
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
		// 非创建线程：切回 UI 线程再处理。
		if (base.InvokeRequired)
		{
			Action<object, RenamedEventArgs> action = VerifyCandidate;
			BeginInvoke(action, sender, e);
			return;
		}
		// 取新文件名扩展名（小写）。
		string text = null;
		RunQuietly(() => text = Path.GetExtension(e.Name).ToLower());
		// 命中高危扩展名清单（压缩包/可执行/脚本/注册表文件等）才删除。
		bool flag = false;
		RunQuietly(delegate
		{
			flag = (Operators.CompareString(text, ".zip", TextCompare: false) == 0) | (Operators.CompareString(text, ".rar", TextCompare: false) == 0) | (Operators.CompareString(text, ".7z", TextCompare: false) == 0) | (Operators.CompareString(text, ".arj", TextCompare: false) == 0) | (Operators.CompareString(text, ".exe", TextCompare: false) == 0) | (Operators.CompareString(text, ".com", TextCompare: false) == 0) | (Operators.CompareString(text, ".msi", TextCompare: false) == 0) | (Operators.CompareString(text, ".reg", TextCompare: false) == 0) | (Operators.CompareString(text, ".bat", TextCompare: false) == 0) | (Operators.CompareString(text, ".cmd", TextCompare: false) == 0) | (Operators.CompareString(text, ".vbs", TextCompare: false) == 0) | (Operators.CompareString(text, ".vbe", TextCompare: false) == 0) | (Operators.CompareString(text, ".scr", TextCompare: false) == 0) | (Operators.CompareString(text, ".dll", TextCompare: false) == 0) | (Operators.CompareString(text, ".ps1", TextCompare: false) == 0) | (Operators.CompareString(text, ".pif", TextCompare: false) == 0);
		});
		if (!flag)
		{
			return;
		}
		// 反复删除（最多 3 次，每次间隔 200ms，防文件被占用）。
		for (int i = 1; i <= 3; i++)
		{
			RunQuietly(() => File.Delete(e.FullPath));
			RunQuietly(() => Thread.Sleep(200));
		}
		// 弹窗提示（3 行说明 + 被删文件名）。
		RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming.Text = "本电脑禁止下载安装软件，再次操作会锁屏！");
		RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming2.Text = "如果确有需要，请老师来退出小助手。");
		RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming3.Text = "刚刚删除文件：" + e.FullPath);
		RunQuietly(() => Visitor.PublishCandidate.Form3.Show());
	}

	/// <summary>
	/// FileSystemWatcher.Created/Changed 处理（新建文件即删）：
	///   .exe/.com      —— 先杀同名进程再删；若同名的 .cpp/.cp 影子文件
	///                      存在且 gaowei=2（默认）或 gaowei=0（关）才删；
	///   .reg/.bat/.cmd/.vbs/.vbe/.scr/.dll/.ps1/.pif —— 反复删除（3 次）并计数；
	///   .msi           —— 除 Windows 自己的 config.msi 外一律删除；
	///   其他扩展名     —— 读文件头 2 字节判断是否为 PE（MZ），是则按
	///                      "exe 变相文件" 删除。
	/// 超时/异常时均回落到 Form3.Show 提示。通过 BeginInvoke 切回 UI 线程。
	/// 副作用：删除文件、杀进程；弹窗。
	/// </summary>
	private void CalcCandidate(object sender, FileSystemEventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（文件删除重试、
		// 杀进程、弹窗各步相互独立），故经局部 RunQuietly 逐语句容错。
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
		// 探测文件可访问性（路径非法等异常则本次跳过处理）。
		RunQuietly(delegate
		{
			new FileInfo(e.FullPath);
		});
		// 非创建线程：切回 UI 线程再处理。
		if (base.InvokeRequired)
		{
			Action<object, FileSystemEventArgs> action = CalcCandidate;
			BeginInvoke(action, sender, e);
			return;
		}
		// 取扩展名（小写）决定处理分支。
		string text = null;
		RunQuietly(() => text = Path.GetExtension(e.Name).ToLower());
		// 分支一：.exe / .com（可执行程序）。
		if (Operators.CompareString(text, ".exe", TextCompare: false) == 0 || Operators.CompareString(text, ".com", TextCompare: false) == 0)
		{
			// 构造"影子文件"名（.exe→.cpp  /  .com→.cp）。
			string text2 = ((Operators.CompareString(text, ".exe", TextCompare: false) == 0) ? Strings.Replace(e.FullPath, ".exe", ".cpp") : Strings.Replace(e.FullPath, ".com", ".cp"));
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(e.FullPath);
			// gaowei=0（关）一律删除；gaowei=2（默认）仅当同名 .cpp/.cp 影子
			// 文件不存在时删除；gaowei=1（开/放行）不删。
			if ((!File.Exists(text2) & (definition == 2)) | (definition == 0))
			{
				// 反复删除直到消失：先结束正在运行的同名 exe（主模块路径
				// 匹配则杀，MainModule 访问失败视为未命中），等 500ms 再删。
				do
				{
					Process[] array = Process.GetProcessesByName(fileNameWithoutExtension);
					for (int i = 0; i < array.Length; i++)
					{
						Process process = array[i];
						RunQuietly(delegate
						{
							if (Operators.CompareString(process.MainModule.FileName.ToLower(), e.FullPath.ToLower(), TextCompare: false) == 0)
							{
								process.Kill();
							}
						});
					}
					RunQuietly(() => Thread.Sleep(500));
					RunQuietly(() => File.SetAttributes(e.FullPath, FileAttributes.Normal));
					RunQuietly(() => File.Delete(e.FullPath));
				}
				while (File.Exists(e.FullPath));
				// 弹窗提示。
				RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming.Text = "本电脑禁止创建新的exe文件，再次操作会锁屏！");
				RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming2.Text = "老师请先退出小助手，重新安装软件。你也可重新设置：允许（不建议）");
				RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming3.Text = "刚刚删除文件：" + e.FullPath);
				RunQuietly(() => Visitor.PublishCandidate.Form3.Show());
			}
			return;
		}
		// 分支二：reg/bat/cmd/vbs/vbe/scr/dll/ps1/pif 等高危文件。
		if (Operators.CompareString(text, ".reg", TextCompare: false) == 0 || Operators.CompareString(text, ".bat", TextCompare: false) == 0 || Operators.CompareString(text, ".cmd", TextCompare: false) == 0 || Operators.CompareString(text, ".vbs", TextCompare: false) == 0 || Operators.CompareString(text, ".vbe", TextCompare: false) == 0 || Operators.CompareString(text, ".scr", TextCompare: false) == 0 || Operators.CompareString(text, ".dll", TextCompare: false) == 0 || Operators.CompareString(text, ".ps1", TextCompare: false) == 0 || Operators.CompareString(text, ".pif", TextCompare: false) == 0)
		{
			// 反复删除（最多 3 次，每次间隔 200ms），并累计删除次数。
			for (int j = 1; j <= 3; j++)
			{
				RunQuietly(() => File.SetAttributes(e.FullPath, FileAttributes.Normal));
				RunQuietly(() => File.Delete(e.FullPath));
				RunQuietly(() => Thread.Sleep(200));
			}
			RunQuietly(() => attr++);
			// 弹窗提示。
			RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming.Text = "本电脑禁止创建新的reg、bat等高危文件，再次操作会锁屏！");
			RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming2.Text = "老师请先退出小助手，重新安装软件。你也可重新设置：允许（不建议）");
			RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming3.Text = "刚刚删除文件：" + e.FullPath);
			RunQuietly(() => Visitor.PublishCandidate.Form3.Show());
			return;
		}
		// 分支三：.msi 安装包（Windows 系统自身的 config.msi 目录放行）。
		if (Operators.CompareString(text, ".msi", TextCompare: false) == 0)
		{
			if (Strings.InStr(Strings.LCase(e.FullPath), "config.msi") == 0)
			{
				// 反复删除（最多 3 次）。
				for (int k = 1; k <= 3; k++)
				{
					RunQuietly(() => File.SetAttributes(e.FullPath, FileAttributes.Normal));
					RunQuietly(() => File.Delete(e.FullPath));
					RunQuietly(() => Thread.Sleep(200));
				}
				// 弹窗提示。
				RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming.Text = "本电脑禁止创建新的msi等高危文件！");
				RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming2.Text = "老师请先退出小助手，重新安装软件。你也可重新设置：允许（不建议）");
				RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming3.Text = "刚刚删除文件：" + e.FullPath);
				RunQuietly(() => Visitor.PublishCandidate.Form3.Show());
			}
			return;
		}
		// 分支四：其余扩展名 —— 等待写入完成后读文件头 2 字节判断是否为
		// PE（MZ），是则按"exe/dll 变相文件"删除。
		RunQuietly(() => Thread.Sleep(500));
		bool flag = false;
		RunQuietly(delegate
		{
			// 读取文件头 2 字节，判断是否为 PE 可执行文件（MZ）。
			using (FileStream fileStream = new FileStream(e.FullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				byte[] array2 = new byte[2];
				fileStream.Read(array2, 0, 2);
				flag = (array2[0] == 77) & (array2[1] == 90);
			}
		});
		if (!flag)
		{
			return;
		}
		// 反复删除直到消失：先杀同名进程（MainModule 路径匹配），再清只读
		// 属性后删除，等 200ms；文件仍在则重新杀进程重试。
		string fileName = Path.GetFileName(e.FullPath);
		do
		{
			Process[] array3 = Process.GetProcessesByName(fileName);
			for (int l = 0; l < array3.Length; l++)
			{
				Process process2 = array3[l];
				RunQuietly(delegate
				{
					if (Operators.CompareString(process2.MainModule.FileName.ToLower(), e.FullPath.ToLower(), TextCompare: false) == 0)
					{
						process2.Kill();
					}
				});
			}
			RunQuietly(() => File.SetAttributes(e.FullPath, FileAttributes.Normal));
			RunQuietly(() => File.Delete(e.FullPath));
			RunQuietly(() => Thread.Sleep(200));
		}
		while (File.Exists(e.FullPath));
		// 弹窗提示。
		RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming.Text = "本电脑禁止创建新的exe、dll变相文件，再次操作会锁屏！");
		RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming2.Text = "老师请先退出小助手，重新安装软件。你也可重新设置：允许（不建议）");
		RunQuietly(() => Visitor.PublishCandidate.Form3.shuoming3.Text = "刚刚删除文件：" + e.FullPath);
		RunQuietly(() => Visitor.PublishCandidate.Form3.Show());
	}

	/// <summary>
	/// Form1.Load 主入口（启动编排 + 自我持久化）。流程：
	///   1. 隐藏窗体，读取 Run 启动项 "prozs" 得到自身副本目录（去尾部 exe 名），
	///      存入 Val._Algo 供全工程定位兄弟程序（jfglzsn/about 等）；
	///   2. 用当前日期随机派生一组"伪随机"副本名（月份×日 的取模与 Rnd 生成）；
	///   3. 若已从 "C:\Program Files (x86)" 副本运行（StartupPath 含该目录）：
	///        - usb_jianche=on → 把 usbstor 服务 Start 写成 4（禁用 USB 存储），
	///          4 个 ControlSet 全部写；
	///        - xiazai≠off → 写回全套浏览器禁止下载策略并启用 Timer_jzxz；
	///        - 对所有本地盘/下载/桌面/我的文档/360 下载目录挂 FileSystemWatcher
	///          （MapCandidate）；
	///   4. 若未从该目录运行（首次运行/被改路径）：
	///        - 隐藏托盘图标，把自身 przs.exe 复制为随机名隐藏副本
	///          （目录加文件都设 Hidden|System）后启动副本并退出本进程。
	/// 副作用：读写注册表；读写复制文件、设隐藏系统属性；启动进程；结束本进程。
	/// </summary>
	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void FlushCandidate(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（读注册表、写策略、
		// 挂监视、复制文件各步相互独立），故经局部 RunQuietly 逐语句容错。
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
		// 隐藏主窗体（全后台驻留）。
		RunQuietly(() => Hide());
		// 读 HKLM\...\Run\prozs 启动项（64 位视图；没有则回退 WOW6432Node）。
		object objectValue = null;
		RunQuietly(() => objectValue = RuntimeHelpers.GetObjectValue(Val.NewCandidate(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", "")));
		if (objectValue == null || Operators.ConditionalCompareObjectEqual(objectValue, "", TextCompare: false))
		{
			RunQuietly(() => objectValue = RuntimeHelpers.GetObjectValue(Val.NewCandidate(Registry.LocalMachine, "SOFTWARE\\WOW6432NODE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", "")));
		}
		// 启动项值是"副本目录\副本名.exe"，去掉末尾 9 字符（副本名+.exe）即得
		// Val._Algo（副本目录，供全工程定位兄弟程序 jfglzsn/about 等）。
		RunQuietly(() => Val._Algo = Strings.Mid(Conversions.ToString(objectValue), 1, Strings.Len(RuntimeHelpers.GetObjectValue(objectValue)) - 9));
		// 以"月×日"为随机种子派生副本名：4 组取模数决定两套 4 字母拼法。
		int num = DateAndTime.Month(DateAndTime.Now) * DateAndTime.Day(DateAndTime.Now);
		int num2 = unchecked(num % 7);
		int num3 = unchecked(num % 9);
		int num4 = unchecked(num % 5);
		int num5 = unchecked(num % 3);
		string text;
		if (num % 2 != 0)
		{
			// 种子为奇数：97/98/101/99 为主拼出 4 个字母（a..i 区间）。
			text = Conversions.ToString(Strings.Chr(97 + num3)) + Conversions.ToString(Strings.Chr(98 + num2)) + Conversions.ToString(Strings.Chr(101 + num5)) + Conversions.ToString(Strings.Chr(99 + num4));
		}
		else
		{
			// 种子为偶数：换一种顺序拼出 4 个字母。
			text = Conversions.ToString(Strings.Chr(97 + num2)) + Conversions.ToString(Strings.Chr(98 + num3)) + Conversions.ToString(Strings.Chr(101 + num4)) + Conversions.ToString(Strings.Chr(99 + num5));
		}
		// 第一次试算名字（随后被 Rnd 重算覆盖）。
		_Container = text;
		iterator = text + ".exe";
		// 用月×日为种子的 Rnd 造一个 3~30 万的随机数，逐位映射成 'i'~'r'
		// 小写字母，取 5 位组成最终副本名。
		VBMath.Randomize(num);
		long num6 = (long)Math.Round((double)VBMath.Rnd() * 100000.0 * 3.0 + 1.0);
		string text2 = "";
		for (int i = 1; i <= 5; i++)
		{
			long num7 = unchecked(num6 % 10L) + 105L;
			text2 = Conversions.ToString(Strings.Chr((int)num7)) + text2;
			num6 = unchecked(num6 / 10L);
		}
		_Container = text2;
		iterator = text2 + ".exe";
		// 副本所在目录："C:\Program Files (x86)\" + 名称中 2~5 位；窗体标题取前 3 位。
		string text3 = "C:\\Program Files (x86)\\" + Strings.Mid(text2, 2, 4);
		RunQuietly(() => Text = Strings.Mid(text2, 1, 3));
		// 已从副本目录运行时走监控分支，否则走自复制启动分支。
		if (Strings.InStr(Application.StartupPath, "C:\\Program Files (x86)") != 0)
		{
			// ===== 已从副本目录运行：按注册表开关恢复/维持监控 =====
			// usb_jianche=on：禁用 USB 存储驱动（Start=4，4 套 ControlSet 全写，
			// 当前已为 4 则跳过；读取失败按未禁用处理）。
			string text4 = Conversions.ToString(Val.NewCandidate(Registry.CurrentUser, "Software\\jfglzs", "usb_jianche", ""));
			if (Operators.CompareString(text4, "on", TextCompare: false) == 0)
			{
				object objectValue2 = RuntimeHelpers.GetObjectValue(Val.NewCandidate(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\usbstor", "Start", ""));
				if (Operators.ConditionalCompareObjectNotEqual(objectValue2, 4, TextCompare: false))
				{
					// Start=4 表示禁用 usbstor 驱动（禁 USB 存储设备）。
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord));
					// 4 套 ControlSet 全部改写，防止启动配置恢复。
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SYSTEM\\ControlSet001\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord));
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SYSTEM\\ControlSet002\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord));
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SYSTEM\\ControlSet003\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord));
				}
			}
			// xiazai=off 之外的值：确保浏览器"禁止下载"策略就位（Chrome 未写好
			// DownloadRestrictions=3 时整套重写），并开启 5s 强制恢复定时器。
			m_Facade = Conversions.ToString(Val.NewCandidate(Registry.CurrentUser, "Software\\jfglzs", "xiazai", "off"));
			if (Operators.CompareString(m_Facade, "off", TextCompare: false) != 0)
			{
				object objectValue3 = RuntimeHelpers.GetObjectValue(Val.NewCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DownloadRestrictions", ""));
				if (Operators.ConditionalCompareObjectNotEqual(objectValue3, 3, TextCompare: false))
				{
					// IE：1803=3 禁用下载、2200=1 不允许文件下载、NoBrowserSaveAs=1 禁另存为。
					RunQuietly(() => Val.CalculateCandidate(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "1803", 3, RegistryValueKind.DWord));
					RunQuietly(() => Val.CalculateCandidate(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "2200", 1, RegistryValueKind.DWord));
					RunQuietly(() => Val.CalculateCandidate(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Internet Explorer\\Restrictions", "NoBrowserSaveAs", 1, RegistryValueKind.DWord));
					// Edge 策略：下载限制=3、禁另存为、禁开发者工具。
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DownloadRestrictions", 3, RegistryValueKind.DWord));
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "SaveAs", 0, RegistryValueKind.DWord));
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DeveloperToolsAvailability", 2, RegistryValueKind.DWord));
					// Chrome 策略：下载限制=3、禁另存为、禁开发者工具。
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DownloadRestrictions", 3, RegistryValueKind.DWord));
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "SaveAs", 0, RegistryValueKind.DWord));
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DeveloperToolsAvailability", 2, RegistryValueKind.DWord));
					// Firefox 策略：禁下载、阻止关于下载页、禁开发者工具。
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "DisableDownloads", 1, RegistryValueKind.DWord));
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "BlockAboutDownloads", 1, RegistryValueKind.DWord));
					RunQuietly(() => Val.CalculateCandidate(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "DeveloperToolsAvailability", 2, RegistryValueKind.DWord));
					// 开启 5s 定时器持续强制恢复以上策略。
					Timer_jzxz.Enabled = true;
				}
			}
			// 对用户"下载"、桌面、"我的文档"及所有盘符根目录挂文件监视。
			MapCandidate("C:\\Users\\" + Environment.UserName + "\\Downloads");
			MapCandidate(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
			MapCandidate(Environment.GetFolderPath(Environment.SpecialFolder.Personal));
			string[] logicalDrives = Environment.GetLogicalDrives();
			foreach (string text5 in logicalDrives)
			{
				MapCandidate(text5);
			}
			// 依次探测各盘下 360 安全浏览器下载目录（d→e→f→c 第一个存在的）。
			string text6 = "";
			if (Directory.Exists("d:\\" + Val._Status))
			{
				text6 = "d:\\" + Val._Status;
			}
			else if (Directory.Exists("e:\\" + Val._Status))
			{
				text6 = "e:\\" + Val._Status;
			}
			else if (Directory.Exists("f:\\" + Val._Status))
			{
				text6 = "f:\\" + Val._Status;
			}
			else if (Directory.Exists("c:\\" + Val._Status))
			{
				text6 = "c:\\" + Val._Status;
			}
			if (text6 != "")
			{
				// 存在则对该 360 下载目录也挂监视。
				MapCandidate(text6);
			}
			// m_Publisher（360 极速浏览器下载）目录同理，逐盘探测。
			string text7 = "";
			if (Directory.Exists("d:\\" + Val.m_Publisher))
			{
				text7 = "d:\\" + Val.m_Publisher;
			}
			else if (Directory.Exists("e:\\" + Val.m_Publisher))
			{
				text7 = "e:\\" + Val.m_Publisher;
			}
			else if (Directory.Exists("f:\\" + Val.m_Publisher))
			{
				text7 = "f:\\" + Val.m_Publisher;
			}
			else if (Directory.Exists("c:\\" + Val.m_Publisher))
			{
				text7 = "c:\\" + Val.m_Publisher;
			}
			if (text7 != "")
			{
				MapCandidate(text7);
			}
			// D 盘 ChromeCoreDownloads（浏览器内核下载目录）。
			if (Directory.Exists("D:\\ChromeCoreDownloads"))
			{
				MapCandidate("D:\\ChromeCoreDownloads");
			}
			// 最后挂 .NET Framework 目录（防拷贝 PE 绕过）。
			if (Directory.Exists("C:\\Windows\\Microsoft.NET\\Framework\\v4.0.30319"))
			{
				MapCandidate("C:\\Windows\\Microsoft.NET\\Framework\\v4.0.30319");
			}
			return;
		}
		// ===== 首次运行/路径被篡改：隐藏托盘图标，自复制为随机名隐藏副本 =====
		RunQuietly(() => NotifyIcon1.Visible = false);
		// 确保副本目录存在。
		if (!Directory.Exists(text3))
		{
			RunQuietly(() => Directory.CreateDirectory(text3));
		}
		// 清理旧副本（先清隐藏/系统属性再删）。
		RunQuietly(() => File.SetAttributes(text3 + "\\" + iterator, FileAttributes.Normal));
		RunQuietly(() => File.Delete(text3 + "\\" + iterator));
		// 把自身 przs.exe 复制为随机名副本。
		RunQuietly(() => File.Copy(Application.StartupPath + "\\przs.exe", text3 + "\\" + iterator, overwrite: true));
		// 副本目录整个标记为隐藏+系统属性。
		RunQuietly(delegate
		{
			File.SetAttributes(text3, File.GetAttributes(text3) | FileAttributes.Hidden | FileAttributes.System);
		});
		// 副本文件同样加隐藏+系统属性。
		RunQuietly(delegate
		{
			File.SetAttributes(text3 + "\\" + iterator, File.GetAttributes(text3 + "\\" + iterator) | FileAttributes.Hidden | FileAttributes.System);
		});
		// 副本未运行（检测异常按未运行处理）则启动它，随后结束本进程。
		bool flag = false;
		RunQuietly(() => flag = EnableCandidate(_Container));
		if (!flag)
		{
			RunQuietly(() => Process.Start(text3 + "\\" + iterator));
		}
		ProjectData.EndApp();
	}

	/// <summary>
	/// 托盘图标 NotifyIcon1 单击事件：启动主目录下 about.exe（管理端入口）。
	/// </summary>
	private void InsertCandidate(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：启动失败静默跳过。
		try
		{
			// 启动主目录下 about.exe（管理端入口）。
			Process.Start(Conversions.ToString(Operators.ConcatenateObject(Val._Algo, "\\about.exe")));
		}
		catch
		{
		}
	}

	/// <summary>
	/// 判断指定进程名是否已有实例在运行（用于防重复启动副本）。
	/// </summary>
	/// <param name="processName">要检测的进程名（不带 .exe）。</param>
	private bool EnableCandidate(string processName)
	{
		if (Process.GetProcessesByName(processName).Length <= 0)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	/// <summary>
	/// 设计器自动生成的释放逻辑：释放组件容器 worker。
	/// </summary>
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && worker != null)
			{
				worker.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[DebuggerStepThrough]
	/// <summary>
	/// 设计器等价物（替代 InitializeComponent）：创建组件、按设计文件读图标/文字、
	/// 设定各 Timer 的启动状态与间隔（主控 10s / 兜底 1s / 守护 3s / hosts 15s /
	/// 下载 5s / 游戏 30s），并隐藏窗口到任务栏。
	/// </summary>
	private void ReflectCandidate()
	{
		worker = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Form1));
		NotifyIcon1 = new NotifyIcon(worker);
		Splitter1 = new Splitter();
		Timer_main = new System.Windows.Forms.Timer(worker);
		Timer2 = new System.Windows.Forms.Timer(worker);
		Timer1 = new System.Windows.Forms.Timer(worker);
		Timer4 = new System.Windows.Forms.Timer(worker);
		Timer_jianchahosts = new System.Windows.Forms.Timer(worker);
		Timer_jzxz = new System.Windows.Forms.Timer(worker);
		Timer_youxi = new System.Windows.Forms.Timer(worker);
		SuspendLayout();
		NotifyIcon1.Icon = (Icon)componentResourceManager.GetObject("NotifyIcon1.Icon");
		NotifyIcon1.Text = "学生机房管理助手";
		NotifyIcon1.Visible = true;
		Splitter1.Location = new Point(0, 0);
		Splitter1.Name = "Splitter1";
		Splitter1.Size = new Size(3, 471);
		Splitter1.TabIndex = 7;
		Splitter1.TabStop = false;
		Timer_main.Enabled = true;
		Timer_main.Interval = 10000;
		Timer2.Interval = 1000;
		Timer1.Interval = 3000;
		Timer4.Interval = 1000;
		Timer_jianchahosts.Enabled = true;
		Timer_jianchahosts.Interval = 15000;
		Timer_jzxz.Interval = 5000;
		Timer_youxi.Interval = 30000;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = SystemColors.ButtonHighlight;
		base.ClientSize = new Size(676, 471);
		base.Controls.Add(Splitter1);
		base.FormBorderStyle = FormBorderStyle.None;
		base.HelpButton = true;
		base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		base.Name = "Form1";
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "word";
		base.WindowState = FormWindowState.Minimized;
		ResumeLayout(performLayout: false);
	}
}

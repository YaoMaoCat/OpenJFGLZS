// =============================================================================
// Form3.cs —— about.exe 的密码操作窗体（退出监控/恢复系统）
//
// 密码门窗体：输入管理员密码（SHA256(pwd+"bfdshgs") 与 HKCU\Software\n 比对），
// 成功后执行"彻底退出监控"流程：
//  - 结束本套件监控进程（zmserv 守护服务、jfglzsn 主进程、伪装随机名进程），
//  - 把 usbstor 服务启动类型恢复为 3（手动，即允许 U 盘），
//  - 放开 IE 下载限制（Zone\3 1803/2200、NoBrowserSaveAs），
//  - 放开 Edge/Chrome/Firefox 的下载/开发者工具策略并清掉浏览器内存中残留进程。
// 由于要清理服务与多种浏览器进程，流程较长；ILSpy goto 状态机属反编译产物。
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
using about.Internal;

namespace WindowsApplication1;

[DesignerGenerated]
// 密码操作窗体（退出监控/恢复系统），见文件头注释。
public class Form3 : Form
{
	// 设计器组件容器：管理组件生命周期（资源释放）。
	private IContainer m_RegistryWrapper;

	[AccessedThroughProperty("Label1")]
	[CompilerGenerated]
	// 提示标签：校验结果（"密码不正确…"/空）。
	private Label indexerWrapper;

	[CompilerGenerated]
	[AccessedThroughProperty("Label3")]
	// 提示标签："输入小助手密码："。
	private Label mapWrapper;

	[CompilerGenerated]
	[AccessedThroughProperty("TextBox1")]
	// 密码输入框：PasswordChar=* 掩码显示。
	private TextBox m_PrinterWrapper;

	[CompilerGenerated]
	[AccessedThroughProperty("Button1")]
	// 确认按钮："退出(需10秒)"。
	private Button _WorkerWrapper;

	// 校验提示标签属性（Label1，设计器样板）。
	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return indexerWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			indexerWrapper = value;
		}
	}

	// 输入提示标签属性（Label3，设计器样板）。
	internal virtual Label Label3
	{
		[CompilerGenerated]
		get
		{
			return mapWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			mapWrapper = value;
		}
	}

	// 密码输入框属性（TextBox1，设计器样板）。
	internal virtual TextBox TextBox1
	{
		[CompilerGenerated]
		get
		{
			return m_PrinterWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_PrinterWrapper = value;
		}
	}

	// 确认按钮属性：Click 事件 Hook（处理见 QueryRepository）。
	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return _WorkerWrapper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = QueryRepository;
			Button button = _WorkerWrapper;
			if (button != null)
			{
				button.Click -= value2;
			}
			_WorkerWrapper = value;
			button = _WorkerWrapper;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	// 操作说明标签属性（Label2，设计器样板）。
	[field: AccessedThroughProperty("Label2")]
	internal virtual Label Label2
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	// 构造：初始化设计器控件（事件 Hook 由控件属性 setter 隐式注册）。
	public Form3()
	{
		ChangeRepository();
	}

	// 资源释放：释放设计器组件容器（标准 WinForms Dispose 样板）。
	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_RegistryWrapper != null)
			{
				m_RegistryWrapper.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[DebuggerStepThrough]
	private void ChangeRepository()
	{
		// —— 设计器初始化：创建控件实例 ——
		Label1 = new Label();
		Label3 = new Label();
		TextBox1 = new TextBox();
		Button1 = new Button();
		Label2 = new Label();
		SuspendLayout();
		// —— 控件外观与位置 ——
		Label1.AutoSize = true;
		Label1.ForeColor = Color.Red;
		Label1.Location = new Point(56, 112);
		Label1.Name = "Label1";
		Label1.Size = new Size(0, 12);
		Label1.TabIndex = 19;
		Label3.AutoSize = true;
		Label3.Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label3.ForeColor = Color.DarkRed;
		Label3.Location = new Point(37, 46);
		Label3.Name = "Label3";
		Label3.Size = new Size(119, 14);
		Label3.TabIndex = 18;
		Label3.Text = "输入小助手密码：";
		TextBox1.Location = new Point(172, 42);
		TextBox1.Name = "TextBox1";
		TextBox1.PasswordChar = '*';
		TextBox1.Size = new Size(104, 21);
		TextBox1.TabIndex = 17;
		Button1.Location = new Point(294, 39);
		Button1.Name = "Button1";
		Button1.Size = new Size(96, 27);
		Button1.TabIndex = 16;
		Button1.Text = "退出(需10秒)";
		Button1.UseVisualStyleBackColor = true;
		Label2.AutoSize = true;
		Label2.Location = new Point(38, 87);
		Label2.Name = "Label2";
		Label2.Size = new Size(287, 12);
		Label2.TabIndex = 21;
		Label2.Text = "注：用密码退出后可使用U盘、下载文件，停止监控。";
		// —— 窗体整体属性 ——
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(417, 181);
		base.Controls.Add(Label2);
		base.Controls.Add(Label1);
		base.Controls.Add(Label3);
		base.Controls.Add(TextBox1);
		base.Controls.Add(Button1);
		base.Name = "Form3";
		Text = "退出程序";
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	// 确认按钮点击：密码门 + 启动"退出监控"流程。
	// 1) 输入长度 < 6 → 提示"密码应该是6位以上的字母或数字…"并清空；
	// 2) 对输入做 SHA256(明文+"bfdshgs")，与 HKCU\Software\n 比对，不一致提示重输；
	// 3) 正确后：禁用按钮 → 恢复 usbstor 服务为手动(Start=3，允许U盘)
	//    → 重启 explorer → 结束监控（见 ValidateRepository）→ 恢复浏览器下载
	//    限制（见 RunRepository）。
	// 副作用：读/写注册表、结束/启动进程、改界面状态。
	private void QueryRepository(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（4 套 ControlSet 的
		// usbstor 写入相互独立），故经局部 RunQuietly 逐语句容错。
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
		// 长度下限校验：密码至少 6 位，不达标提示并清空。
		if (Strings.Len(TextBox1.Text) < 6)
		{
			Label1.Text = "密码应该是6位以上的字母或数字，请重新输入！";
			TextBox1.Text = "";
			return;
		}
		// 对输入做 SHA256(明文+"bfdshgs") 得到期望哈希，
		// 与已存储的密码哈希（HKCU\Software\n）比对。
		string left = ModelWrapper.PostRepository(Strings.Trim(TextBox1.Text));
		string right = Conversions.ToString(ModelWrapper.ComputeRepository(Registry.CurrentUser, "Software", "n", ""));
		if (Operators.CompareString(left, right, TextCompare: false) != 0)
		{
			// 哈希不匹配：提示重输并清空。
			Label1.Text = "密码不正确，请重新输入！";
			TextBox1.Text = "";
			return;
		}
		// 密码正确：禁用按钮防止重复触发，进入退出流程。
		Button1.Enabled = false;
		Label1.Text = "";
		// 结束监控进程（zmserv/jfglzsn/伪装进程，见 ValidateRepository）。
		ValidateRepository();
		// 放开浏览器下载限制（见 RunRepository）。
		RunRepository();
		// 恢复 usbstor 服务启动类型为 3(手动)：允许使用 U 盘。
		// 依次覆盖 CurrentControlSet 与 ControlSet001~003 四套配置。
		RunQuietly(() => ModelWrapper.DefineRepository(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord));
		RunQuietly(() => ModelWrapper.DefineRepository(Registry.LocalMachine, "SYSTEM\\ControlSet001\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord));
		RunQuietly(() => ModelWrapper.DefineRepository(Registry.LocalMachine, "SYSTEM\\ControlSet002\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord));
		RunQuietly(() => ModelWrapper.DefineRepository(Registry.LocalMachine, "SYSTEM\\ControlSet003\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord));
		// 杀光 explorer 再重启桌面（使策略生效）。
		Process[] processesByName = Process.GetProcessesByName("explorer");
		for (int i = 0; i < processesByName.Length; i++)
		{
			RunQuietly(processesByName[i].Kill);
		}
		RunQuietly(() => Process.Start("explorer.exe"));
	}

	// 进程存在性判断：指定进程名是否在运行。
	// 副作用：无。
	private bool TestRepository(string processName)
	{
		if (Process.GetProcessesByName(processName).Length <= 0)
		{
			return false;
		}
		return true;
	}

	// 结束监控进程：把 zmserv 守护服务 / jfglzsn 主进程 / 随机伪装名进程全部结束，
	// 并放开 cmd 限制（DisableCMD=0），最后校验是否全部退出成功。
	// 细节：
	// 1) 先杀伪装进程与 jfglzsn；
	// 2) 扫描所有进程，杀掉进程名每个字符 ASCII 落在 [100~109]（num5=10*10+2）区间的
	//    "可疑随机名进程"（即套件的隐藏副本，字符区间推断自 WriteRepository 的生成算法）；
	// 3) HKCU\...\System 的 DisableCMD 置 0 放开 cmd；
	// 4) net stop zmserv 停守护服务并杀其进程，重复一轮；
	// 5) 最终 jfglzsn 与伪装进程都不在运行才算成功，否则弹窗提示重启。
	// 副作用：杀进程、写注册表、执行 net stop、弹 MsgBox、关闭窗体。
	private void ValidateRepository()
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（杀进程/停服务/写
		// 策略各步相互独立），故经局部 RunQuietly 逐语句容错。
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
		Button1.Enabled = false;
		// 守护服务进程名（zmserv，set 安装的服务）、随机伪装基名（Form1
		// WriteRepository 生成）与主监控进程名（jfglzsn）。
		string processName = "zmserv";
		string processName2 = Conversions.ToString(ModelWrapper._FacadeWrapper);
		string processName3 = "jfglzsn";
		// 第一轮：先杀伪装进程，再杀 jfglzsn，循环直到两者都清空（等进程退出）。
		Process[] processesByName;
		Process[] processesByName2;
		do
		{
			processesByName = Process.GetProcessesByName(processName2);
			if (processesByName.Length != 0)
			{
				processesByName[0].Kill();
			}
			processesByName2 = Process.GetProcessesByName(processName3);
			if (processesByName2.Length != 0)
			{
				processesByName2[0].Kill();
			}
		}
		while (processesByName.Length != 0 || processesByName2.Length != 0);
		// 字符匹配下界：num5=10*10+2=102（'f' 起），上界 102+9=111（'o' 止）。
		int num5 = 10 * 10 + 2;
		// 遍历全部进程，杀“进程名字符全落在 [f~o]”的疑似伪装副本
		// （进程名长度 <4 的跳过，避免误杀系统短进程名）。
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
				RunQuietly(process.Kill);
			}
		}
		// 放开 cmd 限制策略（DisableCMD=0 允许 cmd）。
		RunQuietly(() => ModelWrapper.DefineRepository(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord));
		// 停掉守护服务 zmserv（隐藏窗口等待执行完），等 3 秒让其完全退出。
		RunQuietly(() => Interaction.Shell("net stop zmserv", AppWinStyle.Hide, Wait: true));
		RunQuietly(() => Thread.Sleep(3000));
		// 若 zmserv 进程仍在则强杀。
		RunQuietly(delegate
		{
			Process[] array = Process.GetProcessesByName(processName);
			if (array.Length != 0)
			{
				array[0].Kill();
			}
		});
		// 第二轮：再清一遍伪装进程与 jfglzsn（防止退出期间被重新拉起）。
		do
		{
			processesByName = Process.GetProcessesByName(processName2);
			if (processesByName.Length != 0)
			{
				processesByName[0].Kill();
			}
			processesByName2 = Process.GetProcessesByName(processName3);
			if (processesByName2.Length != 0)
			{
				processesByName2[0].Kill();
			}
		}
		while (processesByName.Length != 0 || processesByName2.Length != 0);
		// 再停一次 zmserv 服务并等待 2 秒。
		RunQuietly(() => Interaction.Shell("net stop zmserv", AppWinStyle.Hide, Wait: true));
		RunQuietly(() => Thread.Sleep(2000));
		// 终验：jfglzsn 与伪装进程都不在运行才算成功；仍存在则提示失败并
		// 重新启用按钮（可重试），成功则提示后关闭退出窗体。
		if (TestRepository("jfglzsn") || TestRepository(Conversions.ToString(ModelWrapper._FacadeWrapper)))
		{
			Interaction.MsgBox("退出程序不成功！请重新执行退出程序命令或重启电脑");
			Button1.Enabled = true;
			return;
		}
		Interaction.MsgBox("退出程序成功！");
		Close();
	}

	// 恢复浏览器下载限制并清残留进程。
	// 注册表策略：把 IE/Edge/Chrome/Firefox 的下载封禁策略全部放开
	// （见 docs/02 przs.exe 下载封锁对应键），并杀掉已开的浏览器进程使其重载策略。
	// - IE：Internet Settings Zones\3 的 1803(下载)/2200(保存) 置 0，
	//       NoBrowserSaveAs 置 0；
	// - Edge / Chrome：DownloadRestrictions=0（0=不限）、SaveAs=1（允许另存）、
	//       DeveloperToolsAvailability=0（放开 F12）；
	// - Firefox：DisableDownloads=0、BlockAboutDownloads=0、DeveloperToolsAvailability=0。
	// 副作用：写 HKLM/HKCU 策略注册表；结束 chrome/msedge/firefox/iexplorer 进程。
	private void RunRepository()
	{
		// —— IE 内核下载/保存限制放开 ——
		ModelWrapper.DefineRepository(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "1803", 0, RegistryValueKind.DWord);
		ModelWrapper.DefineRepository(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "2200", 0, RegistryValueKind.DWord);
		ModelWrapper.DefineRepository(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Internet Explorer\\Restrictions", "NoBrowserSaveAs", 0, RegistryValueKind.DWord);
		// —— Edge 下载/另存/开发者工具策略放开 ——
		ModelWrapper.DefineRepository(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DownloadRestrictions", 0, RegistryValueKind.DWord);
		ModelWrapper.DefineRepository(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "SaveAs", 1, RegistryValueKind.DWord);
		ModelWrapper.DefineRepository(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DeveloperToolsAvailability", 0, RegistryValueKind.DWord);
		// —— Chrome 下载/另存/开发者工具策略放开 ——
		ModelWrapper.DefineRepository(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DownloadRestrictions", 0, RegistryValueKind.DWord);
		ModelWrapper.DefineRepository(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "SaveAs", 1, RegistryValueKind.DWord);
		ModelWrapper.DefineRepository(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DeveloperToolsAvailability", 0, RegistryValueKind.DWord);
		// —— Firefox 禁用下载/封面板/开发者工具策略放开 ——
		ModelWrapper.DefineRepository(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "DisableDownloads", 0, RegistryValueKind.DWord);
		ModelWrapper.DefineRepository(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "BlockAboutDownloads", 0, RegistryValueKind.DWord);
		ModelWrapper.DefineRepository(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "DeveloperToolsAvailability", 0, RegistryValueKind.DWord);
		// —— 结束各内置浏览器进程，使其退出后重启加载新策略 ——
		Process[] processesByName = Process.GetProcessesByName("chrome");
		checked
		{
			for (int i = 0; i < processesByName.Length; i++)
			{
				processesByName[i].Kill();
			}
			Process[] processesByName2 = Process.GetProcessesByName("msedge");
			for (int j = 0; j < processesByName2.Length; j++)
			{
				processesByName2[j].Kill();
			}
			Process[] processesByName3 = Process.GetProcessesByName("firefox");
			for (int k = 0; k < processesByName3.Length; k++)
			{
				processesByName3[k].Kill();
			}
			Process[] processesByName4 = Process.GetProcessesByName("iexplorer");
			for (int l = 0; l < processesByName4.Length; l++)
			{
				processesByName4[l].Kill();
			}
		}
	}

	// 机器码计算：取 COMPUTERNAME 末字符的 ASCII 码作为本机标识。
	// 环境变量缺失时返回 88（'X'）作兜底。
	// 副作用：无（只读环境变量）。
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

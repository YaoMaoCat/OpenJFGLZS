// =============================================================================
// ProcessMonitorService.cs —— zmserv.exe 的入口与 Windows 服务主体
//
// 本文件定义整个守护服务的生命周期：启动、定时巡检、强制关机。
// 作为后台看门狗，每 5 秒检查 jfglzsn 主程序是否存活，若连续
// 16 次（约 80 秒）检测不到，则通过内核函数 RtlAdjustPrivilege
// 提权后调用 NtShutdownSystem 强制关机，确保被终止的监控无法绕过。
// =============================================================================

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Timers;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace zmserv;

/// <summary>
/// Windows 服务类：机房监控守护进程，负责巡检 jfglzsn 主程序并执行强制关机。
/// 对应原 VB.NET 的 Service1，由 sc 或 set 以服务方式安装运行。
/// </summary>
[DesignerGenerated]
public class ProcessMonitorService : ServiceBase
{
	// 巡检定时器：当 jfglzsn 已启动时，每 5 秒检查一次进程存活
	private Timer _ErrorGlobal;

	// 启动等待定时器：服务启动后每 30 秒探测 jfglzsn 是否已启动
	private Timer _MethodGlobal;

	// 巡检间隔（毫秒）：5000ms = 5 秒
	private const int _ValueGlobal = 5000;

	// 启动等待间隔（毫秒）：30000ms = 30 秒，等待 jfglzsn 先行启动
	private const int tagGlobal = 30000;

	// 连续失守计数：每次检测不到 jfglzsn 时 +1，达到 16 则触发关机
	private long exceptionGlobal;

	// 自复制进程的基名（不含 .exe），用于双重存活检测
	private string _ReaderGlobal;

	// 自复制进程的完整文件名（含 .exe），用于进程名匹配
	private string _CreatorGlobal;

	// RtlAdjustPrivilege 参数：19 = SE_SHUTDOWN_PRIVILEGE（关机特权）
	private const int m_AdapterGlobal = 19;

	// RtlAdjustPrivilege 参数：0 = 不启用（用于初始状态查询）
	private const int _RegGlobal = 0;

	// RtlAdjustPrivilege 参数：1 = 启用特权
	private const int _DecoratorGlobal = 1;

	// NtShutdownSystem 参数：2 = SHUTDOWN_HYBRID（混合关机）
	private const int _RequestGlobal = 2;

	// 自复制目标目录：C:\windows\jf（与 jfglzsn.exe 同目录）
	private string _SystemGlobal;

	// 容器组件，用于托管 Timer 等 IDisposable 资源
	private IContainer m_RepositoryGlobal;

	/// <summary>
	/// 构造函数：初始化服务，设置自复制目标目录并完成组件注册。
	/// 副作用：调用 PrepareUtils 初始化 m_RepositoryGlobal 和 ServiceName。
	/// </summary>
	public ProcessMonitorService()
	{
		// 自复制目标目录，与 jfglzsn.exe 同目录：C:\windows\jf
		_SystemGlobal = "C:\\windows\\jf";
		PrepareUtils();
	}

	/// <summary>
	/// P/Invoke：调用 ntdll.dll 的 RtlAdjustPrivilege 启用或禁用指定特权。
	/// 参数：privilege=特权编号(19=SE_SHUTDOWN)，enable=1启用/0禁用，currentThread=0，enabled=返回前状态。
	/// 副作用：修改当前进程令牌的特权状态。
	/// </summary>
	[DllImport("ntdll.dll")]
	private static extern int RtlAdjustPrivilege(int privilege, int enable, int currentThread, ref int enabled);

	/// <summary>
	/// P/Invoke：调用 ntdll.dll 的 NtShutdownSystem 执行系统关机/重启。
	/// 参数：shutdownAction=1(重启)/2(混合关机)/3(完全关机)。
	/// 副作用：立即触发系统关机，无超时，不可逆。
	/// </summary>
	[DllImport("ntdll.dll")]
	private static extern int NtShutdownSystem(int shutdownAction);

	/// <summary>
	/// 服务启动回调：生成随机进程名、重置计数、启动 30 秒等待定时器。
	/// 副作用：启动 _MethodGlobal 定时器，每 30 秒探测 jfglzsn 是否启动。
	/// </summary>
	protected override void OnStart(string[] args)
	{
		// 用当前月*日生成种子，派生 4 字符随机进程名基（混淆残留，实际被后续随机覆盖）
		int num = checked(DateAndTime.Month(DateAndTime.Now) * DateAndTime.Day(DateAndTime.Now));
		int num2 = num % 7;
		int num3 = num % 9;
		int num4 = num % 5;
		int num5 = num % 3;
		checked
		{
			// 根据日期奇偶性生成两组字母组合，拼成 4 字符基名（混淆残留逻辑）
			_CreatorGlobal = (_ReaderGlobal = ((unchecked(num % 2) == 0) ? (Conversions.ToString(Strings.Chr(97 + num2)) + Conversions.ToString(Strings.Chr(98 + num3)) + Conversions.ToString(Strings.Chr(101 + num4)) + Conversions.ToString(Strings.Chr(99 + num5))) : (Conversions.ToString(Strings.Chr(97 + num3)) + Conversions.ToString(Strings.Chr(98 + num2)) + Conversions.ToString(Strings.Chr(101 + num5)) + Conversions.ToString(Strings.Chr(99 + num4))))) + ".exe";
			// 用随机数生成 5 位字母序列作为真正的随机进程名基
			VBMath.Randomize(num);
			long num6 = (long)Math.Round((double)VBMath.Rnd() * 100000.0 * 3.0 + 1.0);
			string text = "";
			int num7 = 1;
			do
			{
				// 每位数字 + 105 转为 ASCII 字母（'i'~'r' 区间）
				text = Conversions.ToString(Strings.Chr((int)(unchecked(num6 % 10L) + 105L))) + text;
				num6 = unchecked(num6 / 10L);
				num7++;
			}
			while (num7 <= 5);
			// 最终随机进程名基（5 位字母）
			_ReaderGlobal = text;
			// 完整进程文件名，用于后续双重存活检测
			_CreatorGlobal = text + ".exe";
			// 连续失守计数归零
			exceptionGlobal = 0L;
			// 启动 30 秒等待定时器，等待 jfglzsn 先行启动
			_MethodGlobal = new Timer(30000.0);
			_MethodGlobal.AutoReset = true;
			_MethodGlobal.Elapsed += CompareUtils;
			_MethodGlobal.Start();
		}
	}

	/// <summary>
	/// 30 秒等待定时器回调：探测 jfglzsn 是否已启动。
	/// 一旦发现 jfglzsn 进程存在，立即切换到 5 秒巡检模式并销毁等待定时器。
	/// 副作用：若检测到 jfglzsn，启动 _ErrorGlobal 定时器并停止 _MethodGlobal。
	/// </summary>
	private void CompareUtils(object sender, ElapsedEventArgs e)
	{
		// 按进程名 "jfglzsn" 查找，匹配则说明主程序已启动
		if (Process.GetProcessesByName("jfglzsn").Any())
		{
			// 切换到 5 秒巡检模式
			_ErrorGlobal = new Timer(5000.0);
			_ErrorGlobal.AutoReset = true;
			_ErrorGlobal.Elapsed += RunUtils;
			_ErrorGlobal.Start();
			// 销毁 30 秒等待定时器，不再重复探测
			_MethodGlobal.Dispose();
			_MethodGlobal = null;
		}
	}

	/// <summary>
	/// 5 秒巡检定时器回调：检测 jfglzsn 及自复制进程是否存活。
	/// 若任一存活则重置失守计数；若全部消失则累加计数，连续 16 次触发关机。
	/// 副作用：若失守达 16 次，调用 ForceShutdown() 执行内核级关机。
	/// </summary>
	private void RunUtils(object sender, ElapsedEventArgs e)
	{
		// 双重检测：自复制进程（_ReaderGlobal）或主程序（jfglzsn）任一存活即可
		if (Process.GetProcessesByName(_ReaderGlobal).Any() || Process.GetProcessesByName("jfglzsn").Any())
		{
			// 任一存活，重置连续失守计数
			exceptionGlobal = 0L;
			return;
		}
		checked
		{
			// 两个进程都不存在，失守计数 +1
			exceptionGlobal++;
			if (exceptionGlobal >= 16L)
			{
				// 连续 16 次失守（约 80 秒），执行内核级强制关机
				ForceShutdown();
				// 同时调用 Windows shutdown 命令作为备用关机路径
				Process.Start("shutdown", "/s /f /t 0");
			}
		}
	}

	/// <summary>
	/// 服务停止回调：释放所有定时器资源。
	/// 副作用：停止并释放 _ErrorGlobal 和 _MethodGlobal 定时器。
	/// </summary>
	protected override void OnStop()
	{
		if (_ErrorGlobal != null)
		{
			_ErrorGlobal.Stop();
			_ErrorGlobal.Dispose();
		}
		if (_MethodGlobal != null)
		{
			_MethodGlobal.Stop();
			_MethodGlobal.Dispose();
		}
	}

	/// <summary>
	/// 强制关机：通过内核函数启用关机特权后执行混合关机。
	/// 副作用：立即触发系统关机（SHUTDOWN_HYBRID=2），无法被普通程序阻止。
	/// </summary>
	public static void ForceShutdown()
	{
		int int_ = 0;
		// 启用 SE_SHUTDOWN_PRIVILEGE（特权编号 19）
		RtlAdjustPrivilege(19, 1, 0, ref int_);
		// 执行混合关机（参数 2 = SHUTDOWN_HYBRID）
		NtShutdownSystem(2);
	}

	/// <summary>
	/// 强制重启：通过内核函数启用关机特权后执行重启。
	/// 副作用：立即触发系统重启（参数 1 = RESTART），无法被普通程序阻止。
	/// </summary>
	public static void ForceRestart()
	{
		int int_ = 0;
		// 启用 SE_SHUTDOWN_PRIVILEGE（特权编号 19）
		RtlAdjustPrivilege(19, 1, 0, ref int_);
		// 执行重启（参数 1 = RESTART）
		NtShutdownSystem(1);
	}

	/// <summary>
	/// 释放托管资源：销毁组件容器 m_RepositoryGlobal。
	/// 副作用：若 disposing 为 true 则释放容器内所有 IDisposable 组件。
	/// </summary>
	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_RepositoryGlobal != null)
			{
				m_RepositoryGlobal.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	/// <summary>
	/// 进程入口 Main：作为 Windows 服务运行本服务实例。
	/// 由服务控制管理器（SCM）调用，负责启动服务主循环。
	/// </summary>
	[DebuggerNonUserCode]
	[MTAThread]
	public static void Main()
	{
		// 注册并运行单个服务实例，交给 SCM 管理生命周期
		ServiceBase.Run(new ServiceBase[1]
		{
			new ProcessMonitorService()
		});
	}

	/// <summary>
	/// 初始化服务组件与名称。
	/// 副作用：创建容器、设置 ServiceName = "Service1"（实际安装名为 zmserv）。
	/// </summary>
	[DebuggerStepThrough]
	private void PrepareUtils()
	{
		// 创建组件容器，托管服务内资源
		m_RepositoryGlobal = new Container();
		// 服务内部名（原 VB 工程默认名，安装时由 set 改为 zmserv）
		base.ServiceName = "Service1";
	}
}

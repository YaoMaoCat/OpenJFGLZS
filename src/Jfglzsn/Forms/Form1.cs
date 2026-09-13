// =============================================================================
// Form1.cs —— jfglzsn.exe 的主窗体/监控大脑（托盘常驻、多路 Timer 巡检）
//
// 本窗体是整套机房监控的核心。构造后立刻 Hide() 隐藏自身，仅以托盘方式常驻
// C:\windows\jf，通过 14 路 System.Windows.Forms.Timer 周期性巡检：
//   Timer_main(3s)  主循环：拉取线上黑名单并写 hosts、按开关启停各监控
//   Timer_usb(5s)   USB(usbstor) 服务被改会禁用并警告
//   Timer_dzjs(16s) 电子教室进程状态巡检（失守累计到阈值则关机）
//   Timer_wangluo(17s) 有线网络 IP 检测（拔网线/改 IP 警告）
//   Timer_fhq(13s)  防火墙检测（被开启则强制关闭）
//   Timer_qdx(3s)   “强大性”巡检：密码、Run 项（prozs/jfglzsn）被篡改则还原
//   Timer_jiyu(15s) 极域电子教室注册项(ChannelId/AutoLogin)与两个服务巡检
//   Timer_updatehosts(10s→60s) 周期拉取线上黑名单并刷新 hosts
//   Timer_route(11s) 检测 route.exe 调试器劫持（Image File Execution Options）
//   Timer1/2/4/3   辅助/重置/展示用时钟
//   Timer_jcm       进程检测临时时钟
// 关键副作用：写 hosts 黑名单、杀进程、注册“失守即关机”服务、强制重启/关机。
// 命名含大量混淆残留词缀（Stub/Stub），按行为推断角色，一律不改名。
// =============================================================================

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using WindowsApplication1.Internal;

namespace WindowsApplication1;

[DesignerGenerated]
public class Form1 : Form
{
	// 进程状态枚举：Running 运行中 / Suspended 被暂停 / NotResponding 无响应 / NotFound 未找到。
	public enum ProcessStatus
	{
		Running,
		Suspended,
		NotResponding,
		NotFound
	}

	private const int _TagStub = 0;

	private const int m_ProcessStub = 5;

	// ===== 成员字段注释（后缀 *Stub 均为混淆命名，按行为推断角色）=====
	// 计数器/开关位：首次运行加锁次数。
	private long _InvocationStub;

	// hosts 刷新周期计数（每刷新一次 +1，超 3 次把轮询间隔拉长到 60s）。
	private long _AttributeStub;

	// 进程巡检时本机是否正处于“被授权退出”状态（关联 _CodeStub）。
	private bool _ImporterStub;

	// 已提示/已展示网络异常警示（VisitObject 使用）。
	private bool m_DescriptorStub;

	// 已提示/已展示网络异常警示（VisitObject 使用，双开关防重复弹窗）。
	private bool m_FactoryStub;

	// 电子教室进程异常警示已展示（InstantiateObject 使用）。
	private bool _CustomerStub;

	// 防火墙“已强制关闭”警戒位（StopObject 使用）。
	private bool m_DatabaseStub;

	// “极域参数被改”警示已展示位（CompareObject 使用）。
	private bool _ConnectionStub;

	// 极域服务异常警示已展示位（CompareObject 使用）。
	private bool m_PrinterStub;

	// 已显示 IP 修改警示（VisitObject 使用）。
	private bool _AdapterStub;

	// 已显示密码被改警示（NewObject 使用）。
	private bool m_PropertyStub;

	// 网络异常持续计数（VisitObject 使用）。
	private bool _VisitorStub;

	private bool dispatcherStub;

	// 杀毒检测开关（HKCU\Software\jfglzs\shadu_jianche）值：off 时启动杀毒类巡检模式。
	private string m_TaskStub;

	// USB 检测开关（usb_jianche）。
	private string proxyStub;

	// cmd 检测开关（cmd_jianche）。
	private string serviceStub;

	// 电子教室开关配置（dzjs，逗号分隔：进程路径[,备用...]）。
	private string m_ServerStub;

	// 电子教室进程路径拆分数组（Split(',') 后使用）。
	private string[] m_AttrStub;

	// 杀毒/虚拟机进程白名单（101 项）：命中即放行（小警告）。
	private string[] _MockStub;

	// 可疑进程黑名单（201 项）：命中即杀除（用产品名/描述匹配）。
	private string[] m_CandidateStub;

	// 电子教室通道号基准值（极域 ChannelId）。
	private int _SpecificationStub;

	// 待启动的电子教室主进程完整路径（m_AttrStub[0]）。
	private string m_IssuerStub;

	// 备份副本路径：_AnnotationStub + "2"（电子教室主程序备用副本）。
	private string _ProductStub;

	// “备用”白名单项计数（_MockStub 前 3 项）。
	private int m_RulesStub;

	// 电子教室巡检模式（itemStub）：0=other/空 1=单进程路径 2=含 "\" 的路径。
	private int itemStub;

	private string exporterStub;

	private int m_ClassStub;

	// 网络异常累计次数（拔网线/改 IP 超过 5 次则升级到 Form2 全屏）。
	private int setterStub;

	// 极域服务“停止/不存在”警告累计计数（超过 5 次升级并弹全屏）。
	private int m_InterceptorStub;

	// 电子教室进程不存在的累计计数（超过 5 次触发强制关机）。
	private int m_AuthenticationStub;

	// 电子教室进程被暂停/无响应的累计计数。
	private int eventStub;

	// 管理员密码（HKCU\Software\n）被改的累计计数（超过 25 次升级为全屏警告）。
	private int orderStub;

	// 极域参数被改时的提示累计计数（超过 5 次升级为 Form2 全屏警告）。
	private int messageStub;

	// 极域参数被篡改的累计计数。
	private int m_AdvisorStub;

	private int serializerStub;

	private int infoStub;

	private int definitionStub;

	// 已读取的 gaowei（高危模式）开关值，2=默认。
	private long configStub;

	private int _ParserStub;

	private int _WrapperStub;

	// 极域注册表分支选择（stateStub）：1=32 位 Wow6432Node 分支 2=原生分支。
	private int stateStub;

	// 是否检测到“电子教室 2 个服务已跑起来”（正常态标记）。
	private bool _PoolStub;

	// 管理员密码哈希（HKCU\Software\n）。
	private string _ComparatorStub;

	// Run 项 prozs 的路径（HKLM RUN / WOW6432NODE）。
	private string m_TemplateStub;

	// Run 项 jfglzsn 的路径。
	private string predicateStub;

	// 本机隐藏副本安装目录（C:\Program Files (x86)\+隐藏目录）。
	private string m_BridgeStub;

	// 极域服务 tdfilefilter 控制器。
	private ServiceController m_MappingStub;

	// 极域服务 tdnetfilter 控制器。
	private ServiceController m_WriterStub;

	// 本机有线网卡 IP 缓存（网络变化检测用）。
	private string m_CallbackStub;

	private int _MethodStub;

	// gaowei 高危模式值（读自 HKCU\Software\jfglzs\gaowei）。
	private int _ValueStub;

	// 电子教室主进程名（去 .exe，用于进程巡检）。
	private string _AccountStub;

	// 是否已完成 hosts 黑名单初始化（第一次成功写 hosts 后置 true）。
	private bool globalStub;

	private string m_MapStub;

	private string parameterStub;

	// C:\windows\jf 安装目录（程序自装路径）。
	private string _TokenStub;

	private int m_ModelStub;

	// ===== 设备消息常量：WM_DEVICECHANGE（USB 插拔/设备变更）=====
	public const int WM_DEVICECHANGE = 537;

	// ===== 设备事件类型常量（伴随 WM_DEVICECHANGE 消息）=====
	public const int DBT_DEVICEARRIVAL = 32768;

	public const int DBT_CONFIGCHANGECANCELED = 25;

	public const int DBT_CONFIGCHANGED = 24;

	public const int DBT_CUSTOMEVENT = 32774;

	public const int DBT_DEVICEQUERYREMOVE = 32769;

	public const int DBT_DEVICEQUERYREMOVEFAILED = 32770;

	public const int DBT_DEVICEREMOVECOMPLETE = 32772;

	public const int DBT_DEVICEREMOVEPENDING = 32771;

	public const int DBT_DEVICETYPESPECIFIC = 32773;

	public const int DBT_DEVNODES_CHANGED = 7;

	public const int DBT_QUERYCHANGECONFIG = 23;

	public const int DBT_USERDEFINED = 65535;

	private ManagementEventWatcher _FacadeStub;

	// WMI 进程创建事件捕获的新进程名（PrepareObject 使用）。
	private string _ClientStub;

	private string helperStub;

	// 电子教室主程序路径（_AnnotationStub 是变量名，实为主程序完整路径）。
	private string _AnnotationStub;

	private string m_StrategyStub;

	// ===== 失守关机相关常量（见 ForceShutdown）=====
	// SE_SHUTDOWN_PRIVILEGE 特权编号，用于 RtlAdjustPrivilege 提权后关机。
	private const int _IdentifierStub = 19;

	// NtShutdownSystem 的关机状态标识（0=关闭）。
	private const int _ThreadStub = 0;

	// 服务-运行状态枚举值（1=Running）。
	private const int m_ValStub = 1;

	// ===== 加密/进程相关字节常量（原程序密码校验用，保留常量值）=====
	private const int interpreterStub = 2;

	private const int _ReaderStub = 2;

	private const byte _RequestStub = 17;

	private const byte _ObserverStub = 76;

	private const byte testStub = 67;

	private const byte _MerchantStub = 87;

	private const byte m_BroadcasterStub = 18;

	private const byte managerStub = 115;

	private const byte _DicStub = 27;

	// 本机管理程序清单（m_ListenerStub / _WorkerStub）：白名单/杀毒名单扩展。
	private List<string> m_ListenerStub;

	private List<string> _WorkerStub;

	private string resolverStub;

	private long m_PublisherStub;

	private long m_SchemaStub;

	private string decoratorStub;

	private bool statusStub;

	private IContainer _ReponseStub;

	// ===== 以下均为设计器生成的 Timer 控件属性（via Windows.Forms.Timer）=====
	// 各属性 Setter 自动把对应 Tick 事件处理函数挂到 Timer 上，
	// 因此这些 Setter 是“设计器样板”，注释统一放在各组 setter 之下。
	// 业务功能与 Tick 处理函数速查表：
	//   Timer1(6000ms)  -> CreateObject  守卫自愈：装/启 zmserv 与 przs，必要时重启自身
	//   Timer2(1000ms)  -> MoveObject    打开全屏警告窗体 Form2（锁定）
	//   Timer_main(3000ms)-> SearchObject 主循环：拉黑名单/写 hosts/按开关启停监控
	//   Timer_usb(5000ms)-> InterruptObject USB 存储(usbstor)违规检测
	//   Timer_dzjs(16000ms)-> InstantiateObject 电子教室进程及状态巡检
	//   Timer_wangluo(17000ms)-> VisitObject 有线网络 IP 变化检测
	//   Timer_fhq(13000ms)-> StopObject  防火墙状态检测/强制关闭
	//   Timer_qdx(3000ms)-> NewObject   “强大性”巡检：密码与 Run 项还原
	//   Timer4(1000ms) -> ListObject    打开 Form4（第二密码验证窗体）
	//   Timer_jiyu(15000ms)-> CompareObject 极域注册项与 2 服务巡检
	//   Timer3(1000ms)  -> (未挂处理，预留)
	//   Timer_updatehosts(10000/60000ms)-> RestartObject 周期刷新线上黑名单 hosts
	//   Timer_route(11000ms)-> SetupObject route.exe 劫持(IFEO Debugger)检测
	//   Timer_jcm(5000ms)-> (进程检测临时启用)
	[CompilerGenerated]
	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer m_ExpressionStub;

	[AccessedThroughProperty("Timer2")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer _IteratorStub;

	[AccessedThroughProperty("Timer_main")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer _IndexerStub;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer_usb")]
	private System.Windows.Forms.Timer m_ContextStub;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer_dzjs")]
	private System.Windows.Forms.Timer _RecordStub;

	[AccessedThroughProperty("Timer_wangluo")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer m_ProccesorStub;

	[AccessedThroughProperty("Timer_fhq")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer registryStub;

	[AccessedThroughProperty("Timer_qdx")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer m_ContainerStub;

	[AccessedThroughProperty("Timer4")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer m_BaseStub;

	[AccessedThroughProperty("Timer_jiyu")]
	[CompilerGenerated]
	private System.Windows.Forms.Timer m_ExceptionStub;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer3")]
	private System.Windows.Forms.Timer m_CollectionStub;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer_updatehosts")]
	private System.Windows.Forms.Timer roleStub;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer_route")]
	private System.Windows.Forms.Timer _FieldStub;

	// ===== Timer1..Timer_route 属性集合（设计器样板）=====
	// 每个属性 Setter 在 赋值时自动把对应 Tick 事件处理函数挂/卸载到 Timer 上，
	// （如 Timer1.Tick += CreateObject），具体职责见上方速查表。以下属性体大同小异，
	// 属自动生成代码，不再逐行注释。

	internal virtual System.Windows.Forms.Timer Timer1
	{
		[CompilerGenerated]
		get
		{
			return m_ExpressionStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CreateObject;
			System.Windows.Forms.Timer timer = m_ExpressionStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_ExpressionStub = value;
			timer = m_ExpressionStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer2
	{
		[CompilerGenerated]
		get
		{
			return _IteratorStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = MoveObject;
			System.Windows.Forms.Timer timer = _IteratorStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_IteratorStub = value;
			timer = _IteratorStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_main
	{
		[CompilerGenerated]
		get
		{
			return _IndexerStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = SearchObject;
			System.Windows.Forms.Timer timer = _IndexerStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_IndexerStub = value;
			timer = _IndexerStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_usb
	{
		[CompilerGenerated]
		get
		{
			return m_ContextStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = InterruptObject;
			System.Windows.Forms.Timer timer = m_ContextStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_ContextStub = value;
			timer = m_ContextStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_dzjs
	{
		[CompilerGenerated]
		get
		{
			return _RecordStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = InstantiateObject;
			System.Windows.Forms.Timer timer = _RecordStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_RecordStub = value;
			timer = _RecordStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_wangluo
	{
		[CompilerGenerated]
		get
		{
			return m_ProccesorStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = VisitObject;
			System.Windows.Forms.Timer timer = m_ProccesorStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_ProccesorStub = value;
			timer = m_ProccesorStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	[field: AccessedThroughProperty("Timer_jcm")]
	internal virtual System.Windows.Forms.Timer Timer_jcm
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual System.Windows.Forms.Timer Timer_fhq
	{
		[CompilerGenerated]
		get
		{
			return registryStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = StopObject;
			System.Windows.Forms.Timer timer = registryStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			registryStub = value;
			timer = registryStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_qdx
	{
		[CompilerGenerated]
		get
		{
			return m_ContainerStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = NewObject;
			System.Windows.Forms.Timer timer = m_ContainerStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_ContainerStub = value;
			timer = m_ContainerStub;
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
			return m_BaseStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ListObject;
			System.Windows.Forms.Timer timer = m_BaseStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_BaseStub = value;
			timer = m_BaseStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_jiyu
	{
		[CompilerGenerated]
		get
		{
			return m_ExceptionStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CompareObject;
			System.Windows.Forms.Timer timer = m_ExceptionStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_ExceptionStub = value;
			timer = m_ExceptionStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer3
	{
		[CompilerGenerated]
		get
		{
			return m_CollectionStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_CollectionStub = value;
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_updatehosts
	{
		[CompilerGenerated]
		get
		{
			return roleStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = RestartObject;
			System.Windows.Forms.Timer timer = roleStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			roleStub = value;
			timer = roleStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer_route
	{
		[CompilerGenerated]
		get
		{
			return _FieldStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = SetupObject;
			System.Windows.Forms.Timer timer = _FieldStub;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_FieldStub = value;
			timer = _FieldStub;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	// 构造函数：注册 Load/FormClosing 事件，初始化计数与名单数组，
	// 创建极域服务控制器与路径常量，最后构建全部 Timer 控件。
	public Form1()
	{
		// Load 时执行主巡检 RegisterObject，关闭时清理 WMI 监听 FillObject。
		base.Load += RegisterObject;
		base.FormClosing += FillObject;
		_InvocationStub = 0L;
		_AttributeStub = 0L;
		m_AttrStub = new string[6];
		_MockStub = new string[101];
		m_CandidateStub = new string[201];
		exporterStub = "";
		m_ClassStub = 0;
		setterStub = 0;
		m_InterceptorStub = 0;
		m_AuthenticationStub = 0;
		configStub = 0L;
		_ParserStub = 0;
		_WrapperStub = 0;
		stateStub = 0;
		// 极域电子教室的两个驱动级服务控制器。
		m_MappingStub = new ServiceController("tdfilefilter");
		m_WriterStub = new ServiceController("tdnetfilter");
		// 程序自装目录。
		_AccountStub = "C:\\windows\\jf";
		globalStub = false;
		// hosts 文件路径（写黑名单目标）。
		_TokenStub = "C:\\Windows\\System32\\drivers\\etc\\hosts";
		m_ModelStub = 0;
		m_ListenerStub = new List<string>();
		_WorkerStub = new List<string>();
		resolverStub = string.Empty;
		m_PublisherStub = 0L;
		m_SchemaStub = 0L;
		decoratorStub = "";
		statusStub = false;
		// 构建并初始化全部 Timer（见 DisableObject 与上方速查表）。
		DisableObject();
	}

	// ===== 以下为 Win32 API 导入（DllImport），供窗口/进程/关机操作使用 =====
	[DllImport("user32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	// 获取盘符类型（GetDriveTypeA：识别 USB/移动盘）。
	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long GetDriveTypeA([MarshalAs(UnmanagedType.VBByRefStr)] ref string rootPathName);

	// 挂起/恢复进程（ntdll 原生 API）。
	[DllImport("ntdll.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern int NtSuspendProcess(IntPtr processHandle);

	[DllImport("ntdll.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern int NtResumeProcess(IntPtr processHandle);

	// 提权：SE_SHUTDOWN_PRIVILEGE(19) 等特权调整（配合强制关机）。
	[DllImport("ntdll.dll")]
	private static extern int RtlAdjustPrivilege(int privilege, int enable, int currentThread, ref int enabled);

	// 强制关机/重启：NtShutdownSystem(2)=混合关机，(1)=重启。
	[DllImport("ntdll.dll")]
	private static extern int NtShutdownSystem(int shutdownAction);

	// 前置/前台窗口相关（SetForegroundWindow / GetForegroundWindow / GetWindowTextA）。
	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern int GetWindowTextA(IntPtr hWnd, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpString, int nMaxCount);

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern int GetWindowThreadProcessId(IntPtr hWnd, ref int processId);

	// 模拟按键（keybd_event），BlockInput 可屏蔽用户输入。
	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);

	[DllImport("user32.dll")]
	private static extern bool BlockInput(bool fBlockIt);

	/// <summary>Timer_main 主循环（每 3s）：拉取线上黑名单并写 hosts、按开关启停监控。</summary>
	/// <remarks>
	/// 副作用：联网下载 http://&lt;zhuye&gt;/hmd_net.txt 并写入 hosts、
	/// 启动/停用多个 Timer、重启被结束的电子教室进程。是整套监控的核心调度。
	/// </remarks>
	// Timer 周期巡检调度：按 _InvocationStub（轮次计数）递增，每轮拉取线上黑名单
	// 更新 hosts 并备份 hosts2；随后按轮次启用对应检测定时器（2=qdx/USB，7=防火墙+守卫
	// 自愈 Timer1，10=网络IP检测并在主进程缺失时自愈拉起，12=电子教室巡检）。
	// 副作用：联网下载、写 hosts、写注册表、启动进程、切换多个 Timer。
	private void SearchObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：读注册表/文件/进程各步独立，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		_InvocationStub++;
		// 读 HKCU\Software\jfglzs\zhuye（线上黑名单服务器域名，默认回退见 RegisterObject）。
		Quiet(() => m_StrategyStub = Conversions.ToString(ComposerStub.ManageObject(Registry.CurrentUser, "Software\\jfglzs", "zhuye", "")));
		// 联网拉取线上黑名单 http://<zhuye>/hmd_net.txt 并写 hosts（on 模式）。
		Quiet(() => QueryObject("http://" + m_StrategyStub + "/hmd_net.txt", "on"));
		// 备份当前 hosts 为 hosts2（撤掉只读/隐藏/系统属性以便覆盖）。
		Quiet(() => File.SetAttributes(_TokenStub + "2", FileAttributes.Normal));
		// 把当前(被 QueryObject 更新后的) hosts 复制成 hosts2 备份。
		Quiet(() => File.Copy(_TokenStub, _TokenStub + "2", overwrite: true));
		if (!globalStub)
		{
			// 首次未完成 hosts 初始化时，启动定时刷新 Timer_updatehosts。
			Quiet(() => Timer_updatehosts.Enabled = true);
		}
		object left2 = null;
		if (_InvocationStub == 2L)
		{
			// 第 2 轮：若密码、prozs、jfglzsn 三个 Run 项均已初始化，则启动“强大性”巡检 Timer_qdx。
			if (Operators.CompareString(_ComparatorStub, "", TextCompare: false) != 0 && Operators.CompareString(m_TemplateStub, "", TextCompare: false) != 0 && Operators.CompareString(predicateStub, "", TextCompare: false) != 0)
			{
				Quiet(() => Timer_qdx.Enabled = true);
			}
			// 读 HKCU\Software\jfglzs\usb_jianche：on 才启用 USB 存储检测。
			string left = null;
			Quiet(() => left = Conversions.ToString(ComposerStub.ManageObject(Registry.CurrentUser, "Software\\jfglzs", "usb_jianche", "")));
			if (Operators.CompareString(left, "on", TextCompare: false) == 0)
			{
				Quiet(() => Timer_usb.Enabled = true);
			}
		}
		else if (_InvocationStub == 7L)
		{
			// 第 7 轮：启用防火墙检测 Timer_fhq 与守卫自愈 Timer1。
			Quiet(() => Timer_fhq.Enabled = true);
			Quiet(() => Timer1.Enabled = true);
		}
		else if (_InvocationStub == 10L)
		{
			// 第 10 轮：启用网络 IP 检测 Timer_wangluo。
			Quiet(() => Timer_wangluo.Enabled = true);
			// 检查电子教室主进程（helperStub），缺失则从备份副本自愈拉起。
			Quiet(() => left2 = CheckProcessStatus(helperStub));
			if (Operators.ConditionalCompareObjectEqual(left2, ProcessStatus.NotFound, TextCompare: false))
			{
				if (File.Exists(_AnnotationStub))
				{
					Quiet(() => Process.Start(_AnnotationStub));
				}
				else
				{
					// 主程序缺失时，从备份副本（_AnnotationStub+"2"）恢复后再启动。
					Quiet(() => _ProductStub = _AnnotationStub + "2");
					Quiet(() => File.Copy(_ProductStub, _AnnotationStub));
					Quiet(() => Process.Start(_AnnotationStub));
				}
			}
		}
		else if (_InvocationStub == 12L)
		{
			// 第 12 轮：进程存在则进入电子教室巡检模式（启用 Timer_dzjs），并停用主巡检 Timer_main。
			Quiet(() => left2 = CheckProcessStatus(helperStub));
			if (Operators.ConditionalCompareObjectNotEqual(left2, ProcessStatus.NotFound, TextCompare: false))
			{
				Quiet(() => Timer_main.Enabled = false);
			}
			else
			{
				Quiet(() => Timer_dzjs.Enabled = true);
				Quiet(() => Timer_main.Enabled = false);
			}
		}
	}

	/// <summary>Timer2 每 1s：把全屏锁屏警告窗体 Form2 置前显示（若未显示）。</summary>
	/// <remarks>副作用：弹出全屏锁定窗体 Form2（阻断用户操作）。</remarks>
	private void MoveObject(object sender, EventArgs e)
	{
		if (!ConfigurationStub.CalcObject.Form2.Visible)
		{
			ConfigurationStub.CalcObject.Form2.Show();
		}
	}

	/// <summary>Timer1 每 6s：守卫自愈——装/启 zmserv 服务、拉起 przs、必要时重启自身。</summary>
	/// <remarks>
	/// 副作用较大：可能创建/启动 服务 zmserv、写 DisableCMD=0 策略、
	/// 启动 przs.exe、结束本进程并重启 jfglzsn.exe。
	/// </remarks>
	[MethodImpl(MethodImplOptions.NoOptimization)]
	// Timer1 每 3s：守卫/自愈。zmserv 看门狗服务不在则装/启；随机名隐藏副本被杀则拉起
	// przs 下载防护；隐藏副本累计被杀≥5 次时重建 zmserv 防线，并重启自身 jfglzsn.exe
	// 后退出当前进程。副作用：写注册表（DisableCMD=0）、sc/net 启停服务、启动进程、EndApp。
	private void CreateObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：读注册表/文件/进程各步独立，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		// 若 zmserv 服务进程未运行，则尝试装/启它（“失守即关机”看门狗）。
		bool zmservRunning = false;
		Quiet(() => zmservRunning = ResetObject("zmserv"));
		if (!zmservRunning)
		{
			string zmservPath = Application.StartupPath + "\\zmserv.exe";
			// 缺失时从安装目录备份（_AccountStub\zmserv.dat）恢复。
			Quiet(() =>
			{
				if (!File.Exists(zmservPath) && File.Exists(_AccountStub + "\\zmserv.dat"))
				{
					File.Copy(_AccountStub + "\\zmserv.dat", zmservPath);
				}
			});
			// 写入 DisableCMD=0（DWORD），放开 cmd 便于后续 shell 命令（如 net/sc）。
			Quiet(() => ComposerStub.RunObject(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord));
			// 用 sc 创建并自启服务 zmserv（binPath 指向 zmserv.exe，start= auto）。
			Quiet(() => Interaction.Shell("sc create zmserv binPath= " + zmservPath + " start= auto", AppWinStyle.Hide, Wait: true));
			Quiet(() => Interaction.Shell("net start zmserv", AppWinStyle.Hide, Wait: true));
		}
		// 检查随机名隐藏副本进程（m_WatcherStub）是否存活；存活则本轮结束。
		bool watcherRunning = false;
		Quiet(() => watcherRunning = ResetObject(Conversions.ToString(ComposerStub.m_WatcherStub)));
		if (watcherRunning)
		{
			return;
		}
		// 隐藏副本被干掉：累计计数，用于重启 przs（下载防护）。
		m_SchemaStub++;
		string przsPath = Application.StartupPath + "\\przs.exe";
		// 拉起下载防护进程 przs.exe（不存在时从安装目录备份恢复）。
		Quiet(() =>
		{
			if (!File.Exists(przsPath) && File.Exists(_AccountStub + "\\przs.dat"))
			{
				File.Copy(_AccountStub + "\\przs.dat", przsPath);
			}
		});
		Quiet(() => Process.Start(przsPath));
		// 隐藏副本被干掉不到 5 次：本轮结束。
		if (m_SchemaStub < 5L)
		{
			return;
		}
		// 达到 5 次：重建自愈服务 zmserv 防线。
		Quiet(() => ComposerStub.RunObject(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord));
		Quiet(() => Interaction.Shell("net stop zmserv", AppWinStyle.Hide, Wait: true));
		Quiet(() => Thread.Sleep(3000));
		string zmservPath2 = Application.StartupPath + "\\zmserv.exe";
		// 停旧服务后重建并重启 zmserv。
		Quiet(() => Interaction.Shell("sc create zmserv binPath= " + zmservPath2 + " start= auto", AppWinStyle.Hide, Wait: true));
		Quiet(() => Interaction.Shell("net start zmserv", AppWinStyle.Hide, Wait: true));
		// 自愈失效预警：重启自身 jfglzsn.exe 并退出当前进程。
		Quiet(() => Process.Start(Application.StartupPath + "\\jfglzsn.exe"));
		ProjectData.EndApp();
	}

	/// <summary>Timer_usb 每 5s：USB 存储(usbstor)违规检测——若 Start 被改成 3(手动)则改回 4(禁用)并弹警告。</summary>
	/// <remarks>
	/// 副作用：把 usbstor 服务 Start 值写回 4，修改多个 ControlSet 下的注册表，
	/// 弹出全屏锁屏窗体 Form2 并提示重新启动电脑；启用 Timer2 锁定界面。
	/// </remarks>
	// Timer_usb 每 5s：USB 存储(usbstor)违规检测——若 Start 被改成 3(手动)则改回 4(禁用)，
	// 同步 3 个 ControlSet，并弹出全屏锁屏窗体 Form2 提示重启；随后启用 Timer2 锁定界面。
	// 副作用：写 usbstor 服务 Start 值（多 ControlSet）、弹出全屏锁屏窗、启用 Timer2。
	private void InterruptObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：读注册表/写注册表/弹窗各步独立，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		// 读 usbstor 服务 Start 值（当前启动类型）。
		int num5 = 0;
		Quiet(() => num5 = Conversions.ToInteger(ComposerStub.ManageObject(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\usbstor", "Start", "")));
		// 未被改成 3=手动 则无违规，本轮结束。
		if (num5 != 3)
		{
			return;
		}
		// 把 usbstor 重新禁用（Start=4），并同步 3 个 ControlSet 的注册表。
		Quiet(() => ComposerStub.RunObject(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord));
		Quiet(() => ComposerStub.RunObject(Registry.LocalMachine, "SYSTEM\\ControlSet001\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord));
		Quiet(() => ComposerStub.RunObject(Registry.LocalMachine, "SYSTEM\\ControlSet002\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord));
		Quiet(() => ComposerStub.RunObject(Registry.LocalMachine, "SYSTEM\\ControlSet003\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord));
		// 弹出全屏锁屏窗并提示重启电脑。
		Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming.Text = "你修改注册表企图使用U盘！请重新启动电脑。");
		Quiet(() => ConfigurationStub.CalcObject.Form2.Show());
		// 违规触发后启用 Timer2 锁屏轮询。
		Quiet(() => Timer2.Enabled = true);
	}

	/// <summary>Timer_dzjs 每 16s：电子教室巡检——进程未找到/未响应/被暂停时报警或强制关机。</summary>
	/// <remarks>
	/// 副作用：可将进程挂起多次计数、恢复主进程、关闭/弹出全屏警告窗体，
	/// 严重时调用 ForceShutdown 强制关机或执行 shutdown /s /f /t 0。
	/// </remarks>
	// Timer_dzjs 每 16s：电子教室巡检。按 itemStub 分三种模式：0=停用巡检；
	// 1=逐个检查 m_AttrStub 中的电子教室进程是否存活（缺失则报警）；2=检测主进程
	// 状态（未找到→自愈拉起并计数、未响应/挂起→累计异常、运行→清零并收提示）；
	// 主进程被反复杀≥5 次强制关机；未响应次数>8 弹提示、>10 升为全屏锁屏。
	// 副作用：注册表/进程/窗体多处操作，可能触发 ForceShutdown 或 shutdown /s /f /t 0。
	private void InstantiateObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：各步相互独立，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		// itemStub=0：电子教室未启用巡检，停用本 Timer。
		if (itemStub == 0)
		{
			Quiet(() => Timer_dzjs.Enabled = false);
			return;
		}
		// itemStub=1：逐个检查 m_AttrStub 中的电子教室进程是否存活。
		if (itemStub == 1)
		{
			int num5 = Information.UBound(m_AttrStub);
			for (int num6 = 0; num6 <= num5; num6++)
			{
				Quiet(() =>
				{
					string procName = Strings.Replace(m_AttrStub[num6], ".exe", "");
					// 某电子教室进程未运行：弹警告提示“重新启动电脑”。
					if (!ResetObject(procName))
					{
						ConfigurationStub.CalcObject.Form2.shuoming.Text = "电子教室进程未找到或本地连接IP地址错误！请重新启动电脑。";
						ConfigurationStub.CalcObject.Form2.Show();
						Timer2.Enabled = true;
					}
				});
			}
			return;
		}
		// 其它 itemStub 值不做处理。
		if (itemStub != 2)
		{
			return;
		}
		// itemStub=2：检测主进程 helperStub 的状态。
		ProcessStatus processStatus = ProcessStatus.NotFound;
		Quiet(() => processStatus = CheckProcessStatus(helperStub));
		switch (processStatus)
		{
		case ProcessStatus.NotFound:
			// 进程消失：标记并计数，防“被杀”自动拉起主进程。
			_CustomerStub = true;
			m_AuthenticationStub++;
			if (!File.Exists(_AnnotationStub))
			{
				Quiet(() => _ProductStub = _AnnotationStub + "2");
				Quiet(() => File.Copy(_ProductStub, _AnnotationStub));
			}
			Quiet(() => Process.Start(_AnnotationStub));
			break;
		case ProcessStatus.NotResponding:
			// 未响应：累计异常计数。
			eventStub++;
			break;
		case ProcessStatus.Suspended:
			// 挂起：累计异常计数。
			eventStub++;
			break;
		case ProcessStatus.Running:
			// 运行正常：清零“异常”计数并关闭此前弹出的 Form3 提示。
			eventStub = 0;
			if (_CustomerStub)
			{
				Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
			}
			_CustomerStub = false;
			break;
		}
		// 进程反复被杀达 5 次则强制关机（防绕过）。
		if (m_AuthenticationStub >= 5)
		{
			Quiet(ForceShutdown);
			Quiet(() => Process.Start("shutdown", "/s /f /t 0"));
		}
		// 未响应次数超阈值：>10 升为全屏警告 Form2 + 锁屏；8~10 用 Form3 小窗提示。
		if (eventStub > 10)
		{
			Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming.Text = "电子教室程序被暂停！");
			Quiet(() => ConfigurationStub.CalcObject.Form2.Show());
			Quiet(() => Timer2.Enabled = true);
		}
		else if (eventStub > 8)
		{
			_CustomerStub = true;
			Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming.Text = "电子教室程序被暂停！");
			Quiet(() => ConfigurationStub.CalcObject.Form3.Show());
		}
	}

	/// <summary>Timer_wangluo 每 17s：有线网络 IP 变化检测——断开/改 IP 则报警提示重连。</summary>
	/// <remarks>
	/// 副作用：IP 无有效值或变化时弹出全屏表格窗体 Form3 提示“网络不通”。
	/// </remarks>
	// Timer_wangluo 每 17s：有线网络 IP 变化检测。基准 IP 存于 m_CallbackStub：
	// IP 为空（拔网线/禁用连接）或变成 169.254.* 自动地址 → 断网流程；IP 与基准不一致
	// → 改IP流程。异常累计 setterStub，≤5 次弹 Form3 小窗警告，>5 次升级为 Form2 全屏
	// 锁定并启用 Timer2；恢复稳定则关闭提示并清零标记。
	// 副作用：读网卡 IP、弹/关全屏窗体、启用 Timer2。
	private void VisitObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：各步相互独立，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		// 获得有线网卡当前 IPv4 地址。
		string wiredNetworkIP = "";
		Quiet(() => wiredNetworkIP = GetWiredNetworkIP());
		// 首次拿到有效（非空、非 169.254.*）IP 时记为基准值。
		if (string.IsNullOrEmpty(m_CallbackStub) && !string.IsNullOrEmpty(wiredNetworkIP) && !wiredNetworkIP.StartsWith("169.254."))
		{
			m_CallbackStub = wiredNetworkIP;
		}
		// 无 IP（或为 169.254.* 自动配置地址，连接异常）：按断网处理。
		if (string.IsNullOrEmpty(wiredNetworkIP))
		{
			setterStub++;
			if (setterStub > 5)
			{
				Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
				Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming.Text = "你拔了网线或禁用了网络连接！");
				Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming2.Text = "请重新启动电脑！");
				Quiet(() => ConfigurationStub.CalcObject.Form2.Show());
				Quiet(() => Timer2.Enabled = true);
			}
			else
			{
				m_DescriptorStub = true;
				Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming.Text = "你拔了网线或禁用了网络连接！");
				Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming2.Text = "请马上恢复网络，否则会全屏锁定！");
				Quiet(() => ConfigurationStub.CalcObject.Form3.Show());
			}
			return;
		}
		// IP 与基准值不一致（网络被改/断开）：进入异常流程。
		if (Operators.CompareString(wiredNetworkIP, m_CallbackStub, TextCompare: false) != 0 && Operators.CompareString(m_CallbackStub, "", TextCompare: false) != 0)
		{
			setterStub++;
			if (setterStub <= 5)
			{
				m_PropertyStub = true;
				Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming.Text = "你修改了IP地址！原地址为:" + m_CallbackStub);
				Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming2.Text = "请马上恢复网络，否则会全屏锁定！");
				Quiet(() => ConfigurationStub.CalcObject.Form3.Show());
			}
			else
			{
				Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
				Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming.Text = "你修改了IP地址！原地址为:" + m_CallbackStub);
				Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming2.Text = "请重新启动电脑！");
				Quiet(() => ConfigurationStub.CalcObject.Form2.Show());
				Quiet(() => Timer2.Enabled = true);
			}
			return;
		}
		// IP 已恢复稳定：关闭异常提示窗并清零标记。
		if (m_PropertyStub || m_DescriptorStub)
		{
			Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
		}
		m_PropertyStub = false;
		m_DescriptorStub = false;
	}

	[MethodImpl(MethodImplOptions.NoOptimization)]
	/// <summary>WMI 进程创建事件处理：新进程出现即按黑名单(标题/描述)判定，违规则杀进程或加锁。</summary>
	/// <remarks>
	/// 副作用：可杀进程、删除违规程序文件、弹出全屏警告(Form2/Form3)并锁定。
	/// 命中“杀毒/虚拟机”类(m_ModelStub&lt;=10 即 shadu 模式)调用 FlushObject，
	/// 命中“破解/游戏/工具”类(m_CandidateStub)按 _MethodStub 分级处置。
	/// </remarks>
	private void PrepareObject(object sender, EventArrivedEventArgs e)
	{
		ManagementBaseObject managementBaseObject = (ManagementBaseObject)e.NewEvent["TargetInstance"];
		int processId = Conversions.ToInteger(managementBaseObject["ProcessId"]);
		_ClientStub = managementBaseObject["Name"].ToString();
		Process processById = Process.GetProcessById(processId);
		string fileName = processById.MainModule.FileName;
		string text = "";
		bool flag = false;
		bool flag2 = false;
		if (string.IsNullOrEmpty(fileName))
		{
			return;
		}
		// 取新进程版本信息（产品名+文件描述）作特征词匹配。
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(fileName);
		string productName = versionInfo.ProductName;
		string fileDescription = versionInfo.FileDescription;
		text = productName + fileDescription;
		// 依 shadu_jianche 开关决定匹配窗口标题黑名单(_MockStub)档位。
		if (Operators.CompareString(m_TaskStub, "off", TextCompare: false) != 0)
		{
			m_ModelStub = 1;
		}
		else
		{
			m_ModelStub = 11;
		}
		checked
		{
			// 在窗口标题黑名单中搜该进程文件名。
			while (Operators.CompareString(_MockStub[m_ModelStub], "", TextCompare: false) != 0)
			{
				string value = _MockStub[m_ModelStub];
				if (Strings.InStr("|" + Strings.UCase(_ClientStub), Strings.UCase(value)) == 0)
				{
					m_ModelStub++;
					continue;
				}
				flag = true;
				break;
			}
			// 依 cmd_jianche 开关决定匹配特征词黑名单(m_CandidateStub)档位。
			if (Operators.CompareString(serviceStub, "off", TextCompare: false) != 0)
			{
				_MethodStub = 1;
			}
			else
			{
				_MethodStub = 4;
			}
			// 在特征词黑名单(极域克星/破解工具等)中搜版本信息文本。
			while (Operators.CompareString(m_CandidateStub[_MethodStub], "", TextCompare: false) != 0)
			{
				string @string = m_CandidateStub[_MethodStub];
				if (Strings.InStr(text, @string) == 0)
				{
					_MethodStub++;
					continue;
				}
				flag2 = true;
				break;
			}
			if (flag)
			{
				// 命中窗口标题黑名单：按档位分级处置（杀进程/删文件/弹警告）。
				if (m_ModelStub > 10)
				{
					if (m_ModelStub > 16)
					{
						if (m_ModelStub > 21)
						{
							// 最高档：杀进程并删除原文件。
							processById.Kill();
							BeginInvoke(new MethodInvoker(PrintObject));
							processById.WaitForExit(1000);
							FileSystem.Kill(fileName);
						}
						else if (_ValueStub != 1)
						{
							// 禁用解压档：直接杀进程。
							processById.Kill();
							BeginInvoke(new MethodInvoker(PrintObject));
						}
					}
					else
					{
						processById.Kill();
						BeginInvoke(new MethodInvoker(PrintObject));
					}
				}
				else
				{
					BeginInvoke(new MethodInvoker(FlushObject));
				}
			}
			if (!flag2)
			{
				return;
			}
			// 命中特征词黑名单：按 _MethodStub 档位延后杀进程/删文件/弹警告。
			if (_MethodStub > 3)
			{
				if (_MethodStub != 4)
				{
					if (_MethodStub != 5)
					{
						if (_MethodStub != 6)
						{
							if (_MethodStub > 50)
							{
								processById.Kill();
								BeginInvoke(new MethodInvoker(PrintObject));
								processById.WaitForExit(1000);
								FileSystem.Kill(fileName);
							}
							else
							{
								processById.Kill();
								if (_MethodStub != 43)
								{
									BeginInvoke(new MethodInvoker(PrintObject));
								}
							}
						}
						else
						{
							BeginInvoke(new MethodInvoker(PrintObject));
							Thread.Sleep(2000);
							processById.Kill();
						}
					}
					else
					{
						BeginInvoke(new MethodInvoker(PrintObject));
						Thread.Sleep(2000);
						processById.Kill();
					}
				}
				else
				{
					Thread.Sleep(2000);
					processById.Kill();
				}
			}
			else
			{
				Thread.Sleep(2000);
				processById.Kill();
			}
		}
	}

	/// <summary>Timer_fhq 每 13s：防火墙状态检测——若用户启用了防火墙则强制关闭。</summary>
	/// <remarks>
	/// 副作用：执行 netsh 关闭所有配置文件防火墙、写注册表 EnableFirewall=0、
	/// 弹全屏警告；次数超 5 次则升级为 Form2 并提示重启电脑。
	/// </remarks>
	// Timer_fhq 每 N s：防火墙检测。读 Standard/Public 两个配置的 EnableFirewall，
	// 任一为 1 即判定“危害电子教室运行”：累计 m_ClassStub，≤5 次则放开 cmd、netsh 全
	// 配置关闭并写注册表 EnableFirewall=0 后弹 Form3；>5 次升级 Form2 全屏锁定 + Timer2。
	// 防火墙已关则收起提示并清零标记。
	// 副作用：改注册表（DisableCMD/EnableFirewall）、执行 netsh、弹/关全屏窗体。
	private void StopObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：各步相互独立，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		// 读标准/公用配置文件防火墙是否启用。
		object objectValue = null;
		Quiet(() => objectValue = RuntimeHelpers.GetObjectValue(ComposerStub.ManageObject(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\StandardProfile", "EnableFirewall", "")));
		object objectValue2 = null;
		Quiet(() => objectValue2 = RuntimeHelpers.GetObjectValue(ComposerStub.ManageObject(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\PublicProfile", "EnableFirewall", "")));
		// 任一配置启用了防火墙即判定“危害电子教室运行”。
		bool firewallOn = false;
		Quiet(() => firewallOn = Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(objectValue, "1", TextCompare: false), Operators.CompareObjectEqual(objectValue2, "1", TextCompare: false))));
		if (!firewallOn)
		{
			// 防火墙已关：若之前弹过提示则收起。
			if (m_DatabaseStub)
			{
				Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
			}
			m_DatabaseStub = false;
			return;
		}
		// 防火墙开启：累计违规次数。
		m_ClassStub++;
		if (m_ClassStub > 5)
		{
			// 尝试关闭失败超 5 次：升级为全屏锁屏警告并提示重启。
			Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
			Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming.Text = "你启用了防火墙，危害电子教室的运行！");
			Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming2.Text = "请重新启动电脑！");
			Quiet(() => ConfigurationStub.CalcObject.Form2.Show());
			Quiet(() => Timer2.Enabled = true);
			return;
		}
		// 强制关闭防火墙：放开 cmd、netsh 全配置文件关、写注册表 EnableFirewall=0。
		Quiet(() => ComposerStub.RunObject(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord));
		Quiet(() => Interaction.Shell("netsh advfirewall set allprofiles state off", AppWinStyle.Hide, Wait: true));
		Quiet(() => ComposerStub.RunObject(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\StandardProfile", "EnableFirewall", 0, RegistryValueKind.DWord));
		Quiet(() => ComposerStub.RunObject(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\PublicProfile", "EnableFirewall", 0, RegistryValueKind.DWord));
		m_DatabaseStub = true;
		// 弹全屏表格提示“强制关闭防火墙”。
		Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming.Text = "你启用了防火墙，危害电子教室的运行！");
		Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming2.Text = "现在助手强制关闭防火墙！");
		Quiet(() => ConfigurationStub.CalcObject.Form3.Show());
	}

	/// <summary>Timer_qdx 每 3s：“强大性”巡检——恢复被改的密码与两个 Run 自启项。</summary>
	/// <remarks>
	/// 副作用：改写 HKCU\Software\n（密码）、HKLM RUN\prozs、HKLM RUN\jfglzsn 及
	/// WOW6432Node 对应项；密码被改则弹全屏警告并锁屏。
	/// </remarks>
	// Timer_qdx 每 3s：“强大性”巡检。校验 HKCU\Software\n 的密码哈希是否等于基准
	// (_ComparatorStub)，不符则强制写回并弹 Form3；被改超过 25 次升级 Form2 全屏锁定。
	// 再校验两个 RUN 自启项 prozs/jfglzsn（32 位链为空则查 WOW6432Node），被改则按
	// 标准路径重写。
	// 副作用：改注册表（密码/Run 自启）、弹/关全屏窗体、可能启用 Timer2。
	private void NewObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：各步相互独立，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		_ = Marshal.SizeOf((object)unchecked((nint)IntPtr.Zero)) * 8;
		// 读 HKCU\Software\n（存密码哈希的十六进制值）。
		object objectValue = null;
		Quiet(() => objectValue = RuntimeHelpers.GetObjectValue(ComposerStub.ManageObject(Registry.CurrentUser, "Software", "n", "")));
		if (Operators.ConditionalCompareObjectNotEqual(objectValue, _ComparatorStub, TextCompare: false))
		{
			// 密码被改：累计次数并写回基准密码。
			orderStub++;
			Quiet(() => ComposerStub.RunObject(Registry.CurrentUser, "Software", "n", _ComparatorStub));
			// 弹全屏表格提示“强制恢复密码”。
			Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming.Text = "你修改了助手的密码！");
			Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming2.Text = "现在强制恢复密码！");
			Quiet(() => ConfigurationStub.CalcObject.Form3.Show());
			_AdapterStub = true;
			// 被改超过 25 次仍不收敛：升级为全屏锁屏警告并提示重启。
			if (orderStub > 25)
			{
				Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
				Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming.Text = "你修改了助手的密码！");
				Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming2.Text = "请重新启动电脑！");
				Quiet(() => ConfigurationStub.CalcObject.Form2.Show());
				Quiet(() => Timer2.Enabled = true);
			}
		}
		else
		{
			// 密码正常：若之前弹过提示则收起。
			if (_AdapterStub)
			{
				Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
			}
			_AdapterStub = false;
		}
		// 检查 RUN 自启项 prozs（32 位链，空则查 WOW6432Node 64 位链）。
		object objectValue2 = null;
		Quiet(() => objectValue2 = RuntimeHelpers.GetObjectValue(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", "")));
		if (Operators.ConditionalCompareObjectEqual(objectValue2, "", TextCompare: false))
		{
			Quiet(() => objectValue2 = RuntimeHelpers.GetObjectValue(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\WOW6432NODE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", "")));
		}
		// 检查 RUN 自启项 jfglzsn（32 位链，空则查 WOW6432Node 64 位链）。
		object objectValue3 = null;
		Quiet(() => objectValue3 = RuntimeHelpers.GetObjectValue(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "jfglzsn", "")));
		if (Operators.ConditionalCompareObjectEqual(objectValue3, "", TextCompare: false))
		{
			Quiet(() => objectValue3 = RuntimeHelpers.GetObjectValue(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\WOW6432NODE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "jfglzsn", "")));
		}
		// 任一项与基准值不符则按标准路径恢复两个自启项。
		bool tampered = false;
		Quiet(() => tampered = Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectNotEqual(objectValue2, m_TemplateStub, TextCompare: false), Operators.CompareObjectNotEqual(objectValue3, predicateStub, TextCompare: false))));
		if (tampered)
		{
			Quiet(() => ComposerStub.RunObject(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", Application.StartupPath + "\\przs.exe"));
			Quiet(() => ComposerStub.RunObject(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "jfglzsn", Application.StartupPath + "\\jfglzsn.exe"));
		}
	}

	/// <summary>Timer_jiyu 每 15s：极域电子教室巡检——校验注册参数并保障两个关键服务运行。</summary>
	/// <remarks>
	/// 副作用：检查/启动服务 m_MappingStub(tdfilefilter)与 m_WriterStub(tdnetfilter)、
	/// 比较极域注册表 ChannelId/AutoLogin 参数，被改则弹全屏警告并可能锁屏。
	/// </remarks>
	// Timer_jiyu 每 15s：极域电子教室巡检。按 stateStub(1=64位链/2=32位链)读 ChannelId
	// 与 AutoLogin，与基准(_ParserStub/_WrapperStub)不符则弹 Form3 并累计 messageStub，
	// >5 次升级 Form2 全屏锁定 + Timer2。随后（_PoolStub 时）刷新并检查两个关键服务
	// tdfilefilter(m_MappingStub)/tdnetfilter(m_WriterStub)：Stopped 视为“不存在”、
	// 非 Running 则尝试启动，均计 m_AdvisorStub，>5 次同样升级全屏锁定。
	// 副作用：读注册表、启停服务、弹/关全屏窗体、可能启用 Timer2。
	private void CompareObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：各步相互独立，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		int num5 = 0;
		int num6 = 0;
		if (stateStub == 1)
		{
			// 读极域 64 位链(Wow6432Node)的 ChannelId（信道号）/ AutoLogin（是否自动登录）。
			Quiet(() => num5 = Conversions.ToInteger(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\Wow6432Node\\TopDomain\\e-Learning Class\\Student", "ChannelId", "")));
			Quiet(() => num6 = Conversions.ToInteger(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\Wow6432Node\\TopDomain\\e-Learning Class\\Student", "AutoLogin", "")));
		}
		else if (stateStub == 2)
		{
			// 读极域 32 位链的 ChannelId / AutoLogin。
			Quiet(() => num5 = Conversions.ToInteger(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\TopDomain\\e-Learning Class\\Student", "ChannelId", "")));
			Quiet(() => num6 = Conversions.ToInteger(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\TopDomain\\e-Learning Class\\Student", "AutoLogin", "")));
		}
		// 参数与基准值不符：判定被改，累计并弹“请马上恢复，否则会锁屏”警告。
		if (num5 != _ParserStub || num6 != _WrapperStub)
		{
			messageStub++;
			Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming.Text = "你修改了极域电子教室的参数！");
			Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming2.Text = "请马上恢复，否则会锁屏！");
			Quiet(() => ConfigurationStub.CalcObject.Form3.Show());
			_ConnectionStub = true;
		}
		else
		{
			// 参数正常：收起之前的提示窗。
			if (_ConnectionStub)
			{
				Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
			}
			_ConnectionStub = false;
		}
		// 参数被改超过 5 次：升级为全屏锁屏警告。
		if (messageStub > 5)
		{
			Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
			Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming.Text = "你修改了极域电子教室的参数！");
			Quiet(() => ConfigurationStub.CalcObject.Form2.Show());
			Quiet(() => Timer2.Enabled = true);
		}
		if (_PoolStub)
		{
			// 刷新极域两个服务并获得最新状态。
			Quiet(() => m_MappingStub.Refresh());
			Quiet(() => m_WriterStub.Refresh());
			bool missing = false;
			Quiet(() => missing = m_MappingStub.Status == (ServiceControllerStatus)0 || m_WriterStub.Status == (ServiceControllerStatus)0);
			if (missing)
			{
				// 服务不存在：累计并提示。
				m_AdvisorStub++;
				Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming.Text = "极域电子教室的2个重要服务不存在！");
				Quiet(() => ConfigurationStub.CalcObject.Form3.Show());
				m_PrinterStub = true;
			}
			else
			{
				bool notRunning = false;
				Quiet(() => notRunning = m_MappingStub.Status != ServiceControllerStatus.Running || m_WriterStub.Status != ServiceControllerStatus.Running);
				if (notRunning)
				{
					// 两服务都非 running：尝试启动它们。
					Quiet(() => m_MappingStub.Start());
					Quiet(() => m_WriterStub.Start());
					m_AdvisorStub++;
					Quiet(() => ConfigurationStub.CalcObject.Form3.shuoming.Text = "极域电子教室的2个重要服务停止！");
					Quiet(() => ConfigurationStub.CalcObject.Form3.Show());
					m_PrinterStub = true;
				}
				else
				{
					// 两服务恢复正常：收起提示。
					if (m_PrinterStub)
					{
						Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
					}
					m_PrinterStub = false;
				}
			}
		}
		// 服务问题累计超 5 次：升级为全屏锁屏警告。
		if (m_AdvisorStub > 5)
		{
			Quiet(() => ConfigurationStub.CalcObject.Form3.Close());
			Quiet(() => ConfigurationStub.CalcObject.Form2.shuoming.Text = "极域电子教室的2个重要服务停止！");
			Quiet(() => ConfigurationStub.CalcObject.Form2.Show());
			Quiet(() => Timer2.Enabled = true);
		}
	}

	/// <summary>Timer_updatehosts 周期刷新：反复联网拉取线上黑名单写 hosts，3 次后改为 60s 一次。</summary>
	/// <remarks>副作用：下载并覆盖 hosts，备份为 hosts2。</remarks>
	private void RestartObject(object sender, EventArgs e)
	{
		// 再次拉取线上黑名单并写 hosts。
		QueryObject("http://" + m_StrategyStub + "/hmd_net.txt", "on");
		if (globalStub)
		{
			// 备份当前 hosts 为 hosts2（撤掉只读/隐藏属性）。
			File.SetAttributes(_TokenStub + "2", FileAttributes.Normal);
			File.Copy(_TokenStub, _TokenStub + "2", overwrite: true);
			Timer_updatehosts.Enabled = false;
		}
		checked
		{
			// 满 3 次后把刷新周期加大到 60s 一次。
			_AttributeStub++;
			if (_AttributeStub > 3L)
			{
				Timer_updatehosts.Interval = 60000;
			}
		}
	}

	/// <summary>Timer_route 每 11s：route.exe 的 IFEO 劫持检测——Debugger 被设为 null 则复原。</summary>
	/// <remarks>副作用：改写 HKLM IFEO\route.exe 的 Debugger 值。</remarks>
	private void SetupObject(object sender, EventArgs e)
	{
		// 检测 IFEO 劫持：route.exe 的 Debugger 若已被清除(null)视为正常。
		if (Operators.CompareString(Conversions.ToString(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\route.exe", "Debugger", "")), "null", TextCompare: false) == 0)
		{
			if (dispatcherStub)
			{
				ConfigurationStub.CalcObject.Form3.Close();
			}
			dispatcherStub = false;
			return;
		}
		checked
		{
			// route.exe 的 Debugger 被修改：累计违约次数。
			infoStub++;
			if (infoStub > 5)
			{
				// 违约超 5 次：升级为全屏锁屏警告。
				ConfigurationStub.CalcObject.Form3.Close();
				ConfigurationStub.CalcObject.Form2.shuoming.Text = "你修改了小助手r设置！";
				ConfigurationStub.CalcObject.Form2.shuoming2.Text = "请重新启动电脑！";
				ConfigurationStub.CalcObject.Form2.Show();
				Timer2.Enabled = true;
			}
			else
			{
				// 违约未过 5 次：重新拉取线上黑名单并写 hosts 作为“修正”。
				QueryObject("http://" + m_StrategyStub + "/hmd_net.txt", "on");
				dispatcherStub = true;
				ConfigurationStub.CalcObject.Form3.shuoming.Text = "你修改了小助手r设置！";
				ConfigurationStub.CalcObject.Form3.shuoming2.Text = "现在助手强制恢复！";
				ConfigurationStub.CalcObject.Form3.Show();
			}
		}
	}

	/// <summary>主窗体 Load 事件：系统初始化——生成随机防杀名、加载守卫名单、装 WMI 监听、记基准值。</summary>
	/// <remarks>
	/// 副作用：隐藏主窗体、生成随机文件名副本、写 WMI Win32_Process 创建监听、启动极域服务与巡检 Timer、
	/// 杀害 任务管理器(taskmgr)，存密码、prozs、jfglzsn 三个基准值。
	/// </remarks>
	// 窗体 Load 初始化：隐藏窗体、按“月×日”种子生成随机守护名（字母版+数字版）、读取策略
	// 开关（dzjs/usb_jianche/shadu_jianche/cmd_jianche）、初始化两条窗口标题黑名单
	// （_MockStub 28 项 / m_CandidateStub 78 项）、杀掉任务管理器、注册 WMI 进程创建监听
	// （触发 PrepareObject）、读取极域基准参数并决定巡检状态(stateStub/Timer_jiyu)、检查极域
	// 两服务并置 _PoolStub、记录密码与两个 Run 项基准值、最后读 gaowei。
	// 副作用：大量注册表读写、杀进程、启停服务、注册 WMI 监听、启用多个 Timer。
	private void RegisterObject(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：各步相互独立，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		// 隐藏主窗体（后台运行）。
		Hide();
		// 以“月×日”为种子，按奇偶生成 4 位字母随机名。
		int num5 = 0;
		Quiet(() => num5 = checked(DateAndTime.Month(DateAndTime.Now) * DateAndTime.Day(DateAndTime.Now)));
		int num6 = num5 % 7;
		int num7 = num5 % 9;
		int num8 = num5 % 5;
		int num9 = num5 % 3;
		string text = ((num5 % 2 != 0)
			? checked(Conversions.ToString(Strings.Chr(97 + num7)) + Conversions.ToString(Strings.Chr(98 + num6)) + Conversions.ToString(Strings.Chr(101 + num9)) + Conversions.ToString(Strings.Chr(99 + num8)))
			: checked(Conversions.ToString(Strings.Chr(97 + num6)) + Conversions.ToString(Strings.Chr(98 + num7)) + Conversions.ToString(Strings.Chr(101 + num8)) + Conversions.ToString(Strings.Chr(99 + num9))));
		ComposerStub.m_WatcherStub = text;
		ComposerStub._TestsStub = text + ".exe";
		// 用同一随机种子生成 5 位数字信息（备用/防杀副本名）。
		Quiet(() => VBMath.Randomize(num5));
		long num10 = 0;
		Quiet(() => num10 = checked((long)Math.Round((double)VBMath.Rnd() * 100000.0 * 3.0 + 1.0)));
		string text2 = "";
		for (int num11 = 1; num11 <= 5; num11++)
		{
			long num12 = checked(unchecked(num10 % 10L) + 105L);
			text2 = Conversions.ToString(Strings.Chr(checked((int)num12))) + text2;
			num10 /= 10L;
		}
		// 数字版随机名（防杀副本）。
		ComposerStub.m_WatcherStub = text2;
		ComposerStub._TestsStub = text2 + ".exe";
		m_BridgeStub = "C:\\Program Files (x86)\\" + Strings.Mid(text2, 2, 4);
		// 读开关：dzjs（电子教室路径/名称）、usb_jianche、shadu_jianche、cmd_jianche。
		Quiet(() => m_ServerStub = Conversions.ToString(ComposerStub.ManageObject(Registry.CurrentUser, "Software\\jfglzs", "dzjs", "")));
		Quiet(() => proxyStub = Conversions.ToString(ComposerStub.ManageObject(Registry.CurrentUser, "Software\\jfglzs", "usb_jianche", "")));
		Quiet(() => m_TaskStub = Conversions.ToString(ComposerStub.ManageObject(Registry.CurrentUser, "Software\\jfglzs", "shadu_jianche", "")));
		Quiet(() => serviceStub = Conversions.ToString(ComposerStub.ManageObject(Registry.CurrentUser, "Software\\jfglzs", "cmd_jianche", "")));
		// dzjs 逗号分割为数组：第 0 项为主程序路径/名称。
		Quiet(() => m_AttrStub = Strings.Split(m_ServerStub, ","));
		// 根据 dzjs 判定电子教室巡检模式（itemStub：0=不巡检，1=进程名，2=路径）。
		string dzjsMain = (m_AttrStub != null && m_AttrStub.Length != 0) ? m_AttrStub[0] : "";
		if (Operators.CompareString(dzjsMain, "other", TextCompare: false) == 0 || Operators.CompareString(dzjsMain, "", TextCompare: false) == 0)
		{
			itemStub = 0;
		}
		else if (Strings.InStr(dzjsMain, "\\") == 0)
		{
			itemStub = 1;
		}
		else
		{
			itemStub = 2;
		}
		// 主程序的完整路径/名称基准值，及用于进程存活检查的进程名（去 .exe）。
		_AnnotationStub = dzjsMain;
		Quiet(() => helperStub = Strings.Replace(Path.GetFileName(_AnnotationStub), ".exe", ""));
		// ===== 窗口标题黑名单之一（_MockStub，索引 1..28）=====
		string[] mockTitles =
		{
			"|备用", "|备用", "|备用", "|360safe.exe", "|HipsTray.exe", "|QQPCTray.exe",
			"|360taskmgr", "|QQPCNetFlow.exe", "|360netman.exe", "|iu杀毒", "进程", "任务管理",
			"虚拟桌面", "|Minesweeper", "|winmine.exe", "|solitaire.exe", "|winrarrr.exe",
			"|wzmainnn.exe", "|bandizippp.exe", "|7zFMMM.exe", "|360zippp.exe", "掌控课堂",
			"夕颜若雪工具箱", "极域", "课堂狂欢器", "电子教室", "吾爱破解", "|NoTopDomain"
		};
		Quiet(() =>
		{
			for (int i = 0; i < mockTitles.Length; i++)
			{
				_MockStub[i + 1] = mockTitles[i];
			}
		});
		// ===== 窗口标题黑名单之二（进程/极域克星等工具，m_CandidateStub，索引 1..78）=====
		string[] candidateTitles =
		{
			"Windows 命令处理程序", "Windows Command Processor", "Windows PowerShell", "注册表编辑器",
			"Microsoft 管理控制台", "任务管理器", "PC Hunter", "IceSword", "Wsyscheck", "SnipeSword",
			"Process Explorer", "狡兔二窟", "Process-X", "Process Master", "PrcView", "Process Viewer",
			"PowerTool", "Windows Kernel Explorer", "FTCleaner", "Process Lasso", "process manager",
			"Process Hacker", "ProcessOVER", "Dexpot", "Deskman", "iDesktop", "YtMDesk", "DexpotProPortable",
			"Desktops", "Wise Desktop", "VDesktop", "MagicDesktop", "MultiDesk", "小宝虚拟桌面",
			"系统配置实用程序", "资源和性能监视器", "Special Setting Program", "瑞星防火墙", "火绒剑",
			"超级进程王", "OpenArk", "Procmon", "GameBar", "Registry Workshop", "屏幕键盘",
			"暂 时 备 用", "暂 时 备 用", "暂 时 备 用", "暂 时 备 用", "暂 时 备 用", "极域杀手",
			"极域墓地制造器", "极域杀死", "翘课", "夕颜若雪工具箱", "学生机房Hack助手", "再见极域",
			"KillControl", "去除控制", "MsgFlood", "极域工具包", "Astrum For Online Classroom",
			"JiYu Trainer", "掌控课堂", "FuckMythware", "Hello Teacher", "JIYUPLUS", "极域Tool",
			"微机课救星", "极域X", "UnMythware", ComposerStub.m_StubConfiguration, "BITS管理实用程序",
			"DzjsTools", "SkiesKiller", ComposerStub.objectConfiguration, "MultiDeskTop应用程序",
			"极域电子教室克星"
		};
		Quiet(() =>
		{
			for (int i = 0; i < candidateTitles.Length; i++)
			{
				m_CandidateStub[i + 1] = candidateTitles[i];
			}
		});
		// 黑名单标题总数（_SpecificationStub 亦被 QueryObject 用作 m_CandidateStub 起始偏移）。
		_SpecificationStub = candidateTitles.Length;
		// 杀掉任务管理器进程（防用户结束电子教室相关进程）。
		Process[] processesByName = null;
		Quiet(() => processesByName = Process.GetProcessesByName("taskmgr"));
		if (processesByName != null && processesByName.Length != 0)
		{
			Quiet(processesByName[0].Kill);
		}
		// 注册 WMI 进程创建事件监听（新进程一出现即触发 PrepareObject 拦截）。
		WqlEventQuery query = new WqlEventQuery("__InstanceCreationEvent", new TimeSpan(0, 0, 1), "TargetInstance ISA 'Win32_Process'");
		Quiet(() =>
		{
			_FacadeStub = new ManagementEventWatcher(query);
			_FacadeStub.EventArrived += PrepareObject;
			_FacadeStub.Start();
		});
		// 读极域 64 位链 ChannelId/AutoLogin 作基准值（读不到 ChannelId=0 则回退 32 位链）。
		Quiet(() => _ParserStub = Conversions.ToInteger(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\Wow6432Node\\TopDomain\\e-Learning Class\\Student", "ChannelId", "")));
		Quiet(() => _WrapperStub = Conversions.ToInteger(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\Wow6432Node\\TopDomain\\e-Learning Class\\Student", "AutoLogin", "")));
		if (_ParserStub != 0)
		{
			// 64 位链有效：极域巡检状态=1，启用 Timer_jiyu。
			stateStub = 1;
			Quiet(() => Timer_jiyu.Enabled = true);
		}
		else
		{
			Quiet(() => _ParserStub = Conversions.ToInteger(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\TopDomain\\e-Learning Class\\Student", "ChannelId", "")));
			Quiet(() => _WrapperStub = Conversions.ToInteger(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\TopDomain\\e-Learning Class\\Student", "AutoLogin", "")));
			if (_ParserStub != 0)
			{
				// 32 位链有效：极域巡检状态=2，启用 Timer_jiyu。
				stateStub = 2;
				Quiet(() => Timer_jiyu.Enabled = true);
			}
		}
		// 极域两个关键服务（tdfilefilter/tdnetfilter）状态检查。
		Quiet(() =>
		{
			if (m_MappingStub.Status == (ServiceControllerStatus)0 || m_WriterStub.Status == (ServiceControllerStatus)0)
			{
				_PoolStub = false;
				return;
			}
			// 服务存在但停止时尝试启动。
			if (m_MappingStub.Status == ServiceControllerStatus.Stopped || m_WriterStub.Status == ServiceControllerStatus.Stopped)
			{
				m_MappingStub.Start();
				m_WriterStub.Start();
			}
			Thread.Sleep(1000);
			// 两服务均 running 才开启后续服务巡检。
			if (m_MappingStub.Status == ServiceControllerStatus.Running && m_WriterStub.Status == ServiceControllerStatus.Running)
			{
				_PoolStub = true;
			}
		});
		// 记基准值：密码哈希(HKCU\Software\n)、RUN\prozs、RUN\jfglzsn（32 位链为空则回退 WOW6432Node）。
		Quiet(() => _ComparatorStub = Conversions.ToString(ComposerStub.ManageObject(Registry.CurrentUser, "Software", "n", "")));
		Quiet(() => m_TemplateStub = Conversions.ToString(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", "")));
		if (Operators.CompareString(m_TemplateStub, "", TextCompare: false) == 0)
		{
			Quiet(() => m_TemplateStub = Conversions.ToString(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\WOW6432NODE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", "")));
		}
		Quiet(() => predicateStub = Conversions.ToString(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "jfglzsn", "")));
		if (Operators.CompareString(predicateStub, "", TextCompare: false) == 0)
		{
			Quiet(() => predicateStub = Conversions.ToString(ComposerStub.ManageObject(Registry.LocalMachine, "SOFTWARE\\WOW6432NODE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "jfglzsn", "")));
		}
		// 记录“强大性”高频模式开关 gaowei(DWORD)，供后续界面/模式判断。
		Quiet(() => _ValueStub = Conversions.ToInteger(ComposerStub.ManageObject(Registry.CurrentUser, "Software\\jfglzs", "gaowei", 2)));
	}

	/// <summary>判断指定进程名是否有存活进程。</summary>
	/// <param name="processName">进程名（不含 .exe）。</param>
	/// <returns>有则该进程存活返回 true，否则 false。</returns>
	private bool ResetObject(string processName)
	{
		if (Process.GetProcessesByName(processName).Length <= 0)
		{
			return false;
		}
		return true;
	}

	/// <summary>枚举本机物理网络适配器，返回其首个有效 IPv4 地址。</summary>
	/// <returns>有线网卡当前 IPv4 地址；无则返回空字符串。</returns>
	// 返回第一个“正在启用(Up)且描述不含 virtual”的物理网卡的 IPv4 地址；
	// 找不到时返回空串。副作用：枚举网络接口。
	public string GetWiredNetworkIP()
	{
		// 原方法带 On Error Resume Next：逐网卡/逐地址读取，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		string result = "";
		NetworkInterface[] allNetworkInterfaces = null;
		Quiet(() => allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces());
		if (allNetworkInterfaces == null)
		{
			return string.Empty;
		}
		for (int num5 = 0; num5 < allNetworkInterfaces.Length; num5++)
		{
			NetworkInterface networkInterface = allNetworkInterfaces[num5];
			// 跳过虚拟网卡与非 Up 状态（如断开的网卡）。
			bool skipInterface = false;
			Quiet(() => skipInterface = networkInterface.Description.ToLower().Contains("virtual") || networkInterface.OperationalStatus != OperationalStatus.Up);
			if (skipInterface)
			{
				continue;
			}
			// 在该网卡的单播地址中找 IPv4 且非回环的地址。
			IEnumerator<UnicastIPAddressInformation> enumerator = null;
			bool found = false;
			Quiet(() =>
			{
				enumerator = networkInterface.GetIPProperties().UnicastAddresses.GetEnumerator();
				while (enumerator.MoveNext())
				{
					UnicastIPAddressInformation current = enumerator.Current;
					if (current.Address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(current.Address))
					{
						continue;
					}
					result = current.Address.ToString();
					found = true;
					return;
				}
			});
			Quiet(() => enumerator?.Dispose());
			if (found)
			{
				return result;
			}
		}
		return string.Empty;
	}

	// 统计字符串 needle 在 haystack 中出现的次数（等价 VB InStr 循环，不重叠计数）。
	private int RemoveObject(string needle, string haystack)
	{
		int start = 1;
		checked
		{
			int num = default(int);
			while (true)
			{
				start = Strings.InStr(start, haystack, needle);
				if (start == 0)
				{
					break;
				}
				start++;
				num++;
			}
			return num;
		}
	}

	// 检测电子教室主程序（_AnnotationStub）的进程状态：无进程、或按主模块路径（不区分大小写）
	// 均无匹配 → NotFound；进程不响应 → NotResponding；存在被挂起线程 → Suspended；否则 Running。
	// 副作用：枚举进程并读取 MainModule.FileName。
	public ProcessStatus CheckProcessStatus(string processName)
	{
		checked
		{
			ProcessStatus result;
			try
			{
				Process[] processesByName = Process.GetProcessesByName(processName);
				if (processesByName.Length != 0)
				{
					Process process = processesByName[0];
					int num = processesByName.Length - 1;
					int i;
					for (i = 0; i <= num; i++)
					{
						process = processesByName[i];
						if (Operators.CompareString(Strings.UCase(process.MainModule.FileName), Strings.UCase(_AnnotationStub), TextCompare: false) == 0)
						{
							break;
						}
					}
					result = ((i == processesByName.Length) ? ProcessStatus.NotFound : ((!process.Responding) ? ProcessStatus.NotResponding : (FindObject(process) ? ProcessStatus.Suspended : ProcessStatus.Running)));
				}
				else
				{
					result = ProcessStatus.NotFound;
				}
			}
			catch (Exception)
			{
					result = ProcessStatus.NotResponding;
				}
			return result;
		}
	}

	// 判断进程是否存在处于 Wait + Suspended（被挂起）状态的线程。
	private bool FindObject(Process process)
	{
		foreach (ProcessThread thread in process.Threads)
		{
			if (thread.ThreadState == System.Diagnostics.ThreadState.Wait && thread.WaitReason == ThreadWaitReason.Suspended)
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>Timer4 每 1s：把第二验证窗体 Form4 置前显示（双重密码验证）。</summary>
	/// <remarks>副作用：弹出全屏摸底验证窗体 Form4。</remarks>
	private void ListObject(object sender, EventArgs e)
	{
		if (!ConfigurationStub.CalcObject.Form4.Visible)
		{
			ConfigurationStub.CalcObject.Form4.Show();
		}
	}

	/// <summary>主窗体关闭时：停止并释放 WMI 进程创建监听器。</summary>
	private void FillObject(object sender, FormClosingEventArgs e)
	{
		if (_FacadeStub != null)
		{
			_FacadeStub.Stop();
			_FacadeStub.Dispose();
		}
	}

	/// <summary>命中窗口标题黑名单时，弹全屏表格提示违规详情（_MethodStub 区分场景）。</summary>
	/// <remarks>副作用：显示 Form3 并写入标题后缀（随机副本名）。</remarks>
	private void PrintObject()
	{
		ConfigurationStub.CalcObject.Form3.shuoming.Text = "你运行的软件违规！如有误判，请老师拍照与作者QQ联系。";
		if (_MethodStub == 6)
		{
			ConfigurationStub.CalcObject.Form3.shuoming.Text = "注：电脑死机时，不能用任务管理器，可同时按ctrl+alt+del三个键，点 注销 ，电脑不会自动还原。";
		}
		// 解压类软件（压缩工具）场景专用提示。
		if ((m_ModelStub >= 17) & (m_ModelStub <= 21))
		{
			ConfigurationStub.CalcObject.Form3.shuoming.Text = "本电脑禁止使用解压软件，如果确有需要，请老师来退出小助手。";
		}
		ConfigurationStub.CalcObject.Form3.shuoming3.Text = "w4yw4y3tq3yszz" + Strings.Replace(_ClientStub, ".exe", "") + "mmfnfxhghrts";
		ConfigurationStub.CalcObject.Form3.Show();
	}

	/// <summary>命中杀毒/虚拟机类进程名单时，弹全屏锁屏警告（Form2）并启用 Timer2 锁定。</summary>
	/// <remarks>副作用：显示全屏锁屏窗体 Form2，绑定禁用 timer 轮询。</remarks>
	private void FlushObject()
	{
		ConfigurationStub.CalcObject.Form2.shuoming.Text = "你运行了杀毒类、虚拟机类的软件！危害电子教室运行，如有误判，请老师拍照与作者QQ联系。";
		ConfigurationStub.CalcObject.Form2.shuoming3.Text = "gyhrw4yw4y3tq3yszz" + Strings.Replace(_ClientStub, ".exe", "") + "mmfnfxhghrts";
		ConfigurationStub.CalcObject.Form2.Show();
		Timer2.Enabled = true;
	}

	/// <summary>拉取线上黑名单 TXT 并解析写入 hosts，支持“on/off”两种工作模式。</summary>
	/// <param name="url">线上黑名单 URL。</param>
	/// <param name="mode">模式（on=启用合入 hosts）。</param>
	/// <remarks>副作用：联网下载并覆盖 hosts 文件，保留备份 hosts2。</remarks>
	// 下载 url 的 hosts 模板并合并进 _TokenStub：扫描“视频网站：/产品名：/IP地址：”
	// 三个标记行定位段落边界；收集旧 hosts 中已有的“127.0.0.1 域名”去重；按段落地把模板
	// 域名追加为“127.0.0.1 域名”（mode=="off" 时额外并入视频网站~产品名之间一段）。
	// 另：把“产品名”段落拷进 m_CandidateStub（自 _SpecificationStub+1 起），为“IP地址”
	// 段落逐条 route add，并把 route.exe 的 IFEO Debugger 设为 null（禁用原行为）。
	// 成功后落盘 hosts、加只读/隐藏/系统属性、关 DisableCMD、刷新 DNS。
	// 副作用：联网下载、写 hosts、改 IFEO/DisableCMD 注册表、执行 route/ipconfig、改数组字段。
	private void QueryObject(string url, string mode)
	{
		// 原方法带 On Error Resume Next：下载/解析/写盘各步独立，单步失败跳过继续。
		void Quiet(Action action)
		{
			try
			{
				action();
			}
			catch
			{
			}
		}

		// 网络不可用则放弃。
		bool online = false;
		Quiet(() => online = IsPortOpen("www.baidu.com", 443));
		if (!online)
		{
			globalStub = false;
			return;
		}
		// 下载模板到 c:\1.txt 并读取。
		string text = "c:\\1.txt";
		Quiet(() =>
		{
			using WebClient webClient = new WebClient();
			webClient.DownloadFile(url, text);
		});
		string[] array = null;
		Quiet(() => array = File.ReadAllLines(text));
		if (array == null || array.Length == 0 || Strings.InStr(array[0], "www.") == 0)
		{
			globalStub = false;
			return;
		}
		// 扫描模板标记行：定位“视频网站/产品名/IP地址”三段的边界下标。
		int num6 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		foreach (string left in array)
		{
			if (Operators.CompareString(left, "视频网站：", TextCompare: false) == 0)
			{
				num8 = num6 - 1;
				num9 = num6 + 1;
			}
			if (Operators.CompareString(left, "产品名：", TextCompare: false) == 0)
			{
				num10 = num6 - 1;
				num11 = num6 + 1;
			}
			if (Operators.CompareString(left, "IP地址：", TextCompare: false) == 0)
			{
				num12 = num6 - 1;
				num13 = num6 + 1;
			}
			num6++;
		}
		int num14 = num6 - 1;
		// 读旧 hosts，收集其中已有的“127.0.0.1 域名”条目。
		Quiet(() => File.SetAttributes(_TokenStub, FileAttributes.Normal));
		string text2 = null;
		Quiet(() => text2 = File.ReadAllText(_TokenStub));
		HashSet<string> hashSet = new HashSet<string>();
		if (text2 != null)
		{
			foreach (string text3 in text2.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None))
			{
				if (!text3.Trim().StartsWith("127.0.0.1"))
				{
					continue;
				}
				string[] array5 = text3.Trim().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (array5.Length > 1)
				{
					hashSet.Add(array5[1].ToLower());
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder(text2);
		stringBuilder.AppendLine();
		// 追加模板中第 index 行解析出的域名（已存在则跳过）。
		void AppendHostLine(int index)
		{
			if (index < 0 || index >= array.Length)
			{
				return;
			}
			string line = array[index];
			if (string.IsNullOrEmpty(line.Trim()))
			{
				return;
			}
			string host = line.Trim().Split('/')[0].Replace("http://", "").Replace("https://", "").ToLower();
			if (hashSet.Contains(host))
			{
				return;
			}
			stringBuilder.AppendLine("127.0.0.1 " + host);
		}
		// 段落一：[文件头 .. 视频网站前]。
		for (int num17 = 0; num17 <= num8; num17++)
		{
			AppendHostLine(num17);
		}
		// 段落二（仅 mode=="off"）：[视频网站后 .. 产品名前]。
		if (Operators.CompareString(mode, "off", TextCompare: false) == 0)
		{
			for (int num20 = num9; num20 <= num10; num20++)
			{
				AppendHostLine(num20);
			}
		}
		// 把“产品名”段落（num11..num12）拷进 m_CandidateStub（自 _SpecificationStub+1 起）。
		Quiet(() =>
		{
			int num21 = _SpecificationStub + 1;
			for (int num5 = num11; num5 <= num12; num5++)
			{
				m_CandidateStub[num21] = array[num5];
				num21++;
			}
		});
		// 为“IP地址”段落（num13..num14）逐条添加主机路由。
		Quiet(() => ComposerStub.ComputeObject(Registry.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\route.exe"));
		Quiet(() =>
		{
			for (int num26 = num13; num26 <= num14; num26++)
			{
				string text6 = array[num26];
				Interaction.Shell("route add  " + text6 + " mask 255.255.255.255 0.0.0.0 metric 1", AppWinStyle.Hide, Wait: true);
			}
		});
		// route.exe 的 IFEO Debugger 置 null，落盘 hosts 并加只读/隐藏/系统属性。
		Quiet(() => ComposerStub.RunObject(Registry.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\route.exe", "Debugger", "null"));
		Quiet(() => File.WriteAllText(_TokenStub, stringBuilder.ToString()));
		globalStub = true;
		Quiet(() => File.SetAttributes(_TokenStub, File.GetAttributes(_TokenStub) | FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System));
		Quiet(() => ComposerStub.RunObject(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord));
		Quiet(() => Interaction.Shell("ipconfig /flushdns", AppWinStyle.Hide, Wait: true));
	}

	/// <summary>网络可达性检测：Ping 指定主机。</summary>
	/// <param name="host">目标主机名/IP。</param>
	/// <param name="timeout">超时毫秒数。</param>
	/// <returns>可达返回 true，否则 false。</returns>
	private bool PushObject(string host, int timeout)
	{
		bool result;
		if (NetworkInterface.GetIsNetworkAvailable())
		{
			try
			{
				result = new Ping().Send(host, timeout).Status == IPStatus.Success;
			}
			catch (Exception)
			{
					result = false;
				}
		}
		else
		{
			result = false;
		}
		return result;
	}

	/// <summary>TCP 端口连通性检测。</summary>
	/// <param name="hostname">目标主机。</param>
	/// <param name="port">目标端口。</param>
	/// <param name="timeout">连接超时（毫秒，默认 2000）。</param>
	/// <returns>端口可连通返回 true，否则 false。</returns>
	public bool IsPortOpen(string hostname, int port, int timeout = 2000)
	{
		bool result;
		try
		{
			using TcpClient tcpClient = new TcpClient();
			IAsyncResult asyncResult = tcpClient.BeginConnect(hostname, port, null, null);
			if (!asyncResult.AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(timeout)))
			{
				result = false;
			}
			else
			{
				tcpClient.EndConnect(asyncResult);
				result = tcpClient.Connected;
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	/// <summary>强制关机：先提升 SE_SHUTDOWN_PRIVILEGE 特权，再调用 NtShutdownSystem(2) 混合关机。</summary>
	/// <remarks>危险操作：立即强制关机/重启，不保存数据。</remarks>
	public static void ForceShutdown()
	{
		int int_ = 0;
		// RtlAdjustPrivilege(19=SE_SHUTDOWN_PRIVILEGE, 1=启用)。
		RtlAdjustPrivilege(19, 1, 0, ref int_);
		// NtShutdownSystem(2)：SHUTDOWN_NRESTART=2，即关机并重启。
		NtShutdownSystem(2);
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && _ReponseStub != null)
			{
				_ReponseStub.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	/// <summary>设计器样板：创建全部 Timer 控件并设置周期、窗口属性（隐藏、无边框、最小化）。</summary>
	/// <remarks>仅配置 Timer 间隔与主窗体外观，不启动监控逻辑；此为设计器生成的初始化函数。</remarks>
	[DebuggerStepThrough]
	private void DisableObject()
	{
		_ReponseStub = new Container();
		// ===== 十个监控/业务 Timer 初始化（周期见各行）=====
		Timer1 = new System.Windows.Forms.Timer(_ReponseStub);
		Timer2 = new System.Windows.Forms.Timer(_ReponseStub);
		Timer_main = new System.Windows.Forms.Timer(_ReponseStub);
		Timer_usb = new System.Windows.Forms.Timer(_ReponseStub);
		Timer_dzjs = new System.Windows.Forms.Timer(_ReponseStub);
		Timer_wangluo = new System.Windows.Forms.Timer(_ReponseStub);
		Timer_jcm = new System.Windows.Forms.Timer(_ReponseStub);
		Timer_fhq = new System.Windows.Forms.Timer(_ReponseStub);
		Timer_qdx = new System.Windows.Forms.Timer(_ReponseStub);
		Timer4 = new System.Windows.Forms.Timer(_ReponseStub);
		Timer_jiyu = new System.Windows.Forms.Timer(_ReponseStub);
		Timer3 = new System.Windows.Forms.Timer(_ReponseStub);
		Timer_updatehosts = new System.Windows.Forms.Timer(_ReponseStub);
		Timer_route = new System.Windows.Forms.Timer(_ReponseStub);
		SuspendLayout();
		// Timer1(6s)：守卫自愈 zmserv/przs；Timer2(1s)：锁屏。
		Timer1.Interval = 6000;
		Timer2.Interval = 1000;
		Timer_main.Enabled = true;
		Timer_main.Interval = 3000;
		Timer_usb.Interval = 5000;
		Timer_dzjs.Interval = 16000;
		Timer_wangluo.Interval = 17000;
		Timer_jcm.Interval = 5000;
		Timer_fhq.Interval = 13000;
		Timer_qdx.Interval = 3000;
		Timer4.Interval = 1000;
		Timer_jiyu.Interval = 15000;
		Timer3.Interval = 1000;
		Timer_updatehosts.Interval = 10000;
		Timer_route.Interval = 11000;
		// 主窗体外观：隐藏、无边框、不在任务栏、最小化。
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(384, 379);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "Form1";
		base.ShowInTaskbar = false;
		base.WindowState = FormWindowState.Minimized;
		ResumeLayout(performLayout: false);
	}
}

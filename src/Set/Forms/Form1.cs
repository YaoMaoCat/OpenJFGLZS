using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;
using Microsoft.Win32;
using WindowsApplication1.Internal;

namespace WindowsApplication1;

// =============================================================================
// Form1.cs —— set.exe 的主设置窗体（策略/密码/浏览器与系统限制的核心逻辑）
//
// 这是 set.exe 的功能中枢：从 HKCU\Software\jfglzs 读取各策略开关（dzjs、
// usb_jianche、cmd_jianche、win_jian、bianhao、games_jianche、xiazai、gaowei、
// zcb、zhuye 等）并渲染到界面，保存时写回；同时承担大量与“学生机防护”相关的
// 落盘操作：hosts 文件备份/还原、浏览器主页与下载限制、禁用有效索引、安装 IE/
// 极速/QQ 浏览器、建立 c:\windows\jf 目录、清理桌面假快捷方式并拷回真实浏览器
// exe、随机进程名反制、屏幕保护/锁定相关设置等。窗体关闭前把临时策略写回注册表。
// 恒久命名说明：本文件字段/方法与 set 其它文件一致采用 de4dot 的
// Advisor/Reader 混淆词缀（如 QueryReader=注册表写、ReflectReader=注册表读、
// CallbackAdvisor.QueryReader/ReflectReader=注册表读写辅助），具体业务角色见
// 各方法注释。Form1 是 My.Forms 唯一真正使用的宿主（My.Forms.Form1）。
// =============================================================================

[DesignerGenerated]
public class Form1 : Form
{
	// 壁纸显示风格的枚举（对应 SystemParametersInfo 的第三参数意义）。
	public enum WallpaperStyle
	{
		Tiled = 1,
		Centered = 2,
		Stretched = 6
	}

	// —— 以下为 DllImport 用到的矩形结构。RECT 供 ClipCursor 锁定鼠标区域。
	public struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	// —— 关键路径/域名常量（用途见构造函数中的赋值）。
	// hosts 文件全路径（被本程序拦截/恢复的对象，等价 _DicAdvisor）。
	private string _DefinitionAdvisor;

	// hosts 备份文件全路径（%SystemRoot%\drivers\etc\hosts-bak）。
	private string clientAdvisor;

	// 学生机专用目录 c:\windows\jf（浏览器安装与策略存放目录）。
	private string _PageAdvisor;

	// 默认主页域名（www.zmyxl2008.com，写入各浏览器主页设置）。
	private string _PublisherAdvisor;

	private string _PolicyAdvisor;

	private string m_CreatorAdvisor;

	// hosts 文件的另一份全路径（硬编码 C 盘 System32 路径）。
	private string _DicAdvisor;

	// 是否“正在恢复桌面快捷方式”的状态标记（由 ReadReader/ReadShortCut 使用）。
	private bool producerAdvisor;

	// —— 回调常量：I/O 状态码 20（FILE_END）等，恒用于 FileSystemWatcher 相关分支。
	private const int infoAdvisor = 20;

	private const int _FacadeAdvisor = 1;

	private const int _SchemaAdvisor = 2;

	private string _ComposerAdvisor;

	private string _ServerAdvisor;

	// —— 设计器生成的控件容器（批量释放窗体资源）。
	private IContainer tokenAdvisor;

	// —— 设计器生成的控件字段区（Begin 开始，至构造函数前结束）。
	// 每个控件都有一个“反混淆所得字段名（混淆）+ 属性名（真实名）”，本组字段的
	// 业务含义全部由控件名决定，故按束注释、不逐字段展开。
	[AccessedThroughProperty("Button1")]
	[CompilerGenerated]
	private Button _MockAdvisor;

	[AccessedThroughProperty("RadioButton2")]
	[CompilerGenerated]
	private RadioButton databaseAdvisor;

	[AccessedThroughProperty("RadioButton3")]
	[CompilerGenerated]
	private RadioButton writerAdvisor;

	[AccessedThroughProperty("RadioButton6")]
	[CompilerGenerated]
	private RadioButton m_AuthenticationAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("RadioButton5")]
	private RadioButton interpreterAdvisor;

	[AccessedThroughProperty("OpenFileDialog1")]
	[CompilerGenerated]
	private OpenFileDialog m_SingletonAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Button2")]
	private Button m_RefAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label1")]
	private Label m_PrototypeAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Button3")]
	private Button m_StubAdvisor;

	[AccessedThroughProperty("pd_new")]
	[CompilerGenerated]
	private TextBox m_EventAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label8")]
	private Label algoAdvisor;

	[AccessedThroughProperty("Label2")]
	[CompilerGenerated]
	private Label tagAdvisor;

	[AccessedThroughProperty("RadioButton10")]
	[CompilerGenerated]
	private RadioButton m_ClassAdvisor;

	[AccessedThroughProperty("RadioButton12")]
	[CompilerGenerated]
	private RadioButton m_ProductAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Button_restorepic")]
	private Button _PredicateAdvisor;

	[AccessedThroughProperty("Button_selectpic")]
	[CompilerGenerated]
	private Button _RegistryAdvisor;

	[AccessedThroughProperty("GroupBox9")]
	[CompilerGenerated]
	private GroupBox m_ConfigurationAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label11")]
	private Label m_PoolAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label16")]
	private Label importerAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("GroupBox2")]
	private GroupBox m_GetterAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("GroupBox3")]
	private GroupBox invocationAdvisor;

	[AccessedThroughProperty("GroupBox12")]
	[CompilerGenerated]
	private GroupBox m_BridgeAdvisor;

	[AccessedThroughProperty("Label7")]
	[CompilerGenerated]
	private Label printerAdvisor;

	[AccessedThroughProperty("Label5")]
	[CompilerGenerated]
	private Label setterAdvisor;

	[AccessedThroughProperty("Label9")]
	[CompilerGenerated]
	private Label listenerAdvisor;

	[AccessedThroughProperty("LinkLabel2")]
	[CompilerGenerated]
	private LinkLabel m_InitializerAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label14")]
	private Label tokenizerAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label3")]
	private Label visitorAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label6")]
	private Label rulesAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label17")]
	private Label m_ResolverAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label18")]
	private Label m_StateAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("GroupBox8")]
	private GroupBox wrapperAdvisor;

	[AccessedThroughProperty("Label19")]
	[CompilerGenerated]
	private Label m_SerializerAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label20")]
	private Label m_GlobalAdvisor;

	[AccessedThroughProperty("RadioButton16")]
	[CompilerGenerated]
	private RadioButton m_ParameterAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label21")]
	private Label m_AttrAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("GroupBox11")]
	private GroupBox fieldAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("RadioButton19")]
	private RadioButton mapAdvisor;

	[AccessedThroughProperty("Label22")]
	[CompilerGenerated]
	private Label proxyAdvisor;

	[CompilerGenerated]
	[AccessedThroughProperty("Label23")]
	private Label m_ContextAdvisor;

	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return _MockAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = SelectReader;
			Button button = _MockAdvisor;
			if (button != null)
			{
				button.Click -= value2;
			}
			_MockAdvisor = value;
			button = _MockAdvisor;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("RadioButton1")]
	internal virtual RadioButton RadioButton1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual RadioButton RadioButton2
	{
		[CompilerGenerated]
		get
		{
			return databaseAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			databaseAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("RadioButton4")]
	internal virtual RadioButton RadioButton4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual RadioButton RadioButton3
	{
		[CompilerGenerated]
		get
		{
			return writerAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			writerAdvisor = value;
		}
	}

	internal virtual RadioButton RadioButton6
	{
		[CompilerGenerated]
		get
		{
			return m_AuthenticationAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_AuthenticationAdvisor = value;
		}
	}

	internal virtual RadioButton RadioButton5
	{
		[CompilerGenerated]
		get
		{
			return interpreterAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			interpreterAdvisor = value;
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[CompilerGenerated]
		get
		{
			return m_SingletonAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_SingletonAdvisor = value;
		}
	}

	internal virtual Button Button2
	{
		[CompilerGenerated]
		get
		{
			return m_RefAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = LogoutReader;
			Button button = m_RefAdvisor;
			if (button != null)
			{
				button.Click -= value2;
			}
			m_RefAdvisor = value;
			button = m_RefAdvisor;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("GroupBox4")]
	internal virtual GroupBox GroupBox4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return m_PrototypeAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_PrototypeAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("TextBox1")]
	internal virtual TextBox TextBox1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button Button3
	{
		[CompilerGenerated]
		get
		{
			return m_StubAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = UpdateReader;
			Button button = m_StubAdvisor;
			if (button != null)
			{
				button.Click -= value2;
			}
			m_StubAdvisor = value;
			button = m_StubAdvisor;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	[field: AccessedThroughProperty("GroupBox5")]
	internal virtual GroupBox GroupBox5
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual TextBox pd_new
	{
		[CompilerGenerated]
		get
		{
			return m_EventAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_EventAdvisor = value;
		}
	}

	internal virtual Label Label8
	{
		[CompilerGenerated]
		get
		{
			return algoAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			algoAdvisor = value;
		}
	}

	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return tagAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			tagAdvisor = value;
		}
	}

	internal virtual RadioButton RadioButton10
	{
		[CompilerGenerated]
		get
		{
			return m_ClassAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_ClassAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("RadioButton9")]
	internal virtual RadioButton RadioButton9
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label4")]
	internal virtual Label Label4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label10")]
	internal virtual Label Label10
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual RadioButton RadioButton12
	{
		[CompilerGenerated]
		get
		{
			return m_ProductAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_ProductAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("RadioButton11")]
	internal virtual RadioButton RadioButton11
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("GroupBox10")]
	internal virtual GroupBox GroupBox_0
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Button Button_restorepic
	{
		[CompilerGenerated]
		get
		{
			return _PredicateAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = SearchReader;
			Button button = _PredicateAdvisor;
			if (button != null)
			{
				button.Click -= value2;
			}
			_PredicateAdvisor = value;
			button = _PredicateAdvisor;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button Button_selectpic
	{
		[CompilerGenerated]
		get
		{
			return _RegistryAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CallReader;
			Button button = _RegistryAdvisor;
			if (button != null)
			{
				button.Click -= value2;
			}
			_RegistryAdvisor = value;
			button = _RegistryAdvisor;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox9
	{
		[CompilerGenerated]
		get
		{
			return m_ConfigurationAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_ConfigurationAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("RadioButton13")]
	internal virtual RadioButton RadioButton13
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("RadioButton14")]
	internal virtual RadioButton RadioButton14
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Label Label11
	{
		[CompilerGenerated]
		get
		{
			return m_PoolAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_PoolAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("Label12")]
	internal virtual Label Label12
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label13")]
	internal virtual Label Label13
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("Label15")]
	internal virtual Label Label15
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Label Label16
	{
		[CompilerGenerated]
		get
		{
			return importerAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			importerAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("GroupBox1")]
	internal virtual GroupBox GroupBox1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual GroupBox GroupBox2
	{
		[CompilerGenerated]
		get
		{
			return m_GetterAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_GetterAdvisor = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[CompilerGenerated]
		get
		{
			return invocationAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			invocationAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("GroupBox7")]
	internal virtual GroupBox GroupBox7
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual GroupBox GroupBox_1
	{
		[CompilerGenerated]
		get
		{
			return m_BridgeAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_BridgeAdvisor = value;
		}
	}

	internal virtual Label Label7
	{
		[CompilerGenerated]
		get
		{
			return printerAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			printerAdvisor = value;
		}
	}

	internal virtual Label Label5
	{
		[CompilerGenerated]
		get
		{
			return setterAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			setterAdvisor = value;
		}
	}

	internal virtual Label Label9
	{
		[CompilerGenerated]
		get
		{
			return listenerAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			listenerAdvisor = value;
		}
	}

	internal virtual LinkLabel LinkLabel2
	{
		[CompilerGenerated]
		get
		{
			return m_InitializerAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = EnableReader;
			LinkLabel linkLabel = m_InitializerAdvisor;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked -= value2;
			}
			m_InitializerAdvisor = value;
			linkLabel = m_InitializerAdvisor;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked += value2;
			}
		}
	}

	internal virtual Label Label14
	{
		[CompilerGenerated]
		get
		{
			return tokenizerAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			tokenizerAdvisor = value;
		}
	}

	internal virtual Label Label3
	{
		[CompilerGenerated]
		get
		{
			return visitorAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			visitorAdvisor = value;
		}
	}

	internal virtual Label Label6
	{
		[CompilerGenerated]
		get
		{
			return rulesAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			rulesAdvisor = value;
		}
	}

	internal virtual Label Label17
	{
		[CompilerGenerated]
		get
		{
			return m_ResolverAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_ResolverAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("GroupBox6")]
	internal virtual GroupBox GroupBox6
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("RadioButton8")]
	internal virtual RadioButton RadioButton8
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("RadioButton7")]
	internal virtual RadioButton RadioButton7
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Label Label18
	{
		[CompilerGenerated]
		get
		{
			return m_StateAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_StateAdvisor = value;
		}
	}

	internal virtual GroupBox GroupBox8
	{
		[CompilerGenerated]
		get
		{
			return wrapperAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			wrapperAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("RadioButton15")]
	internal virtual RadioButton RadioButton15
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	[field: AccessedThroughProperty("RadioButton17")]
	internal virtual RadioButton RadioButton17
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Label Label19
	{
		[CompilerGenerated]
		get
		{
			return m_SerializerAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_SerializerAdvisor = value;
		}
	}

	internal virtual Label Label20
	{
		[CompilerGenerated]
		get
		{
			return m_GlobalAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_GlobalAdvisor = value;
		}
	}

	internal virtual RadioButton RadioButton16
	{
		[CompilerGenerated]
		get
		{
			return m_ParameterAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_ParameterAdvisor = value;
		}
	}

	internal virtual Label Label21
	{
		[CompilerGenerated]
		get
		{
			return m_AttrAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_AttrAdvisor = value;
		}
	}

	internal virtual GroupBox GroupBox_2
	{
		[CompilerGenerated]
		get
		{
			return fieldAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			fieldAdvisor = value;
		}
	}

	internal virtual RadioButton RadioButton19
	{
		[CompilerGenerated]
		get
		{
			return mapAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			mapAdvisor = value;
		}
	}

	[field: AccessedThroughProperty("RadioButton20")]
	internal virtual RadioButton RadioButton20
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Label Label22
	{
		[CompilerGenerated]
		get
		{
			return proxyAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			proxyAdvisor = value;
		}
	}

	internal virtual Label Label23
	{
		[CompilerGenerated]
		get
		{
			return m_ContextAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_ContextAdvisor = value;
		}
	}

	// 构造：注册 Load/FormClosing 事件、初始化路径与域名常量、触发界面初始化。
	// 副作用：注册窗体事件、执行 AwakeReader（绘制界面并加载当前策略）。
	public Form1()
	{
		base.Load += PublishReader;
		base.FormClosing += ChangeReader;
		// hosts 文件路径（用于拦截/恢复，等价 _DicAdvisor）。
		_DefinitionAdvisor = Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\drivers\\etc\\hosts";
		// hosts 备份文件路径（恢复时回拷的对象）。
		clientAdvisor = Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\drivers\\etc\\hosts-bak";
		// 学生机专用目录 c:\windows\jf。
		_PageAdvisor = "c:\\windows\\jf";
		// 默认主页域名（www.zmyxl2008.com）。
		_PublisherAdvisor = "www.zmyxl2008.com";
		// hosts 文件另一份全路径。
		_DicAdvisor = "C:\\Windows\\System32\\drivers\\etc\\hosts";
		producerAdvisor = false;
		_ComposerAdvisor = "";
		// 初始化界面并加载当前策略（见方法本体）。
		AwakeReader();
	}

	// —— 本机 API 声明（用于设置壁纸、锁鼠标、延时等基础系统操作）。
	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern bool SystemParametersInfo(int uiAction, int uiParam, string pvParam, int fWinIni);

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern object BlockInput(long fBlockIt);

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void Sleep(long dwMilliseconds);

	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int ClipCursor(RECT lpRect);

	// 窗体 Load 事件：把 HKCU\Software\jfglzs 中各策略值读取到界面控件。
	// 逐个读取 dzjs（TextBox）、usb_jianche、shadu_jianche、cmd_jianche、
	// win_jian、games_jianche、bianhao、xiazai、gaowei、zcb 并按值点选对应的
	// RadioButton。dzjs 为空时尝试从 studentMain/ClassMangerApp/REDAgent
	// 三个进程推断主程序路径。副作用：读注册表、更新控件状态。
	private void PublishReader(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（各策略读取互不
		// 依赖），故经局部 RunQuietly 逐语句容错。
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
		// 读取策略 dzjs（主程序路径；注册表里没存则下面按进程推断）。
		_ComposerAdvisor = "";
		RunQuietly(() => _ComposerAdvisor = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\jfglzs", "dzjs", "")));
		if (Operators.CompareString(_ComposerAdvisor, "", TextCompare: false) == 0)
		{
			// 从运行中的学生端进程反查主程序路径：studentMain → ClassMangerApp → REDAgent。
			_ComposerAdvisor = GetProcessPathsByName("studentMain");
			if (Operators.CompareString(_ComposerAdvisor, "", TextCompare: false) == 0)
			{
				_ComposerAdvisor = GetProcessPathsByName("ClassMangerApp");
			}
			if (Operators.CompareString(_ComposerAdvisor, "", TextCompare: false) == 0)
			{
				_ComposerAdvisor = GetProcessPathsByName("REDAgent");
			}
			// 进程推断成功：提示用户"自动获得文件路径是：<路径>"。
			if (Operators.CompareString(_ComposerAdvisor, "", TextCompare: false) != 0)
			{
				RunQuietly(() => TextBox1.Text = "自动获得文件路径是：" + _ComposerAdvisor);
			}
		}
		else
		{
			// 注册表里已有路径，直接显示。
			RunQuietly(() => TextBox1.Text = _ComposerAdvisor);
		}
		// 读取策略 usb_jianche（U盘检测，on/off）：off → RadioButton1，否则 RadioButton2。
		_ServerAdvisor = "";
		RunQuietly(() => _ServerAdvisor = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\jfglzs", "usb_jianche", "")));
		RunQuietly(delegate
		{
			if (Operators.CompareString(_ServerAdvisor, "off", TextCompare: false) != 0)
			{
				RadioButton2.Checked = true;
			}
			else
			{
				RadioButton1.Checked = true;
			}
		});
		// 读取策略 shadu_jianche（"是否杀毒检测"，on/off）。
		string text = "";
		RunQuietly(() => text = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\jfglzs", "shadu_jianche", "")));
		RunQuietly(delegate
		{
			if (Operators.CompareString(text, "off", TextCompare: false) != 0)
			{
				RadioButton4.Checked = true;
			}
			else
			{
				RadioButton3.Checked = true;
			}
		});
		// 读取策略 cmd_jianche（命令行 cmd 检测，on/off）。
		string text2 = "";
		RunQuietly(() => text2 = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\jfglzs", "cmd_jianche", "")));
		RunQuietly(delegate
		{
			if (Operators.CompareString(text2, "off", TextCompare: false) != 0)
			{
				RadioButton6.Checked = true;
			}
			else
			{
				RadioButton5.Checked = true;
			}
		});
		// 读取策略 win_jian（"Win键是否禁用"，on/off）。
		string text3 = "";
		RunQuietly(() => text3 = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\jfglzs", "win_jian", "")));
		RunQuietly(delegate
		{
			if (Operators.CompareString(text3, "on", TextCompare: false) == 0)
			{
				RadioButton11.Checked = true;
			}
			else
			{
				RadioButton12.Checked = true;
			}
		});
		// 读取策略 games_jianche（游戏检测，on/off）。
		string text4 = "";
		RunQuietly(() => text4 = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\jfglzs", "games_jianche", "")));
		RunQuietly(delegate
		{
			if (Operators.CompareString(text4, "off", TextCompare: false) != 0)
			{
				RadioButton13.Checked = true;
			}
			else
			{
				RadioButton14.Checked = true;
			}
		});
		// 读取策略 bianhao（"电脑编号显示"，on/off）。
		string text5 = "";
		RunQuietly(() => text5 = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\jfglzs", "bianhao", "")));
		RunQuietly(delegate
		{
			if (Operators.CompareString(text5, "off", TextCompare: false) != 0)
			{
				RadioButton9.Checked = true;
			}
			else
			{
				RadioButton10.Checked = true;
			}
		});
		// 读取策略 xiazai（"是否允许下载"，on=允许）。
		string text6 = "";
		RunQuietly(() => text6 = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\jfglzs", "xiazai", "")));
		RunQuietly(delegate
		{
			if (Operators.CompareString(text6, "on", TextCompare: false) == 0)
			{
				RadioButton7.Checked = true;
			}
			else
			{
				RadioButton8.Checked = true;
			}
		});
		// 读取策略 gaowei（高危值，0/1/2 分别点选三档；读取失败按 0=关闭处理）。
		int num = 0;
		RunQuietly(() => num = Conversions.ToInteger(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\jfglzs", "gaowei", 2)));
		if (num == 1)
		{
			RadioButton15.Checked = true;
		}
		else if (num == 2)
		{
			RadioButton16.Checked = true;
		}
		else if (num == 0)
		{
			RadioButton17.Checked = true;
		}
		// 读取策略 zcb（注册表防护值，0/2 对应不同的开关组合；读取失败按 0 处理）。
		int num2 = 0;
		RunQuietly(() => num2 = Conversions.ToInteger(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\jfglzs", "zcb", 2)));
		if (num2 == 2)
		{
			RadioButton19.Checked = true;
		}
		else if (num2 == 0)
		{
			RadioButton20.Checked = true;
		}
	}

	// 窗体关闭（FormClosing）事件：直接结束整个程序（EndApp ≈ Application.Exit）。
	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void ChangeReader(object sender, FormClosingEventArgs e)
	{
		ProjectData.EndApp();
	}

	// “浏览”按钮点击（选择学生端主程序 dzjs 文件）。
	// 弹 OpenFileDialog 选 .exe，去掉 .exe 后调用 ResetReader 校验该进程是否实际
	// 在运行；未被运行则提示“你所选的文件并没有运行，请重新选择或先运行电子教室！”，
	// 成功则把完整路径写进 TextBox1 与 _ComposerAdvisor。副作用：弹窗、校验进程。
	private void LogoutReader(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续。
		try
		{
			// 弹出文件选择框定位学生端主程序（dzjs 对应的 exe）。
			OpenFileDialog1.ShowDialog();
			string fileName = OpenFileDialog1.FileName;
			string fileName2 = Path.GetFileName(fileName);
			Path.GetDirectoryName(fileName);
			Path.GetExtension(fileName);
			// 去掉 .exe 后缀后校验该进程名是否正在运行。
			if (ResetReader(Strings.Replace(fileName2, ".exe", "")))
			{
				// 校验通过：把完整路径写进界面与字段。
				TextBox1.Text = OpenFileDialog1.FileName;
				_ComposerAdvisor = OpenFileDialog1.FileName;
			}
			else
			{
				// 进程未运行：提示先运行电子教室客户端。
				Interaction.MsgBox("你所选的文件并没有运行，请重新选择或先运行电子教室！");
			}
		}
		catch
		{
		}
	}

	// “开始设置”按钮点击：前置校验 + 备份 hosts + 应用黑白名单 + 实施全部设置。
	// 流程：①网络可达性（连 www.baidu.com:443）→ ②已选学生端 exe → ③新密码
	// ≥6 位且不得为 “123456” → ④禁用按钮 → ⑤确保 hosts 存在并从随程序目录补
	// 拷 → ⑥把当前 hosts 备份为 hosts-bak → ⑦PatchReader 应用本地黑名单
	// hmd_local.txt → ⑧下载并应用网络黑名单 http://www.zmyxl2008.com/hmd_net.txt
	// → ⑨CollectReader 杀随机名防护进程 → ⑩CustomizeReader 落盘所有策略。
	// 副作用：读写文件/注册表、联网、杀进程、弹提示。
	private void SelectReader(object sender, EventArgs e)
	{
		// v13.5：无杀毒进程时，扫公共桌面 *.exe 与桌面 *.lnk，发现 360 浏览器提示“不能禁止其下载”。
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
		if (!(ResetReader("QQPCTray") || ResetReader("360sd") || ResetReader("360Tray") || ResetReader("HipsTray")))
		{
			string directory = "C:\\Users\\Public\\Desktop";
			foreach (string current in BroadcasterAdvisor.CalculateReader.FileSystem.GetFiles(directory, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, "*.exe"))
			{
				if (Strings.InStr(current, "360 极速浏览器X") > 0 || Strings.InStr(current, "360极速浏览器") > 0 || Strings.InStr(current, "360安全浏览器") > 0)
				{
					Interaction.MsgBox("提醒：卸载360浏览器，本软件不能禁止这个浏览器的下载功能。建议win7只安装Google Chrome浏览器。");
				}
			}
			foreach (string current2 in BroadcasterAdvisor.CalculateReader.FileSystem.GetFiles(folderPath, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, "*.lnk"))
			{
				if (Strings.InStr(current2, "360 极速浏览器X") > 0 || Strings.InStr(current2, "360极速浏览器") > 0 || Strings.InStr(current2, "360安全浏览器") > 0)
				{
					Interaction.MsgBox("提醒：卸载360浏览器，本软件不能禁止这个浏览器的下载功能。建议win7只安装Google Chrome浏览器。");
				}
			}
		}
		// 联网检查：连不上 www.baidu.com:443 则中断并提示（黑名单需联网下载）。
		if (!IsPortOpen("www.baidu.com", 443))
		{
			Label2.Text = "网络不通!请先恢复网络，需要下载黑名单等。";
			return;
		}
		// 校验已选择学生端程序文件（dzjs）。
		if (Operators.CompareString(_ComposerAdvisor, "", TextCompare: false) == 0)
		{
			Label2.Text = "选择学生端程序文件!";
			return;
		}
		// 新密码必须 ≥6 位。
		if (Strings.Len(pd_new.Text) < 6)
		{
			Label2.Text = "密码应该是6位或以上的字母或数字，请重新输入！";
			return;
		}
		// 拒绝弱密码 "123456"。
		if (Operators.CompareString(pd_new.Text, "123456", TextCompare: false) == 0)
		{
			Label2.Text = "密码太简单，请重新输入！";
			return;
		}
		Label2.Text = "";
		// 校验通过：禁掉开始按钮防重复触发。
		Button1.Enabled = false;
		// 确保 systems32\drivers\etc\hosts 存在，缺则由程序目录随带的 hosts 先铺一份。
		if (!File.Exists(_DefinitionAdvisor))
		{
			File.Copy("hosts", _DefinitionAdvisor, overwrite: true);
		}
		// 备份当前 hosts 到 hosts-bak（供恢复原文件用；已有备份则不再覆盖）。
		if (!File.Exists(clientAdvisor))
		{
			File.Copy(_DefinitionAdvisor, clientAdvisor, overwrite: true);
		}
		// 把随程序目录的黑名单 hmd_local.txt 应用到 hosts。
		PatchReader(Application.StartupPath + "/hmd_local.txt", "on");
		// 下载服务器上的网络黑名单 http://www.zmyxl2008.com/hmd_net.txt 并应用。
		PatchReader("http://" + _PublisherAdvisor + "/hmd_net.txt", "on");
		// 结束被打乱名字的防护进程（eleccclass 反制被杀）。
		CollectReader();
		// 写入全部设置项（策略落盘核心）。
		CustomizeReader();
	}

	// 保存全部设置（“开始设置”的最后一步，落盘核心）。
	// 依次完成：①按界面控件状态把 dzjs/usb_jianche/shadu_jianche/cmd_jianche/
	// win_jian/bianhao/games_jianche/xiazai/gaowei/zcb 写回 HKCU\Software\jfglzs，
	// 并写默认主页 zhuye；②写小助手密码 HKCU\Software\n（SHA256 摘要）；③写助手
	// 与核心的自启动 Run 项（prozs / jfglzsn）；④按开关设置 U盘/下载/浏览器/系统
	// 策略：usbstor Start(3|4)、IE Zones 下载限制、Edge/Chrome 下载限制、禁用
	// 命令行(DisableCMD)、禁用注册表编辑器(DisableRegistryTools)、隐藏“运行”
	// (NoRun)、关闭防火墙、GCD “QQ/系统小游戏”IFEO 清理与隐藏、系统文件夹隐藏、
	// 去掉 hosts 只读隐藏属性并隐藏“文件夹选项”等；⑤设置 Edge/Chrome 主页、
	// 找回 Chrome 恐龙彩蛋与 Edge 冲浪小游戏开关等。
	// 副作用：大量写注册表/文件属性/执行 bcdedit，详见各关键行注释。
	private void CustomizeReader()
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（各策略写入、文件
		// 属性、外部命令相互独立），故经局部 RunQuietly 逐语句容错。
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
		Cursor = Cursors.WaitCursor;
		// 打开策略主键 HKCU\Software\jfglzs（不存在则创建）。
		RegistryKey registryKey = BroadcasterAdvisor.CalculateReader.Registry.CurrentUser;
		RegistryKey registryKey2 = null;
		RunQuietly(delegate
		{
			registryKey2 = registryKey.OpenSubKey("Software\\jfglzs");
			if (registryKey2 == null)
			{
				registryKey2 = registryKey.CreateSubKey("Software\\jfglzs");
			}
		});
		// 写回主程序路径 dzjs。
		RunQuietly(() => CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "dzjs", _ComposerAdvisor));
		// —— usb_jianche（U盘检测）开关写回：RadioButton1=off，RadioButton2=on。
		RunQuietly(delegate
		{
			if (RadioButton1.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "usb_jianche", "off");
			}
			if (RadioButton2.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "usb_jianche", "on");
			}
		});
		// —— shadu_jianche（杀毒检测）开关写回：RadioButton3=off，RadioButton4=on。
		RunQuietly(delegate
		{
			if (RadioButton3.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "shadu_jianche", "off");
			}
			if (RadioButton4.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "shadu_jianche", "on");
			}
		});
		// —— cmd_jianche（命令行检测）开关写回：RadioButton5=off，RadioButton6=on。
		RunQuietly(delegate
		{
			if (RadioButton5.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "cmd_jianche", "off");
			}
			if (RadioButton6.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "cmd_jianche", "on");
			}
		});
		// —— win_jian（禁 Win 键）开关写回：RadioButton11=on，RadioButton12=off。
		RunQuietly(delegate
		{
			if (RadioButton11.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "win_jian", "on");
			}
			if (RadioButton12.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "win_jian", "off");
			}
		});
		// —— bianhao（电脑编号显示）开关写回：RadioButton9=on，RadioButton10=off。
		RunQuietly(delegate
		{
			if (RadioButton9.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "bianhao", "on");
			}
			if (RadioButton10.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "bianhao", "off");
			}
		});
		// —— games_jianche（游戏检测）开关写回：RadioButton13=on，RadioButton14=off。
		RunQuietly(delegate
		{
			if (RadioButton13.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "games_jianche", "on");
			}
			if (RadioButton14.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "games_jianche", "off");
			}
		});
		// —— xiazai（允许下载）开关写回：RadioButton7=on，RadioButton8=off。
		RunQuietly(delegate
		{
			if (RadioButton7.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "xiazai", "on");
			}
			if (RadioButton8.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "xiazai", "off");
			}
		});
		// —— gaowei（高危模式档位）写回：RadioButton15=1，RadioButton16=2，RadioButton17=0。
		RunQuietly(delegate
		{
			if (RadioButton15.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "gaowei", 1, RegistryValueKind.DWord);
			}
			if (RadioButton16.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "gaowei", 2, RegistryValueKind.DWord);
			}
			if (RadioButton17.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "gaowei", 0, RegistryValueKind.DWord);
			}
		});
		// —— zcb（注册表防护档位）写回：RadioButton19=2，RadioButton20=0。
		RunQuietly(delegate
		{
			if (RadioButton19.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "zcb", 2, RegistryValueKind.DWord);
			}
			if (RadioButton20.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "zcb", 0, RegistryValueKind.DWord);
			}
		});
		// 写默认主页 zhuye = www.zmyxl2008.com。
		RunQuietly(() => CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\jfglzs", "zhuye", _PublisherAdvisor));
		// 复制一份学生端主程序为“<主程序名>2”（备份/覆盖安装用）。
		string destFileName = _ComposerAdvisor + "2";
		RunQuietly(() => File.Copy(_ComposerAdvisor, destFileName, overwrite: true));
		string composerAdvisor = _ComposerAdvisor;
		string text = Strings.Mid(composerAdvisor, 1, Strings.Len(composerAdvisor) - 16);
		// 把学生端同目录的 SpecialSet.exe 隐藏（防学生动“特别设置”）。
		RunQuietly(delegate
		{
			File.SetAttributes(text + "\\SpecialSet.exe", File.GetAttributes(text + "\\SpecialSet.exe") | FileAttributes.Hidden | FileAttributes.System);
		});
		// 放开被禁的 cmd（DisableCMD=0）。
		RunQuietly(() => CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord));
		// 放开注册表编辑器（DisableRegistryTools=0，便于导入策略注册表文件）。
		RunQuietly(() => CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "DisableRegistryTools", 0, RegistryValueKind.DWord));
		// 放开开始菜单“运行”（NoRun=0）。
		RunQuietly(() => CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer", "NoRun", 0, RegistryValueKind.DWord));
		// 先删掉旧版 zmserv 服务，稍后重建（见后文 sc create）。
		RunQuietly(() => Interaction.Shell("sc delete zmserv", AppWinStyle.Hide, Wait: true));
		// 计算新密码 SHA256(明文+"bfdshgs")，稍后写入 HKCU\Software\n。
		string object_ = "";
		RunQuietly(() => object_ = CallbackAdvisor.PopReader(Strings.Trim(pd_new.Text)));
		// 用自带 regini 授予对注册表项的写权限（regqx.ini 为授权清单）。
		RunQuietly(() => Interaction.Shell(Application.StartupPath + "\\regini.exe " + Application.StartupPath + "\\regqx.ini", AppWinStyle.Hide, Wait: true));
		RunQuietly(() => Thread.Sleep(1000));
		// 把预置的注册表配置 yl.wav 复制为 yl.reg 后静默导入。
		RunQuietly(() => File.Copy(Application.StartupPath + "\\yl.wav", Application.StartupPath + "\\yl.reg", overwrite: true));
		RunQuietly(() => Interaction.Shell("regedit.exe /s " + Application.StartupPath + "\\yl.reg", AppWinStyle.Hide, Wait: true));
		RunQuietly(() => Thread.Sleep(1000));
		// —— usbstor（U盘驱动服务）开关：禁用 U盘(RadioButton1)时把四个 ControlSet 的
		// usbstor Start 置 3（手动），启用(RadioButton2)时置 4（禁用），实现
		// “禁用/放行U盘”。
		RunQuietly(delegate
		{
			if (RadioButton1.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\ControlSet001\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\ControlSet002\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\ControlSet003\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord);
			}
			if (RadioButton2.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\ControlSet001\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\ControlSet002\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\ControlSet003\\Services\\usbstor", "Start", 4, RegistryValueKind.DWord);
			}
		});
		// —— 注册为开机自启：Run 键写入尚无返回值的 przs.exe 与 jfglzsn.exe（写入两次，
		// 中间 Sleep 1 秒，确保 UAC 下两个分支都生效）。
		RunQuietly(delegate
		{
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", Application.StartupPath + "\\przs.exe");
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "jfglzsn", Application.StartupPath + "\\jfglzsn.exe");
			Thread.Sleep(1000);
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", Application.StartupPath + "\\przs.exe");
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "jfglzsn", Application.StartupPath + "\\jfglzsn.exe");
		});
		// —— 关闭 Windows 防火墙（三个配置文件）并禁止 Ctrl+Alt+Del 锁屏。
		RunQuietly(delegate
		{
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\StandardProfile", "EnableFirewall", 0, RegistryValueKind.DWord);
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\PublicProfile", "EnableFirewall", 0, RegistryValueKind.DWord);
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\DomainProfile", "EnableFirewall", 0, RegistryValueKind.DWord);
			// 禁用 Ctrl+Alt+Del 上的“锁定计算机”。
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "DisableLockWorkstation", 1, RegistryValueKind.DWord);
		});
		// 删除“带网络连接的安全模式”启动项（防学生在安全模式逃逸）。
		RunQuietly(delegate
		{
			RegistryKey registryKey3 = BroadcasterAdvisor.CalculateReader.Registry.LocalMachine;
			registryKey3.DeleteSubKeyTree("SYSTEM\\CurrentControlSet\\Control\\SafeBoot\\Network");
		});
		// 关闭开机菜单（bcdedit 去掉 displaybootmenu）。
		RunQuietly(() => Interaction.Shell("cmd /c bcdedit /set {bootmgr} displaybootmenu no"));
		// 删除上一步创建过的隐藏恢复引导项（防学生开机菜单逃逸）。
		RunQuietly(() => Interaction.Shell("cmd /c bcdedit /delete {ee888888-8888-8888-8888-8888888888ee}"));
		// 实施注册表加固（详见 DefineReader）。
		RunQuietly(() => DefineReader());
		// 服务器 www.zmyxl2008.com:80 可达时才执行桌面/浏览器还原（ReadReader）。
		RunQuietly(delegate
		{
			if (IsPortOpen(_PublisherAdvisor, 80))
			{
				ReadReader();
			}
		});
		// 收回已授予的注册表权限（regqxoff.ini 为撤销清单，与前面 regqx.ini 配对）。
		RunQuietly(() => Interaction.Shell(Application.StartupPath + "\\regini.exe " + Application.StartupPath + "\\regqxoff.ini", AppWinStyle.Hide, Wait: true));
		// 写入新密码摘要到 HKCU\Software\n。
		RunQuietly(() => CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software", "n", object_));
		string text2 = Application.StartupPath + "\\zmserv.exe";
		// 创建 zmserv 服务（自启动后台守护，启动 zmserv.exe）。
		RunQuietly(() => Interaction.Shell("sc create zmserv binPath= " + text2 + " start= auto", AppWinStyle.Hide, Wait: true));
		// zmserv 崩溃时每 60 秒自动重启（最多三次），保证守护不中断。
		RunQuietly(() => Interaction.Shell("sc failure zmserv actions= \"reboot/60000/reboot/60000/reboot/60000\" reset= 300 ", AppWinStyle.Hide, Wait: true));
		RunQuietly(() => Thread.Sleep(1000));
		// 确保 Chrome/Edge 浏览器策略键存在（Software\Policies\Google、\Google\Chrome、
		// \Microsoft、\Microsoft\Edge，不存在则创建）。
		RunQuietly(delegate
		{
			RegistryKey registryKey4 = BroadcasterAdvisor.CalculateReader.Registry.LocalMachine;
			RegistryKey registryKey5 = registryKey4.OpenSubKey("Software\\Policies\\Google");
			if (registryKey5 == null)
			{
				registryKey5 = registryKey4.CreateSubKey("Software\\Policies\\Google");
			}
			registryKey5 = registryKey4.OpenSubKey("Software\\Policies\\Google\\Chrome");
			if (registryKey5 == null)
			{
				registryKey5 = registryKey4.CreateSubKey("Software\\Policies\\Google\\Chrome");
			}
			registryKey5 = registryKey4.OpenSubKey("Software\\Policies\\Microsoft");
			if (registryKey5 == null)
			{
				registryKey5 = registryKey4.CreateSubKey("Software\\Policies\\Microsoft");
			}
			registryKey5 = registryKey4.OpenSubKey("Software\\Policies\\Microsoft\\Edge");
			if (registryKey5 == null)
			{
				registryKey5 = registryKey4.CreateSubKey("Software\\Policies\\Microsoft\\Edge");
			}
		});
		// —— 游戏模式相关（RadioButton13=开启游戏检测，RadioButton14=关闭）：
		// 开启时禁用 Chrome 恐龙彩蛋/Edge 冲浪小游戏（禁止学生摸鱼）。
		RunQuietly(delegate
		{
			if (RadioButton13.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "AllowDinosaurEasterEgg", 0, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "AllowSurfGame", 0, RegistryValueKind.DWord);
			}
			if (RadioButton14.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "AllowDinosaurEasterEgg", 1, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "AllowSurfGame", 1, RegistryValueKind.DWord);
			}
		});
		// —— 清理 IFEO（Image File Execution Options）残留：把系统自带小游戏等程序
		// 的 IFEO 项删除，解除之前版本把游戏”劫持”成运行别的东西的痕迹。
		RunQuietly(delegate
		{
			RegistryKey registryKey6 = BroadcasterAdvisor.CalculateReader.Registry.LocalMachine;
			string ifeo = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\";
			registryKey6.DeleteSubKey(ifeo + "sidebar.exe");
			registryKey6.DeleteSubKey(ifeo + "Chess.exe");
			registryKey6.DeleteSubKey(ifeo + "FreeCell.exe");
			registryKey6.DeleteSubKey(ifeo + "Hearts.exe");
			registryKey6.DeleteSubKey(ifeo + "Minesweeper.exe");
			registryKey6.DeleteSubKey(ifeo + "PurblePlace.exe");
			registryKey6.DeleteSubKey(ifeo + "Mahjong.exe");
			registryKey6.DeleteSubKey(ifeo + "SpiderSolitaire.exe");
			registryKey6.DeleteSubKey(ifeo + "bckgzm.exe");
			registryKey6.DeleteSubKey(ifeo + "chkrzm.exe");
			registryKey6.DeleteSubKey(ifeo + "shvlzm.exe");
			registryKey6.DeleteSubKey(ifeo + "Solitaire.exe");
			registryKey6.DeleteSubKey(ifeo + "winmine");
			registryKey6.DeleteSubKey(ifeo + "PurblePlace.exe");
		});
		// —— 桌面/系统加速与精简：关闭 Edge 小部件、任务栏搜索框、任务视图按钮与
		// “商店”，删除 DesktopProcess（桌面独立进程限制），并调快
		// 未响应程序自动结束的参数（缩短卡死窗口等待、加快强制结束）。
		RunQuietly(delegate
		{
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "WebWidgetAllowed", 0, RegistryValueKind.DWord);
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Search", "SearchboxTaskbarMode", 0, RegistryValueKind.DWord);
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\WindowsStore", "RemoveWindowsStore", 1, RegistryValueKind.DWord);
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", "ShowTaskViewButton", 0, RegistryValueKind.DWord);
			CallbackAdvisor.SortReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer", "DesktopProcess");
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "Control Panel\\Desktop", "AutoEndTasks", 1);
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "Control Panel\\Desktop", "HungAppTimeout", 500);
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "Control Panel\\Desktop", "WaitToKillAppTimeout", 500);
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Serialize", "StartupDelayInMSec", 0, RegistryValueKind.DWord);
		});
		// —— win_jian 开启(RadioButton11)时：导入 huifu.reg 恢复键值（禁任务管理器
		// 等“恢复原厂”策略）。
		RunQuietly(delegate
		{
			if (RadioButton11.Checked)
			{
				File.Copy(Application.StartupPath + "\\huifu.wav", Application.StartupPath + "\\huifu.reg", overwrite: true);
				Interaction.Shell("regedit.exe /s " + Application.StartupPath + "\\huifu.reg", AppWinStyle.Hide, Wait: true);
				Thread.Sleep(1000);
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer", "NoTrayContextMenu", 0, RegistryValueKind.DWord);
			}
		});
		// —— 下载策略写回：禁止下载(RadioButton8)时对 IE/Edge/Chrome/Firefox 同时启用
		// 下载限制（Zones 1803/2200、NoBrowserSaveAs、DownloadRestrictions、
		// SaveAs、DisableDownloads、BlockAboutDownloads）；允许(RadioButton7)
		// 时全部复位。防学生下载/保存文件。
		RunQuietly(delegate
		{
			if (RadioButton8.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "1803", 3, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "2200", 1, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Internet Explorer\\Restrictions", "NoBrowserSaveAs", 1, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DownloadRestrictions", 3, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "SaveAs", 0, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DownloadRestrictions", 3, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "SaveAs", 0, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "DisableDownloads", 1, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "BlockAboutDownloads", 1, RegistryValueKind.DWord);
			}
			if (RadioButton7.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "1803", 0, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "2200", 0, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Internet Explorer\\Restrictions", "NoBrowserSaveAs", 0, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DownloadRestrictions", 0, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "SaveAs", 1, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DownloadRestrictions", 0, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "SaveAs", 1, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "DisableDownloads", 0, RegistryValueKind.DWord);
				CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "BlockAboutDownloads", 0, RegistryValueKind.DWord);
			}
		});
		// —— hosts 保护：把 hosts 与 drivers\etc 目录置为 只读+隐藏+系统 属性，同时
		// 强制隐藏系统文件/隐藏文件（Hidden、ShowSuperHidden、SHOWALL 全部
		// 归零、隐藏扩展名），并按下载开关联动“文件夹选项”的可见性，让
		// 学生改不了 hosts、找不到策略文件。
		RunQuietly(() => Thread.Sleep(1000));
		RunQuietly(delegate
		{
			File.SetAttributes(_DefinitionAdvisor, File.GetAttributes(_DefinitionAdvisor) | FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes("C:\\Windows\\System32\\drivers\\etc", File.GetAttributes("C:\\Windows\\System32\\drivers\\etc") | FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System);
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", "Hidden", 0, RegistryValueKind.DWord);
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", "ShowSuperHidden", 0, RegistryValueKind.DWord);
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\\Folder\\Hidden\\SHOWALL", "CheckedValue", 0, RegistryValueKind.DWord);
		});
		// 禁止下载时隐藏“文件夹选项”入口（防学生打开显示隐藏文件）；允许时恢复。
		RunQuietly(delegate
		{
			if (RadioButton8.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer", "NoFolderOptions", 1, RegistryValueKind.DWord);
			}
			if (RadioButton7.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer", "NoFolderOptions", 0, RegistryValueKind.DWord);
			}
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", "HideFileExt", 1, RegistryValueKind.DWord);
		});
		// —— zcb（注册表防护）：RadioButton20 档时禁用注册表编辑器（键不存在则创建），
		// RadioButton19 档时恢复可用。
		RunQuietly(delegate
		{
			if (RadioButton20.Checked)
			{
				RegistryKey registryKey7 = BroadcasterAdvisor.CalculateReader.Registry.CurrentUser;
				RegistryKey registryKey8 = registryKey7.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System");
				if (registryKey8 == null)
				{
					registryKey8 = registryKey7.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System");
				}
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "DisableRegistryTools", 1, RegistryValueKind.DWord);
			}
			if (RadioButton19.Checked)
			{
				CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "DisableRegistryTools", 0, RegistryValueKind.DWord);
			}
		});
		// 隐藏系统自带游戏目录 + 禁用 IPv6 + 隐藏平板输入面板图标。
		RunQuietly(delegate
		{
			File.SetAttributes("C:\\Program Files\\Microsoft Games", File.GetAttributes("C:\\Program Files\\Microsoft Games") | FileAttributes.Hidden | FileAttributes.System);
			CallbackAdvisor.QueryReader(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\Tcpip6\\Parameters", "DisabledComponents", 255, RegistryValueKind.DWord);
			CallbackAdvisor.QueryReader(Registry.CurrentUser, "SOFTWARE\\Microsoft\\TabletTip\\1.7", "TipbandDesiredVisibility", 0, RegistryValueKind.DWord);
		});
		// —— 建 c:\windows\jf 目录并把三套核心程序备份为 .dat，目录与备份文件
		// 均加隐藏+系统属性（jfglzsn 的守护恢复源）。
		RunQuietly(delegate
		{
			Directory.CreateDirectory(_PageAdvisor);
			File.Copy(Application.StartupPath + "\\jfglzsn.exe", _PageAdvisor + "\\jfglzsn.dat", overwrite: true);
			File.Copy(Application.StartupPath + "\\przs.exe", _PageAdvisor + "\\przs.dat", overwrite: true);
			File.Copy(Application.StartupPath + "\\zmserv.exe", _PageAdvisor + "\\zmserv.dat", overwrite: true);
			File.SetAttributes(_PageAdvisor, File.GetAttributes(_PageAdvisor) | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(_PageAdvisor + "\\jfglzsn.dat", File.GetAttributes(_PageAdvisor + "\\jfglzsn.dat") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(_PageAdvisor + "\\przs.dat", File.GetAttributes(_PageAdvisor + "\\przs.dat") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(_PageAdvisor + "\\zmserv.dat", File.GetAttributes(_PageAdvisor + "\\zmserv.dat") | FileAttributes.Hidden | FileAttributes.System);
		});
		// —— 隐藏程序目录全套文件（防学生发现/删除防护组件），包括程序目录
		// 本身与 C:\Windows\Microsoft.NET。
		RunQuietly(delegate
		{
			File.SetAttributes(Application.StartupPath + "\\jfglzsn.exe", File.GetAttributes(Application.StartupPath + "\\jfglzsn.exe") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(Application.StartupPath + "\\zmserv.exe", File.GetAttributes(Application.StartupPath + "\\zmserv.exe") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(Application.StartupPath + "\\przs.exe", File.GetAttributes(Application.StartupPath + "\\przs.exe") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(Application.StartupPath + "\\set.exe", File.GetAttributes(Application.StartupPath + "\\set.exe") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(Application.StartupPath + "\\uninstall.exe", File.GetAttributes(Application.StartupPath + "\\uninstall.exe") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(Application.StartupPath + "\\about.exe", File.GetAttributes(Application.StartupPath + "\\about.exe") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(Application.StartupPath + "\\yl.wav", File.GetAttributes(Application.StartupPath + "\\yl.wav") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(Application.StartupPath + "\\huifu.wav", File.GetAttributes(Application.StartupPath + "\\huifu.wav") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(Application.StartupPath + "\\hmd_local.txt", File.GetAttributes(Application.StartupPath + "\\hmd_local.txt") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(Application.StartupPath + "\\regini.exe", File.GetAttributes(Application.StartupPath + "\\regini.exe") | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes(Application.StartupPath, File.GetAttributes(Application.StartupPath) | FileAttributes.Hidden | FileAttributes.System);
			File.SetAttributes("C:\\Windows\\Microsoft.NET", File.GetAttributes("C:\\Windows\\Microsoft.NET") | FileAttributes.Hidden | FileAttributes.System);
			// 清理临时导入的注册表文件。
			File.Delete(Application.StartupPath + "\\yl.reg");
			File.Delete(Application.StartupPath + "\\huifu.reg");
		});
		RunQuietly(() => Thread.Sleep(2000));
		Cursor = Cursors.Default;
		// 杀光 explorer 再重启桌面（使策略生效），弹 Form3 提示完成。
		Process[] processesByName = Process.GetProcessesByName("explorer");
		for (int i = 0; i < processesByName.Length; i++)
		{
			RunQuietly(processesByName[i].Kill);
		}
		RunQuietly(() => Process.Start("explorer.exe"));
		BroadcasterAdvisor.ComputeReader.Form3.Show();
	}

	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void DefineReader()
	{
		// 原方法带 On Error Resume Next：单步失败跳过该步继续（清空/复制快捷方式
		// 与注册表写互不依赖），故经局部 RunQuietly 逐语句容错。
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
		// 快速启动目录：清空原有快捷方式，放入伪装成 IE 的假快捷方式
		// "Internet   Explore.lnk"（程序目录 zy\ 内预置）。
		string text = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\Microsoft\\Internet Explorer\\Quick Launch";
		RunQuietly(() => Microsoft.VisualBasic.FileSystem.Kill(text + "\\*.*"));
		RunQuietly(() => File.Copy(Application.StartupPath + "\\zy\\Internet   Explore.lnk", text + "\\Internet   Explore.lnk", overwrite: true));
		// 任务栏固定区：同样清空并放入假 IE 快捷方式。
		string text2 = text + "\\User Pinned\\TaskBar";
		RunQuietly(() => Microsoft.VisualBasic.FileSystem.Kill(text2 + "\\*.*"));
		RunQuietly(() => File.Copy(Application.StartupPath + "\\zy\\Internet   Explore.lnk", text2 + "\\Internet   Explore.lnk", overwrite: true));
		// 收藏夹 links 目录：清空后放入"百度搜索&网址导航.url"（原代码重复写两次，
		// 行为与写一次相同）。
		string text3 = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Shell Folders", "Favorites", ""));
		string text4 = text3 + "\\links";
		string text5 = text3 + "\\links";
		RunQuietly(() => Microsoft.VisualBasic.FileSystem.Kill(text4 + "\\*.*"));
		RunQuietly(() => Microsoft.VisualBasic.FileSystem.Kill(text5 + "\\*.*"));
		RunQuietly(() => File.Copy(Application.StartupPath + "\\zy\\百度搜索&网址导航.url", text4 + "\\百度搜索&网址导航.url", overwrite: true));
		RunQuietly(() => File.Copy(Application.StartupPath + "\\zy\\百度搜索&网址导航.url", text4 + "\\百度搜索&网址导航.url", overwrite: true));
		// 打开/创建 IE 链接栏键并启用（Enabled=1）。
		RunQuietly(delegate
		{
			RegistryKey currentUser = BroadcasterAdvisor.CalculateReader.Registry.CurrentUser;
			RegistryKey registryKey = currentUser.OpenSubKey("Software\\Microsoft\\Internet Explorer\\LinksBar", writable: true);
			if (registryKey == null)
			{
				registryKey = currentUser.CreateSubKey("Software\\Microsoft\\Internet Explorer\\LinksBar");
			}
			registryKey.SetValue("Enabled", 1);
		});
	}

	// 桌面浏览器修复（“设置”流程的收尾清理）：扫描桌面与公共桌面，把被伪装替换的
	// 浏览器 exe / 快捷方式换回程序目录 zy\ 内的正版副本（“谷歌浏览器”是无法辨真的
	// 假货，直接弹提示删除）；随后补/删导航类快捷方式，最后清空 zy\ 暂存目录。
	// 副作用：大量文件增删、注册表写（CallbackAdvisor.QueryReader）、弹窗。
	// 注意：zy\ 清空必须放在最后，因为前面的还原步骤仍要从 zy\ 复制正版副本。
	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void ReadReader()
	{
		// 原方法带 On Error Resume Next：各文件增删/注册表写步骤互不依赖，单步失败
		// 即跳过继续，故用局部 Quiet 逐语句容错。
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

		string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
		string publicDesktop = "C:\\Users\\Public\\Desktop";
		int restored = 0;

		// 处理 targetDir 下的一个 *.exe：假浏览器换回正版，假谷歌直接删除。
		void FixExe(string file, string targetDir)
		{
			if (Strings.InStr(file, "谷歌浏览器") > 0)
			{
				Quiet(() => Interaction.MsgBox("删除桌面上假google chrome的快捷方式，win7先下载安装正版google chrome再重新设置。"));
				Quiet(() => File.SetAttributes(file, FileAttributes.Normal));
				Quiet(() => Microsoft.VisualBasic.FileSystem.Kill(file));
				return;
			}
			if (!TryGetBrowserFileName(file, out string source))
			{
				return;
			}
			Quiet(() => File.SetAttributes(file, FileAttributes.Normal));
			Quiet(() => File.Copy(Application.StartupPath + "\\zy\\" + source, targetDir + "\\" + source, overwrite: true));
			restored++;
		}

		// 处理 targetDir 下的一个 *.lnk：读取其目标路径写回注册表后删除，再放回正版 exe。
		void FixLnk(string file, string targetDir)
		{
			if (Strings.InStr(file, "谷歌浏览器") > 0)
			{
				Quiet(() => Interaction.MsgBox("删除桌面上假google chrome的快捷方式，win7先下载安装正版google chrome再重新设置。"));
				Quiet(() => Microsoft.VisualBasic.FileSystem.Kill(file));
				return;
			}
			if (!TryGetBrowserFileName(file, out string source))
			{
				return;
			}
			string target = string.Empty;
			Quiet(() => target = ReadShortCut(file));
			Quiet(() => File.SetAttributes(file, FileAttributes.Normal));
			Quiet(() => Microsoft.VisualBasic.FileSystem.Kill(file));
			if (Strings.InStr(file, "Microsoft Edge") > 0)
			{
				// Edge 快捷方式：仅当其目标确为 .exe 时才值得写回注册表并还原。
				if (Strings.InStr(target, ".exe") > 0)
				{
					Quiet(() => CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software", "edge", target));
					Quiet(() => File.Copy(Application.StartupPath + "\\zy\\" + source, targetDir + "\\" + source, overwrite: true));
					restored++;
				}
				return;
			}
			Quiet(() => CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software", GetBrowserRegKey(file), target));
			Quiet(() => File.Copy(Application.StartupPath + "\\zy\\" + source, targetDir + "\\" + source, overwrite: true));
			restored++;
		}

		// 1) 桌面 *.exe
		Quiet(() =>
		{
			foreach (string file in BroadcasterAdvisor.CalculateReader.FileSystem.GetFiles(desktop, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, "*.exe"))
			{
				FixExe(file, desktop);
			}
		});
		// 2) 公共桌面 *.exe
		Quiet(() =>
		{
			foreach (string file in BroadcasterAdvisor.CalculateReader.FileSystem.GetFiles(publicDesktop, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, "*.exe"))
			{
				FixExe(file, publicDesktop);
			}
		});
		// 3) 桌面 *.lnk
		Quiet(() =>
		{
			foreach (string file in BroadcasterAdvisor.CalculateReader.FileSystem.GetFiles(desktop, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, "*.lnk"))
			{
				FixLnk(file, desktop);
			}
		});
		// 4) 公共桌面 *.lnk
		Quiet(() =>
		{
			foreach (string file in BroadcasterAdvisor.CalculateReader.FileSystem.GetFiles(publicDesktop, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, "*.lnk"))
			{
				FixLnk(file, publicDesktop);
			}
		});
		// 5) 一个浏览器都没修复过 → 补一个“百度搜索&网址导航”到桌面
		if (restored == 0)
		{
			Quiet(() => File.Copy(Application.StartupPath + "\\zy\\百度搜索&网址导航.url", desktop + "\\百度搜索&网址导航.url", overwrite: true));
		}
		// 6) 删除桌面残留的导航类快捷方式
		Quiet(() =>
		{
			foreach (string file in BroadcasterAdvisor.CalculateReader.FileSystem.GetFiles(desktop, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, "*.lnk"))
			{
				if (Strings.InStr(file, "网址导航") > 0 || Strings.InStr(file, "上网导航") > 0 || Strings.InStr(file, "百度一下") > 0)
				{
					Quiet(() => Microsoft.VisualBasic.FileSystem.Kill(file));
				}
			}
		});
		// 7) 清空 zy\ 暂存目录（正版副本已落盘，避免再次被拼装）
		Quiet(() =>
		{
			foreach (string file in BroadcasterAdvisor.CalculateReader.FileSystem.GetFiles(Application.StartupPath + "\\zy\\", Microsoft.VisualBasic.FileIO.SearchOption.SearchAllSubDirectories, "*.*"))
			{
				Quiet(() => BroadcasterAdvisor.CalculateReader.FileSystem.DeleteFile(file, UIOption.OnlyErrorDialogs, RecycleOption.DeletePermanently, UICancelOption.DoNothing));
			}
		});
	}

	// “假浏览器”特征名表：先长后短，确保“360极速浏览器”/“360 极速浏览器X”不会被
	// 通用的“极速浏览器”抢先匹配。
	private static readonly string[] BrowserFileNames =
	{
		"360安全浏览器", "Google Chrome", "2345加速浏览器", "360极速浏览器",
		"360 极速浏览器X", "QQ浏览器", "极速浏览器", "双核浏览器", "Firefox", "firefox",
		"Microsoft Edge"
	};

	// 判断 file 名是否含某个被劫持的浏览器特征，是则给出 zy\ 中对应的正版文件名。
	private static bool TryGetBrowserFileName(string file, out string fileName)
	{
		foreach (string marker in BrowserFileNames)
		{
			if (Strings.InStr(file, marker) > 0)
			{
				fileName = marker + ".exe";
				return true;
			}
		}
		fileName = null;
		return false;
	}

	// 取快捷方式对应的注册表子键名（供 CallbackAdvisor.QueryReader 写回主页/目标）。
	private static string GetBrowserRegKey(string file)
	{
		if (Strings.InStr(file, "360安全浏览器") > 0)
		{
			return "360";
		}
		if (Strings.InStr(file, "Google Chrome") > 0)
		{
			return "chrome";
		}
		if (Strings.InStr(file, "2345加速浏览器") > 0)
		{
			return "2345";
		}
		if (Strings.InStr(file, "360极速浏览器") > 0)
		{
			return "360js";
		}
		if (Strings.InStr(file, "360 极速浏览器X") > 0)
		{
			return "360jsx";
		}
		if (Strings.InStr(file, "QQ浏览器") > 0)
		{
			return "qq";
		}
		if (Strings.InStr(file, "极速浏览器") > 0)
		{
			return "jisu";
		}
		if (Strings.InStr(file, "双核浏览器") > 0)
		{
			return "shuanghe";
		}
		if (Strings.InStr(file, "Firefox") > 0 || Strings.InStr(file, "firefox") > 0)
		{
			return "firefox";
		}
		return "edge";
	}

	// 通过 WScript.Shell COM 读取快捷方式（.lnk）的 TargetPath（目标路径）。
	// 副作用：创建并释放 COM 对象；读取失败会抛出。
	public string ReadShortCut(string strFile)
	{
		object objectValue = RuntimeHelpers.GetObjectValue(Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")));
		object[] obj = new object[1] { strFile };
		object[] array = obj;
		object obj2 = NewLateBinding.LateGet(objectValue, null, "CreateShortcut", obj, null, null, new bool[1] { true });
		strFile = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
		object objectValue2 = RuntimeHelpers.GetObjectValue(obj2);
		string result = Conversions.ToString(NewLateBinding.LateGet(objectValue2, null, "TargetPath", new object[0], null, null, null));
		Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(objectValue2));
		Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(objectValue));
		return result;
	}

	// 打开“帮助”网页（jfglzs 官网 software\bangzhu.htm）。
	private void UpdateReader(object sender, EventArgs e)
	{
		Process.Start("http://www.jfglzs.com/software/bangzhu.htm");
	}

	// 收集/接管：反复终止隐藏副本进程与 jfglzsn 主进程，清理名字全由 f~o 组成的隐藏
	// 进程，恢复命令行（DisableCMD=0）、停掉 zmserv 服务并杀其进程，最后用 ClipCursor
	// 把鼠标锁定到主屏全屏矩形。副作用：大量进程终止、注册表写、启动 cmd、锁鼠标。
	private void CollectReader()
	{
		// 原方法带 On Error Resume Next：各步互不依赖，单步失败即跳过继续，故用局部
		// Quiet 逐语句容错；空数组取 [0] 改为长度守卫（等价于跳过该次 Kill）。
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

		string processName = "zmserv";
		string processName2 = Conversions.ToString(CallbackAdvisor.m_RecordAdvisor);
		string processName3 = "jfglzsn";
		// 反复杀隐藏副本与主程序进程，直到两个进程名都取不到为止。
		while (true)
		{
			Process[] processesByName = Process.GetProcessesByName(processName2);
			if (processesByName.Length != 0)
			{
				Quiet(processesByName[0].Kill);
			}
			Process[] processesByName2 = Process.GetProcessesByName(processName3);
			if (processesByName2.Length != 0)
			{
				Quiet(processesByName2[0].Kill);
			}
			if (processesByName.Length == 0 && processesByName2.Length == 0)
			{
				break;
			}
		}
		// 清理名字长度≥4 且每个字符 ASCII 均落在 [102,111]('f'~'o') 的隐藏进程
		// （num5 由 10*10+2 得到 102，即字符 'f'）。
		int num5 = 10;
		num5 = num5 * 10 + 2;
		foreach (Process process in Process.GetProcesses())
		{
			string name = process.ProcessName;
			int num7 = Strings.Len(name);
			if (num7 < 4)
			{
				continue;
			}
			bool allInRange = true;
			for (int num9 = 1; num9 <= num7; num9++)
			{
				int num10 = Strings.Asc(Strings.Mid(name, num9, 1));
				if (num10 < num5 || num10 > num5 + 9)
				{
					allInRange = false;
					break;
				}
			}
			if (allInRange)
			{
				Quiet(process.Kill);
			}
		}
		Quiet(() => CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord));
		Quiet(() => Interaction.Shell("net stop zmserv", AppWinStyle.Hide, Wait: true));
		Quiet(() => Thread.Sleep(1000));
		Process[] processesByName3 = Process.GetProcessesByName(processName);
		if (processesByName3.Length != 0)
		{
			Quiet(processesByName3[0].Kill);
		}
		RECT lpRect = default(RECT);
		lpRect.Left = 0;
		lpRect.Top = 0;
		lpRect.Right = Screen.PrimaryScreen.Bounds.Width;
		lpRect.Bottom = Screen.PrimaryScreen.Bounds.Height;
		Quiet(() => ClipCursor(lpRect));
	}

	// 选择壁纸图片（startupPath\wallpaper 下的 bmp/jpg/jpeg/png）并拉伸铺满设为桌面壁纸；
	// 未选文件则提示。副作用：弹文件对话框、写 Control Panel\Desktop 注册表、调用 SystemParametersInfo。
	private void CallReader(object sender, EventArgs e)
	{
		string text = "";
		using (OpenFileDialog openFileDialog = new OpenFileDialog())
		{
			openFileDialog.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png";
			openFileDialog.InitialDirectory = Application.StartupPath + "\\wallpaper";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = openFileDialog.FileName;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				CompareReader(text, WallpaperStyle.Stretched);
				return;
			}
			catch (Exception)
			{
					MessageBox.Show("设置失败: {ex.Message}");
					return;
			}
		}
		MessageBox.Show("请先选择图片文件");
	}

	// 把系统自带壁纸（C:\Windows\Web\Wallpaper\Windows\img0.jpg）拉伸设为桌面壁纸。
	private void SearchReader(object sender, EventArgs e)
	{
		string string_ = "C:\\Windows\\Web\\Wallpaper\\Windows\\img0.jpg";
		try
		{
			CompareReader(string_, WallpaperStyle.Stretched);
		}
		catch (Exception)
		{
			MessageBox.Show("设置失败: {ex.Message}");
		}
	}

	// 若图片存在则写 Control Panel\Desktop 的 Wallpaper/WallpaperStyle 并调用
	// SystemParametersInfo 立即生效；失败时抛 Win32Exception 由调用方处理。
	private void CompareReader(string imagePath, WallpaperStyle style)
	{
		if (File.Exists(imagePath))
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop", writable: true))
			{
				registryKey.SetValue("Wallpaper", imagePath);
				registryKey.SetValue("WallpaperStyle", "2");
			}
			if (!SystemParametersInfo(20, 0, imagePath, 3))
			{
				throw new Win32Exception();
			}
			return;
		}
		throw new ArgumentException("指定的图片文件不存在");
	}

	// 往 hosts 文件追加一条 “127.0.0.1 <域名>” 映射，已存在则跳过。
	// 副作用：读写 _DefinitionAdvisor 指向的 hosts 文件。
	private void VerifyReader(string domain)
	{
		// 原方法带 On Error Resume Next：读/判断/写三步独立，单步失败跳过继续。
		// 注意：VB 原语义下读取失败时 text 为 null，仍会走追加+写回分支（保持等价）。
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

		string text2 = "127.0.0.1";
		string text = null;
		Quiet(() => text = File.ReadAllText(_DefinitionAdvisor));
		if (text == null || !text.Contains(text2 + " " + domain))
		{
			text = text + Environment.NewLine + text2 + " " + domain;
			Quiet(() => File.WriteAllText(_DefinitionAdvisor, text));
		}
	}

	// 返回指定进程名中最后一个进程的主模块路径（无匹配或读取失败时返回空串）。
	// 副作用：枚举进程、读取各进程 MainModule.FileName。
	public string GetProcessPathsByName(string processName)
	{
		// 原方法带 On Error Resume Next：逐个进程读取，单个失败跳过继续，取最后一个成功值。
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

		string text = "";
		Process[] processesByName = null;
		Quiet(() => processesByName = Process.GetProcessesByName(processName));
		if (processesByName == null)
		{
			return text;
		}
		for (int num5 = 0; num5 < processesByName.Length; num5++)
		{
			Process process = processesByName[num5];
			Quiet(() => text = process.MainModule.FileName);
		}
		return text;
	}

	// 打开“关于/购买”网页（jfglzs 官网 c16.html）。
	private void EnableReader(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start("https://www.jfglzs.com/c16.html");
	}

	// 下载 url 指向的 hosts 模板并合并进 _DicAdvisor：
	// 解析模板中“视频网站：”“产品名：”标记定位段落下标；收集 _DicAdvisor 中已有的
	// “127.0.0.1 域名”条目到 HashSet；再按段落地把模板域名去重后追加
	// “127.0.0.1 域名”。mode == "off" 时取“视频网站：”到“产品名：”之间的段落，
	// 否则取文件头到“视频网站：”之前。成功后加只读/隐藏/系统属性并刷新 DNS。
	// 副作用：联网下载、写 hosts、写注册表 DisableCMD、执行 ipconfig /flushdns。
	private void PatchReader(string url, string mode)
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
		if (!IsPortOpen("www.baidu.com", 443))
		{
			producerAdvisor = false;
			return;
		}
		// 下载模板到临时文件并读取。
		string tempFileName = Path.GetTempFileName();
		Quiet(() =>
		{
			using WebClient webClient = new WebClient();
			webClient.DownloadFile(url, tempFileName);
		});
		string[] array = null;
		Quiet(() => array = File.ReadAllLines(tempFileName));
		if (array == null || array.Length == 0 || Strings.InStr(array[0], "www.") == 0)
		{
			producerAdvisor = false;
			return;
		}
		// 扫描模板：记录“视频网站：”行的前/后一位（num7/num8）与“产品名：”行的前一位（num9）。
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num5 = 0;
		foreach (string left in array)
		{
			if (Operators.CompareString(left, "视频网站：", TextCompare: false) == 0)
			{
				num7 = num5 - 1;
				num8 = num5 + 1;
			}
			if (Operators.CompareString(left, "产品名：", TextCompare: false) == 0)
			{
				num9 = num5 - 1;
			}
			num5++;
		}
		// 读旧 hosts，收集其中已有的“127.0.0.1 域名”条目。
		Quiet(() => File.SetAttributes(_DicAdvisor, FileAttributes.Normal));
		string text = null;
		Quiet(() => text = File.ReadAllText(_DicAdvisor));
		HashSet<string> hashSet = new HashSet<string>();
		if (text != null)
		{
			foreach (string line in text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None))
			{
				if (!line.Trim().StartsWith("127.0.0.1"))
				{
					continue;
				}
				string[] array5 = line.Trim().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (array5.Length > 1)
				{
					hashSet.Add(array5[1].ToLower());
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder(text);
		stringBuilder.AppendLine();
		// 追加模板中第 index 行解析出的域名（已存在则跳过）。
		void AppendLine(int index)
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
		if (Operators.CompareString(mode, "off", TextCompare: false) == 0)
		{
			// "off"：只取“视频网站：”与“产品名：”之间的段落。
			for (int num15 = num8; num15 <= num9; num15++)
			{
				AppendLine(num15);
			}
		}
		else
		{
			// 默认：取文件头到“视频网站：”之前。
			for (int num12 = 0; num12 <= num7; num12++)
			{
				AppendLine(num12);
			}
		}
		Quiet(() => File.WriteAllText(_DicAdvisor, stringBuilder.ToString()));
		producerAdvisor = true;
		Quiet(() => File.SetAttributes(_DicAdvisor, File.GetAttributes(_DicAdvisor) | FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System));
		Quiet(() => CallbackAdvisor.QueryReader(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord));
		Quiet(() => Interaction.Shell("ipconfig /flushdns", AppWinStyle.Hide, Wait: true));
	}

	// Ping 指定主机（超时 timeout 毫秒）：可达返回 true；无网络或异常返回 false。
	private bool PushReader(string host, int timeout)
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

	// TCP 探测主机端口是否可连接（默认 2s 超时），用于联网可用性判断。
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

	// 指定进程名是否有存活进程（有则返回 true）。
	private bool ResetReader(string processName)
	{
		if (Process.GetProcessesByName(processName).Length <= 0)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && tokenAdvisor != null)
			{
				tokenAdvisor.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[DebuggerStepThrough]
	private void AwakeReader()
	{
		Button1 = new Button();
		RadioButton1 = new RadioButton();
		RadioButton2 = new RadioButton();
		RadioButton4 = new RadioButton();
		RadioButton3 = new RadioButton();
		RadioButton6 = new RadioButton();
		RadioButton5 = new RadioButton();
		OpenFileDialog1 = new OpenFileDialog();
		Button2 = new Button();
		GroupBox4 = new GroupBox();
		Label4 = new Label();
		Button3 = new Button();
		TextBox1 = new TextBox();
		Label1 = new Label();
		GroupBox5 = new GroupBox();
		Label8 = new Label();
		pd_new = new TextBox();
		Label2 = new Label();
		RadioButton10 = new RadioButton();
		RadioButton9 = new RadioButton();
		Label10 = new Label();
		RadioButton12 = new RadioButton();
		RadioButton11 = new RadioButton();
		GroupBox_0 = new GroupBox();
		Button_restorepic = new Button();
		Button_selectpic = new Button();
		GroupBox9 = new GroupBox();
		RadioButton13 = new RadioButton();
		RadioButton14 = new RadioButton();
		Label11 = new Label();
		Label12 = new Label();
		Label13 = new Label();
		Label15 = new Label();
		Label16 = new Label();
		GroupBox1 = new GroupBox();
		GroupBox2 = new GroupBox();
		GroupBox3 = new GroupBox();
		GroupBox7 = new GroupBox();
		GroupBox_1 = new GroupBox();
		Label7 = new Label();
		Label5 = new Label();
		Label9 = new Label();
		LinkLabel2 = new LinkLabel();
		Label14 = new Label();
		Label3 = new Label();
		Label6 = new Label();
		Label17 = new Label();
		GroupBox6 = new GroupBox();
		RadioButton8 = new RadioButton();
		RadioButton7 = new RadioButton();
		Label18 = new Label();
		GroupBox8 = new GroupBox();
		RadioButton16 = new RadioButton();
		RadioButton15 = new RadioButton();
		RadioButton17 = new RadioButton();
		Label19 = new Label();
		Label20 = new Label();
		Label21 = new Label();
		GroupBox_2 = new GroupBox();
		RadioButton19 = new RadioButton();
		RadioButton20 = new RadioButton();
		Label22 = new Label();
		Label23 = new Label();
		GroupBox4.SuspendLayout();
		GroupBox5.SuspendLayout();
		GroupBox_0.SuspendLayout();
		GroupBox9.SuspendLayout();
		GroupBox1.SuspendLayout();
		GroupBox2.SuspendLayout();
		GroupBox3.SuspendLayout();
		GroupBox7.SuspendLayout();
		GroupBox_1.SuspendLayout();
		GroupBox6.SuspendLayout();
		GroupBox8.SuspendLayout();
		GroupBox_2.SuspendLayout();
		SuspendLayout();
		Button1.Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Button1.Location = new Point(728, 638);
		Button1.Name = "Button1";
		Button1.Size = new Size(118, 33);
		Button1.TabIndex = 0;
		Button1.Text = "保存设置(需10秒)";
		Button1.UseVisualStyleBackColor = true;
		RadioButton1.AutoSize = true;
		RadioButton1.Location = new Point(6, 11);
		RadioButton1.Name = "RadioButton1";
		RadioButton1.Size = new Size(53, 16);
		RadioButton1.TabIndex = 11;
		RadioButton1.Text = "允 许";
		RadioButton1.UseVisualStyleBackColor = true;
		RadioButton2.AutoSize = true;
		RadioButton2.Checked = true;
		RadioButton2.Location = new Point(81, 11);
		RadioButton2.Name = "RadioButton2";
		RadioButton2.Size = new Size(53, 16);
		RadioButton2.TabIndex = 12;
		RadioButton2.TabStop = true;
		RadioButton2.Text = "禁 止";
		RadioButton2.UseVisualStyleBackColor = true;
		RadioButton4.AutoSize = true;
		RadioButton4.Checked = true;
		RadioButton4.Location = new Point(82, 11);
		RadioButton4.Name = "RadioButton4";
		RadioButton4.Size = new Size(53, 16);
		RadioButton4.TabIndex = 1;
		RadioButton4.TabStop = true;
		RadioButton4.Text = "禁 止";
		RadioButton4.UseVisualStyleBackColor = true;
		RadioButton3.AutoSize = true;
		RadioButton3.Location = new Point(7, 11);
		RadioButton3.Name = "RadioButton3";
		RadioButton3.Size = new Size(47, 16);
		RadioButton3.TabIndex = 0;
		RadioButton3.Text = "允许";
		RadioButton3.UseVisualStyleBackColor = true;
		RadioButton6.AutoSize = true;
		RadioButton6.Checked = true;
		RadioButton6.Location = new Point(81, 11);
		RadioButton6.Name = "RadioButton6";
		RadioButton6.Size = new Size(53, 16);
		RadioButton6.TabIndex = 1;
		RadioButton6.TabStop = true;
		RadioButton6.Text = "禁 止";
		RadioButton6.UseVisualStyleBackColor = true;
		RadioButton5.AutoSize = true;
		RadioButton5.Location = new Point(6, 11);
		RadioButton5.Name = "RadioButton5";
		RadioButton5.Size = new Size(47, 16);
		RadioButton5.TabIndex = 0;
		RadioButton5.Text = "允许";
		RadioButton5.UseVisualStyleBackColor = true;
		OpenFileDialog1.FileName = "OpenFileDialog1";
		OpenFileDialog1.Filter = "exe文件 |*.exe";
		OpenFileDialog1.InitialDirectory = "C:\\Program Files (x86)";
		Button2.Location = new Point(25, 50);
		Button2.Name = "Button2";
		Button2.Size = new Size(123, 27);
		Button2.TabIndex = 16;
		Button2.Text = "手动选择学生端文件";
		Button2.UseVisualStyleBackColor = true;
		GroupBox4.Controls.Add(Label4);
		GroupBox4.Controls.Add(Button3);
		GroupBox4.Controls.Add(TextBox1);
		GroupBox4.Controls.Add(Button2);
		GroupBox4.Controls.Add(Label1);
		GroupBox4.Location = new Point(56, 12);
		GroupBox4.Name = "GroupBox4";
		GroupBox4.Size = new Size(738, 85);
		GroupBox4.TabIndex = 17;
		GroupBox4.TabStop = false;
		GroupBox4.Text = "1、电子教室学生端的文件名和路径";
		Label4.AutoSize = true;
		Label4.Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label4.Location = new Point(184, 67);
		Label4.Name = "Label4";
		Label4.Size = new Size(401, 12);
		Label4.TabIndex = 21;
		Label4.Text = "（红蜘蛛:C:\\Program Files (x86)\\3000soft\\Red Spider\\REDAgent.exe）";
		Button3.Font = new Font("宋体", 9f);
		Button3.Location = new Point(633, 47);
		Button3.Name = "Button3";
		Button3.Size = new Size(81, 27);
		Button3.TabIndex = 20;
		Button3.Text = "设置方法";
		Button3.UseVisualStyleBackColor = true;
		TextBox1.Font = new Font("宋体", 9f);
		TextBox1.Location = new Point(25, 20);
		TextBox1.Name = "TextBox1";
		TextBox1.Size = new Size(689, 21);
		TextBox1.TabIndex = 19;
		Label1.AutoSize = true;
		Label1.Font = new Font("宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label1.Location = new Point(184, 48);
		Label1.Name = "Label1";
		Label1.Size = new Size(401, 12);
		Label1.TabIndex = 17;
		Label1.Text = "（极域:c:\\.\\StudentMain.exe，锐捷云课堂:E:\\..\\ClassMangerApp.exe）";
		GroupBox5.Controls.Add(Label8);
		GroupBox5.Controls.Add(pd_new);
		GroupBox5.Location = new Point(56, 491);
		GroupBox5.Name = "GroupBox5";
		GroupBox5.Size = new Size(520, 57);
		GroupBox5.TabIndex = 19;
		GroupBox5.TabStop = false;
		GroupBox5.Text = "10、设置密码（因极域密码容易查看到，所以本密码不要与极域密码相同）";
		Label8.AutoSize = true;
		Label8.Location = new Point(347, 28);
		Label8.Name = "Label8";
		Label8.Size = new Size(155, 12);
		Label8.TabIndex = 3;
		Label8.Text = "（6位及以上的字母或数字）";
		pd_new.Location = new Point(154, 25);
		pd_new.Name = "pd_new";
		pd_new.PasswordChar = '*';
		pd_new.Size = new Size(192, 21);
		pd_new.TabIndex = 1;
		Label2.AutoSize = true;
		Label2.ForeColor = Color.Red;
		Label2.Location = new Point(73, 545);
		Label2.Name = "Label2";
		Label2.Size = new Size(0, 12);
		Label2.TabIndex = 4;
		RadioButton10.AutoSize = true;
		RadioButton10.Location = new Point(8, 12);
		RadioButton10.Name = "RadioButton10";
		RadioButton10.Size = new Size(59, 16);
		RadioButton10.TabIndex = 1;
		RadioButton10.Text = "不显示";
		RadioButton10.UseVisualStyleBackColor = true;
		RadioButton9.AutoSize = true;
		RadioButton9.Checked = true;
		RadioButton9.Location = new Point(82, 11);
		RadioButton9.Name = "RadioButton9";
		RadioButton9.Size = new Size(53, 16);
		RadioButton9.TabIndex = 0;
		RadioButton9.TabStop = true;
		RadioButton9.Text = "显 示";
		RadioButton9.UseVisualStyleBackColor = true;
		Label10.AutoSize = true;
		Label10.ForeColor = Color.DarkRed;
		Label10.Location = new Point(403, 244);
		Label10.Name = "Label10";
		Label10.Size = new Size(443, 12);
		Label10.TabIndex = 2;
		Label10.Text = "（强烈建议禁止，学生按win+Tab或在任务栏上点右键，可用虚拟桌面来脱离控制）";
		RadioButton12.AutoSize = true;
		RadioButton12.Checked = true;
		RadioButton12.Location = new Point(81, 11);
		RadioButton12.Name = "RadioButton12";
		RadioButton12.Size = new Size(59, 16);
		RadioButton12.TabIndex = 1;
		RadioButton12.TabStop = true;
		RadioButton12.Text = "禁 止 ";
		RadioButton12.UseVisualStyleBackColor = true;
		RadioButton11.AutoSize = true;
		RadioButton11.Location = new Point(7, 11);
		RadioButton11.Name = "RadioButton11";
		RadioButton11.Size = new Size(53, 16);
		RadioButton11.TabIndex = 0;
		RadioButton11.Text = "允 许";
		RadioButton11.UseVisualStyleBackColor = true;
		GroupBox_0.Controls.Add(Button_restorepic);
		GroupBox_0.Controls.Add(Button_selectpic);
		GroupBox_0.Location = new Point(56, 563);
		GroupBox_0.Name = "GroupBox10";
		GroupBox_0.Size = new Size(520, 62);
		GroupBox_0.TabIndex = 23;
		GroupBox_0.TabStop = false;
		GroupBox_0.Text = "11、可选：设置学生电脑桌面";
		Button_restorepic.Location = new Point(371, 20);
		Button_restorepic.Name = "Button_restorepic";
		Button_restorepic.Size = new Size(131, 29);
		Button_restorepic.TabIndex = 1;
		Button_restorepic.Text = "恢复windows默认桌面";
		Button_restorepic.UseVisualStyleBackColor = true;
		Button_selectpic.Location = new Point(200, 20);
		Button_selectpic.Name = "Button_selectpic";
		Button_selectpic.Size = new Size(127, 29);
		Button_selectpic.TabIndex = 0;
		Button_selectpic.Text = "选择背景图(内含6张)";
		Button_selectpic.UseVisualStyleBackColor = true;
		GroupBox9.Controls.Add(RadioButton13);
		GroupBox9.Controls.Add(RadioButton14);
		GroupBox9.Location = new Point(56, 424);
		GroupBox9.Name = "GroupBox9";
		GroupBox9.Size = new Size(520, 53);
		GroupBox9.TabIndex = 15;
		GroupBox9.TabStop = false;
		GroupBox9.Text = "9、扫雷、纸牌、拼图板、谷歌浏览器的小恐龙、Edge浏览器的冲浪等小游戏";
		RadioButton13.AutoSize = true;
		RadioButton13.Checked = true;
		RadioButton13.Location = new Point(277, 28);
		RadioButton13.Name = "RadioButton13";
		RadioButton13.Size = new Size(53, 16);
		RadioButton13.TabIndex = 1;
		RadioButton13.TabStop = true;
		RadioButton13.Text = "禁 止";
		RadioButton13.UseVisualStyleBackColor = true;
		RadioButton14.AutoSize = true;
		RadioButton14.Location = new Point(202, 28);
		RadioButton14.Name = "RadioButton14";
		RadioButton14.Size = new Size(53, 16);
		RadioButton14.TabIndex = 0;
		RadioButton14.Text = "允 许";
		RadioButton14.UseVisualStyleBackColor = true;
		Label11.AutoSize = true;
		Label11.Location = new Point(65, 120);
		Label11.Name = "Label11";
		Label11.Size = new Size(101, 12);
		Label11.TabIndex = 24;
		Label11.Text = "2、USB存储设备：";
		Label12.AutoSize = true;
		Label12.Location = new Point(64, 158);
		Label12.Name = "Label12";
		Label12.Size = new Size(83, 12);
		Label12.TabIndex = 25;
		Label12.Text = "3、\"火绒\"杀毒软件：";
		Label13.AutoSize = true;
		Label13.Location = new Point(64, 200);
		Label13.Name = "Label13";
		Label13.Size = new Size(95, 12);
		Label13.TabIndex = 26;
		Label13.Text = "4、命令提示符：";
		Label15.AutoSize = true;
		Label15.Location = new Point(65, 240);
		Label15.Name = "Label15";
		Label15.Size = new Size(173, 12);
		Label15.TabIndex = 28;
		Label15.Text = "5、windows键和任务栏的右键：";
		Label16.AutoSize = true;
		Label16.Location = new Point(64, 283);
		Label16.Name = "Label16";
		Label16.Size = new Size(197, 12);
		Label16.TabIndex = 29;
		Label16.Text = "6、机器编号（取计算机名的后6位）";
		GroupBox1.Controls.Add(RadioButton1);
		GroupBox1.Controls.Add(RadioButton2);
		GroupBox1.Location = new Point(252, 105);
		GroupBox1.Name = "GroupBox1";
		GroupBox1.Size = new Size(149, 33);
		GroupBox1.TabIndex = 30;
		GroupBox1.TabStop = false;
		GroupBox2.Controls.Add(RadioButton4);
		GroupBox2.Controls.Add(RadioButton3);
		GroupBox2.Location = new Point(252, 146);
		GroupBox2.Name = "GroupBox2";
		GroupBox2.Size = new Size(150, 33);
		GroupBox2.TabIndex = 31;
		GroupBox2.TabStop = false;
		GroupBox3.Controls.Add(RadioButton6);
		GroupBox3.Controls.Add(RadioButton5);
		GroupBox3.Location = new Point(252, 190);
		GroupBox3.Name = "GroupBox3";
		GroupBox3.Size = new Size(149, 33);
		GroupBox3.TabIndex = 32;
		GroupBox3.TabStop = false;
		GroupBox7.Controls.Add(RadioButton12);
		GroupBox7.Controls.Add(RadioButton11);
		GroupBox7.Location = new Point(252, 229);
		GroupBox7.Name = "GroupBox7";
		GroupBox7.Size = new Size(150, 33);
		GroupBox7.TabIndex = 32;
		GroupBox7.TabStop = false;
		GroupBox_1.Controls.Add(RadioButton10);
		GroupBox_1.Controls.Add(RadioButton9);
		GroupBox_1.Location = new Point(252, 269);
		GroupBox_1.Name = "GroupBox12";
		GroupBox_1.Size = new Size(149, 33);
		GroupBox_1.TabIndex = 32;
		GroupBox_1.TabStop = false;
		Label7.AutoSize = true;
		Label7.ForeColor = Color.Black;
		Label7.Location = new Point(402, 203);
		Label7.Name = "Label7";
		Label7.Size = new Size(401, 12);
		Label7.TabIndex = 35;
		Label7.Text = "（建议禁止，DEV C++ 在win7运行可以显示结果2秒，win10上可长期显示）";
		Label5.AutoSize = true;
		Label5.ForeColor = Color.Black;
		Label5.Location = new Point(31, 721);
		Label5.Name = "Label5";
		Label5.Size = new Size(239, 12);
		Label5.TabIndex = 36;
		Label5.Text = "但不能禁止360等其它浏览器下载，不能禁止";
		Label9.AutoSize = true;
		Label9.ForeColor = Color.Black;
		Label9.Location = new Point(34, 747);
		Label9.Name = "Label9";
		Label9.Size = new Size(341, 12);
		Label9.TabIndex = 37;
		Label9.Text = "浏览器，win10和win11只保留edge浏览器，最后再在这里设置。";
		LinkLabel2.AutoSize = true;
		LinkLabel2.BackColor = Color.Transparent;
		LinkLabel2.LinkColor = Color.FromArgb(0, 0, 192);
		LinkLabel2.Location = new Point(389, 747);
		LinkLabel2.Name = "LinkLabel2";
		LinkLabel2.Size = new Size(143, 12);
		LinkLabel2.TabIndex = 39;
		LinkLabel2.TabStop = true;
		LinkLabel2.Text = "chrome浏览器下载地址>>>";
		Label14.AutoSize = true;
		Label14.ForeColor = Color.Black;
		Label14.Location = new Point(400, 160);
		Label14.Name = "Label14";
		Label14.Size = new Size(293, 12);
		Label14.TabIndex = 40;
		Label14.Text = "（建议禁止，学生可用它的\"粉碎文件\"等功能，注：360安全卫士、QQ电脑管家类永远是禁止）";
		Label3.AutoSize = true;
		Label3.Location = new Point(30, 696);
		Label3.Name = "Label3";
		Label3.Size = new Size(905, 12);
		Label3.TabIndex = 41;
		Label3.Text = "注：网上有专门软件来破解小助手，强烈建议禁止浏览器下载文件。禁止后，学生可以在浏览器中复制图片，然后粘贴。本软件可禁止chrome、edge、firfox、IE的下载，";
		Label6.AutoSize = true;
		Label6.Location = new Point(273, 721);
		Label6.Name = "Label6";
		Label6.Size = new Size(521, 12);
		Label6.TabIndex = 42;
		Label6.Text = "假chrome(显示:谷歌浏览器)的小恐龙游戏，所以要先卸载一些浏览器，win7只保留google chrome";
		Label17.AutoSize = true;
		Label17.Location = new Point(62, 653);
		Label17.Name = "Label17";
		Label17.Size = new Size(221, 12);
		Label17.TabIndex = 33;
		Label17.Text = "12、浏览器下载软件和设置文件夹选项：";
		GroupBox6.Controls.Add(RadioButton8);
		GroupBox6.Controls.Add(RadioButton7);
		GroupBox6.Location = new Point(285, 640);
		GroupBox6.Name = "GroupBox6";
		GroupBox6.Size = new Size(165, 33);
		GroupBox6.TabIndex = 33;
		GroupBox6.TabStop = false;
		RadioButton8.AutoSize = true;
		RadioButton8.Checked = true;
		RadioButton8.Location = new Point(94, 11);
		RadioButton8.Name = "RadioButton8";
		RadioButton8.Size = new Size(59, 16);
		RadioButton8.TabIndex = 1;
		RadioButton8.TabStop = true;
		RadioButton8.Text = "禁 止 ";
		RadioButton8.UseVisualStyleBackColor = true;
		RadioButton7.AutoSize = true;
		RadioButton7.Location = new Point(16, 11);
		RadioButton7.Name = "RadioButton7";
		RadioButton7.Size = new Size(53, 16);
		RadioButton7.TabIndex = 0;
		RadioButton7.Text = "允 许";
		RadioButton7.UseVisualStyleBackColor = true;
		Label18.AutoSize = true;
		Label18.ForeColor = Color.DarkRed;
		Label18.Location = new Point(453, 653);
		Label18.Name = "Label18";
		Label18.Size = new Size(137, 12);
		Label18.TabIndex = 43;
		Label18.Text = "（强烈建议禁止！！！）";
		GroupBox8.Controls.Add(RadioButton16);
		GroupBox8.Controls.Add(RadioButton15);
		GroupBox8.Controls.Add(RadioButton17);
		GroupBox8.Location = new Point(255, 311);
		GroupBox8.Name = "GroupBox8";
		GroupBox8.Size = new Size(303, 33);
		GroupBox8.TabIndex = 45;
		GroupBox8.TabStop = false;
		RadioButton16.AutoSize = true;
		RadioButton16.Checked = true;
		RadioButton16.Location = new Point(79, 13);
		RadioButton16.Name = "RadioButton16";
		RadioButton16.Size = new Size(143, 16);
		RadioButton16.TabIndex = 53;
		RadioButton16.TabStop = true;
		RadioButton16.Text = "仅C++可生成新exe文件";
		RadioButton16.UseVisualStyleBackColor = true;
		RadioButton15.AutoSize = true;
		RadioButton15.Location = new Point(5, 13);
		RadioButton15.Name = "RadioButton15";
		RadioButton15.Size = new Size(71, 16);
		RadioButton15.TabIndex = 1;
		RadioButton15.Text = "全部允许";
		RadioButton15.UseVisualStyleBackColor = true;
		RadioButton17.AutoSize = true;
		RadioButton17.Location = new Point(227, 13);
		RadioButton17.Name = "RadioButton17";
		RadioButton17.Size = new Size(71, 16);
		RadioButton17.TabIndex = 0;
		RadioButton17.Text = "全部禁止";
		RadioButton17.UseVisualStyleBackColor = true;
		Label19.AutoSize = true;
		Label19.Location = new Point(64, 326);
		Label19.Name = "Label19";
		Label19.Size = new Size(197, 12);
		Label19.TabIndex = 44;
		Label19.Text = "7、新的exe、reg、bat等高危文件：";
		Label20.AutoSize = true;
		Label20.ForeColor = Color.Black;
		Label20.Location = new Point(559, 326);
		Label20.Name = "Label20";
		Label20.Size = new Size(275, 12);
		Label20.TabIndex = 51;
		Label20.Text = "（如果不是全部允许，安装软件或复制exe文件到硬盘，要先退出小助手）";
		Label21.AutoSize = true;
		Label21.ForeColor = Color.Black;
		Label21.Location = new Point(564, 375);
		Label21.Name = "Label21";
		Label21.Size = new Size(275, 12);
		Label21.TabIndex = 54;
		Label21.Text = "（mpython、考试软件、3d one不能设为完全禁止）";
		GroupBox_2.Controls.Add(RadioButton19);
		GroupBox_2.Controls.Add(RadioButton20);
		GroupBox_2.Location = new Point(255, 362);
		GroupBox_2.Name = "GroupBox11";
		GroupBox_2.Size = new Size(303, 33);
		GroupBox_2.TabIndex = 53;
		GroupBox_2.TabStop = false;
		RadioButton19.AutoSize = true;
		RadioButton19.Checked = true;
		RadioButton19.Location = new Point(79, 13);
		RadioButton19.Name = "RadioButton19";
		RadioButton19.Size = new Size(71, 16);
		RadioButton19.TabIndex = 53;
		RadioButton19.TabStop = true;
		RadioButton19.Text = "自动关闭";
		RadioButton19.UseVisualStyleBackColor = true;
		RadioButton20.AutoSize = true;
		RadioButton20.Location = new Point(227, 13);
		RadioButton20.Name = "RadioButton20";
		RadioButton20.Size = new Size(71, 16);
		RadioButton20.TabIndex = 0;
		RadioButton20.Text = "完全禁止";
		RadioButton20.UseVisualStyleBackColor = true;
		Label22.AutoSize = true;
		Label22.Location = new Point(62, 377);
		Label22.Name = "Label22";
		Label22.Size = new Size(95, 12);
		Label22.TabIndex = 52;
		Label22.Text = "8、注册表编辑：";
		Label23.AutoSize = true;
		Label23.ForeColor = Color.Black;
		Label23.Location = new Point(402, 118);
		Label23.Name = "Label23";
		Label23.Size = new Size(503, 12);
		Label23.TabIndex = 40;
		Label23.Text = "（如果要使用机器人等外部设备，要设为允许，你可使用电子教室控制USB存储的开放和禁止）";
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(958, 787);
		base.Controls.Add(Label21);
		base.Controls.Add(GroupBox_2);
		base.Controls.Add(Label22);
		base.Controls.Add(Label20);
		base.Controls.Add(GroupBox8);
		base.Controls.Add(Label19);
		base.Controls.Add(Label18);
		base.Controls.Add(GroupBox6);
		base.Controls.Add(Label17);
		base.Controls.Add(Label6);
		base.Controls.Add(Label3);
		base.Controls.Add(Label23);
		base.Controls.Add(Label14);
		base.Controls.Add(LinkLabel2);
		base.Controls.Add(Label9);
		base.Controls.Add(Label5);
		base.Controls.Add(Label7);
		base.Controls.Add(Label10);
		base.Controls.Add(GroupBox3);
		base.Controls.Add(GroupBox7);
		base.Controls.Add(GroupBox_1);
		base.Controls.Add(GroupBox2);
		base.Controls.Add(GroupBox1);
		base.Controls.Add(Label16);
		base.Controls.Add(Label15);
		base.Controls.Add(Label13);
		base.Controls.Add(Label12);
		base.Controls.Add(Label11);
		base.Controls.Add(GroupBox9);
		base.Controls.Add(GroupBox_0);
		base.Controls.Add(Label2);
		base.Controls.Add(GroupBox5);
		base.Controls.Add(GroupBox4);
		base.Controls.Add(Button1);
		base.Name = "Form1";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "设 置";
		GroupBox4.ResumeLayout(performLayout: false);
		GroupBox4.PerformLayout();
		GroupBox5.ResumeLayout(performLayout: false);
		GroupBox5.PerformLayout();
		GroupBox_0.ResumeLayout(performLayout: false);
		GroupBox9.ResumeLayout(performLayout: false);
		GroupBox9.PerformLayout();
		GroupBox1.ResumeLayout(performLayout: false);
		GroupBox1.PerformLayout();
		GroupBox2.ResumeLayout(performLayout: false);
		GroupBox2.PerformLayout();
		GroupBox3.ResumeLayout(performLayout: false);
		GroupBox3.PerformLayout();
		GroupBox7.ResumeLayout(performLayout: false);
		GroupBox7.PerformLayout();
		GroupBox_1.ResumeLayout(performLayout: false);
		GroupBox_1.PerformLayout();
		GroupBox6.ResumeLayout(performLayout: false);
		GroupBox6.PerformLayout();
		GroupBox8.ResumeLayout(performLayout: false);
		GroupBox8.PerformLayout();
		GroupBox_2.ResumeLayout(performLayout: false);
		GroupBox_2.PerformLayout();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}

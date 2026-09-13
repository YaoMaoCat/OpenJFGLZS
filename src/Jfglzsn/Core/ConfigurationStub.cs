// =============================================================================
// ConfigurationStub.cs —— jfglzsn.exe 的“My.*”项目模板宿主（VB 自动生成）
//
// VB.NET 的 My.MyProject 模板类：为 WinForms 程序提供
// My.Forms（四个窗体单例）、My.Application、My.Computer、My.User、
// My.WebServices 的强类型访问入口。主窗体借其 CalcObject.Form1/Form2/... 存取
// 全局窗体单例；ObjectStub（My.Application）经 CheckObject 执行进程启动。
// 命名含大量混淆残留词缀（Stub/Configuration），保留原样不重命名。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1.Internal;

[GeneratedCode("MyTemplate", "11.0.0.0")]
[HideModuleName]
[StandardModule]
internal sealed class ConfigurationStub
{
	// ---- DescriptorConfiguration：对应 VB 的 My.Forms ----
	// 以惰性单例方式维护四个窗体（Form1~Form4），首次访问时自动 new 出来。
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class DescriptorConfiguration
	{
		// 线程内窗体现有实例缓存表（按窗体类型分线程缓存）。
		[ThreadStatic]
		private static Hashtable m_FactoryConfiguration;

		// 四个窗体单例字段（与 My.Forms.Form1..Form4 对应）。
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form1 m_CustomerConfiguration;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form2 _DatabaseConfiguration;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form3 connectionConfiguration;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form4 _PrinterConfiguration;

		// 主窗体（托盘/监控主界面）单例访问器。
		public Form1 Form1
		{
			get
			{
				m_CustomerConfiguration = DeleteStub(m_CustomerConfiguration);
				return m_CustomerConfiguration;
			}
			set
			{
				if (value != m_CustomerConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					CheckStub(ref m_CustomerConfiguration);
				}
			}
		}

		// 设置/警告大窗体（全屏锁屏）单例访问器。
		public Form2 Form2
		{
			get
			{
				_DatabaseConfiguration = DeleteStub(_DatabaseConfiguration);
				return _DatabaseConfiguration;
			}
			set
			{
				if (value != _DatabaseConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					CheckStub(ref _DatabaseConfiguration);
				}
			}
		}

		// 小警告窗体（居中置顶提示）单例访问器。
		public Form3 Form3
		{
			get
			{
				connectionConfiguration = DeleteStub(connectionConfiguration);
				return connectionConfiguration;
			}
			set
			{
				if (value != connectionConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					CheckStub(ref connectionConfiguration);
				}
			}
		}

		// 第二套设置/密码窗体单例访问器。
		public Form4 Form4
		{
			get
			{
				_PrinterConfiguration = DeleteStub(_PrinterConfiguration);
				return _PrinterConfiguration;
			}
			set
			{
				if (value != _PrinterConfiguration)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					CheckStub(ref _PrinterConfiguration);
				}
			}
		}

		// 取窗体单例：实例不存在或已 Dispose 时 new 一个；用 Hashtable 防递归创建。
		[DebuggerHidden]
		private static T DeleteStub<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || Instance.IsDisposed)
			{
				if (m_FactoryConfiguration == null)
				{
					m_FactoryConfiguration = new Hashtable();
				}
				else if (m_FactoryConfiguration.ContainsKey(typeof(T)))
				{
					throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
				}
				m_FactoryConfiguration.Add(typeof(T), null);
				TargetInvocationException ex = default(TargetInvocationException);
				try
				{
					return new T();
				}
				catch (TargetInvocationException obj) when (obj.InnerException != null)
				{
				    throw new InvalidOperationException(Utils.GetResourceString("WinForms_SeeInnerException", obj.InnerException.Message), obj.InnerException);
				}
				finally
				{
					m_FactoryConfiguration.Remove(typeof(T));
				}
			}
			return Instance;
		}

		// 释放窗体实例并置空（配合 set 使用）。
		[DebuggerHidden]
		private void CheckStub<T>(ref T gparam_0) where T : Form
		{
			gparam_0.Dispose();
			gparam_0 = null;
		}

		// 以下为模板自带的 Equals/GetHashCode/ToString 等重写样板。
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public DescriptorConfiguration()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(obj));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal Type LogoutStub()
		{
			return typeof(DescriptorConfiguration);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	// ---- AdapterConfiguration：对应 VB 的 My.WebServices（本项目未使用 Web 服务）----
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	internal sealed class AdapterConfiguration
	{
		// 以下全部为模板样板方法，无实际业务逻辑。
		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(obj));
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal Type ExcludeStub()
		{
			return typeof(AdapterConfiguration);
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		[DebuggerHidden]
		private static T CountStub<T>(T instance) where T : new()
		{
			if (instance != null)
			{
				return instance;
			}
			return new T();
		}

		[DebuggerHidden]
		private void CloneStub<T>(ref T gparam_0)
		{
			gparam_0 = default(T);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public AdapterConfiguration()
		{
		}
	}

	// ---- PropertyConfiguration<T>：线程内惰性单例容器，承载各类 My 对象 ----
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class PropertyConfiguration<T> where T : new()
	{
		[CompilerGenerated]
		[ThreadStatic]
		private static T _VisitorConfiguration;

		// 惰性取单例：首次调用时 new T() 并缓存（每个线程一份）。
		[SpecialName]
		[DebuggerHidden]
		internal T SortStub()
		{
			if (_VisitorConfiguration == null)
			{
				_VisitorConfiguration = new T();
			}
			return _VisitorConfiguration;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public PropertyConfiguration()
		{
		}
	}

	// 各类 My 对象容器：Computer、My.Application(ObjectStub)、User、Forms、WebServices。
	private static readonly PropertyConfiguration<StubStub> m_RefStub;

	private static readonly PropertyConfiguration<ObjectStub> _SingletonStub;

	private static readonly PropertyConfiguration<User> m_SystemStub;

	private static PropertyConfiguration<DescriptorConfiguration> m_StructStub;

	private static readonly PropertyConfiguration<AdapterConfiguration> instanceStub;

	// 对应 VB 的 My.Computer。
	[HelpKeyword("My.Computer")]
	internal static StubStub PopObject
	{
		[DebuggerHidden]
		get
		{
			return m_RefStub.SortStub();
		}
	}

	// 对应 VB 的 My.Application（程序主实例，Run 入口见 ObjectStub）。
	[HelpKeyword("My.Application")]
	internal static ObjectStub CheckObject
	{
		[DebuggerHidden]
		get
		{
			return _SingletonStub.SortStub();
		}
	}

	// 对应 VB 的 My.User。
	[HelpKeyword("My.User")]
	internal static User RateObject
	{
		[DebuggerHidden]
		get
		{
			return m_SystemStub.SortStub();
		}
	}

	// 对应 VB 的 My.Forms（四个窗体的访问入口）。
	[HelpKeyword("My.Forms")]
	internal static DescriptorConfiguration CalcObject
	{
		[DebuggerHidden]
		get
		{
			return m_StructStub.SortStub();
		}
	}

	// 对应 VB 的 My.WebServices。
	[HelpKeyword("My.WebServices")]
	internal static AdapterConfiguration IncludeObject
	{
		[DebuggerHidden]
		get
		{
			return instanceStub.SortStub();
		}
	}

	// 静态构造：初始化各单例容器。
	static ConfigurationStub()
	{
		m_RefStub = new PropertyConfiguration<StubStub>();
		_SingletonStub = new PropertyConfiguration<ObjectStub>();
		m_SystemStub = new PropertyConfiguration<User>();
		m_StructStub = new PropertyConfiguration<DescriptorConfiguration>();
		instanceStub = new PropertyConfiguration<AdapterConfiguration>();
	}
}

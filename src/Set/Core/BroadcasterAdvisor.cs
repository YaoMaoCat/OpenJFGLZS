// =============================================================================
// BroadcasterAdvisor.cs —— set.exe 的“My”根命名空间宿主（VB 自动生成）
//
// 对应 VB 工程的 My 对象：集中暴露 My.Computer / My.Application / My.User /
// My.Forms / My.WebServices 五个对象。其中 My.Forms 的 ItemAdvisor 持有本套
// 三张窗体（Form1 主设置、Form3 提醒、load 启动进度），业务代码通过
// BroadcasterAdvisor.ComputeReader.Form1 等入口拿窗体单例。
// 恒久命名说明：BroadcasterAdvisor 是 de4dot 对 VB “My” 根模块的混淆词缀；
// 其下各子类亦为混淆词缀，映射见类内注释。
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

// My 根模块：为全工程提供 My.Computer/My.Application/My.Forms 等访问入口。
[GeneratedCode("MyTemplate", "11.0.0.0")]
[HideModuleName]
[StandardModule]
internal sealed class BroadcasterAdvisor
{
	// —— My.Forms 集合宿主：为 My.Forms.Form1/Form3/load 提供按需创建的窗体单例。
	// 恒久命名说明：ItemAdvisor 恒映射为 “My.Forms”，三窗体字段 _TaskAdvisor /
	// m_TestAdvisor / _CandidateAdvisor 分别恒映射为 Form1 / Form3 / load。
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class ItemAdvisor
	{
		// 跨线程窗体创建防护表：类型 -> null 占位，防递归实例化。
		[ThreadStatic]
		private static Hashtable m_DispatcherAdvisor;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form1 _TaskAdvisor;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form3 m_TestAdvisor;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public load _CandidateAdvisor;

		// My.Forms.Form1：惰性创建主设置窗体，作为全局单例访问入口。
		public Form1 Form1
		{
			get
			{
				_TaskAdvisor = SetReader(_TaskAdvisor);
				return _TaskAdvisor;
			}
			set
			{
				if (value != _TaskAdvisor)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					LoginReader(ref _TaskAdvisor);
				}
			}
		}

		// My.Forms.Form3：惰性创建“提醒”窗体，作为全局单例访问入口。
		public Form3 Form3
		{
			get
			{
				m_TestAdvisor = SetReader(m_TestAdvisor);
				return m_TestAdvisor;
			}
			set
			{
				if (value != m_TestAdvisor)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					LoginReader(ref m_TestAdvisor);
				}
			}
		}

		// My.Forms.load：惰性创建启动进度（密码校验）窗体，作为全局单例访问入口。
		public load load
		{
			get
			{
				_CandidateAdvisor = SetReader(_CandidateAdvisor);
				return _CandidateAdvisor;
			}
			set
			{
				if (value != _CandidateAdvisor)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					LoginReader(ref _CandidateAdvisor);
				}
			}
		}

		// 按需创建窗体实例（带递归创建防护，防止窗体构造函数内再次访问同类而死循环）。
		[DebuggerHidden]
		private static T SetReader<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || Instance.IsDisposed)
			{
				if (m_DispatcherAdvisor == null)
				{
					m_DispatcherAdvisor = new Hashtable();
				}
				else if (m_DispatcherAdvisor.ContainsKey(typeof(T)))
				{
					throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
				}
				m_DispatcherAdvisor.Add(typeof(T), null);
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
					m_DispatcherAdvisor.Remove(typeof(T));
				}
			}
			return Instance;
		}

		// 释放指定窗体并把引用置空。
		[DebuggerHidden]
		private void LoginReader<T>(ref T gparam_0) where T : Form
		{
			gparam_0.Dispose();
			gparam_0 = null;
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ItemAdvisor()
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
		internal Type PostReader()
		{
			return typeof(ItemAdvisor);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	// —— My.WebServices 集合宿主：为 My.WebServices 提供 Web 服务代理惰性创建。
	// 恒久命名说明：AdapterAdvisor 恒映射为 “My.WebServices”（本工程未实际使用）。
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	internal sealed class AdapterAdvisor
	{
		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(obj));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal Type DestroyReader()
		{
			return typeof(AdapterAdvisor);
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		// 返回非空实例，否则新建（Web 服务的惰性单例创建）。
		[DebuggerHidden]
		private static T InvokeReader<T>(T instance) where T : new()
		{
			if (instance != null)
			{
				return instance;
			}
			return new T();
		}

		// 把 Web 服务引用置为默认值（释放句柄的骨架）。
		[DebuggerHidden]
		private void CancelReader<T>(ref T gparam_0)
		{
			gparam_0 = default(T);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public AdapterAdvisor()
		{
		}
	}

	// —— 线程静态单例容器：为 My 各宿主对象提供每线程唯一的实例。
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class ServiceAdvisor<T> where T : new()
	{
		// 线程静态存储的宿主实例。
		[ThreadStatic]
		[CompilerGenerated]
		private static T m_ProcessAdvisor;

		// 取得（必要时创建）当前线程的宿主实例。
		[SpecialName]
		[DebuggerHidden]
		internal T AssetReader()
		{
			if (m_ProcessAdvisor == null)
			{
				m_ProcessAdvisor = new T();
			}
			return m_ProcessAdvisor;
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ServiceAdvisor()
		{
		}
	}

	// 各 My 宿主对象的线程静态单例容器（分别对应 Computer/Application/User/Forms/WebServices）。
	private static readonly ServiceAdvisor<AdvisorAdvisor> _ConfigAdvisor;

	private static readonly ServiceAdvisor<ReaderAdvisor> statusAdvisor;

	private static readonly ServiceAdvisor<User> modelAdvisor;

	private static ServiceAdvisor<ItemAdvisor> strategyAdvisor;

	private static readonly ServiceAdvisor<AdapterAdvisor> iteratorAdvisor;

	// My.Computer 访问入口（映射到 AdvisorAdvisor）。
	[HelpKeyword("My.Computer")]
	internal static AdvisorAdvisor CalculateReader
	{
		[DebuggerHidden]
		get
		{
			return _ConfigAdvisor.AssetReader();
		}
	}

	// My.Application 访问入口（映射到 ReaderAdvisor）。
	[HelpKeyword("My.Application")]
	internal static ReaderAdvisor ExcludeReader
	{
		[DebuggerHidden]
		get
		{
			return statusAdvisor.AssetReader();
		}
	}

	// My.User 访问入口（Microsoft.VisualBasic.User）。
	[HelpKeyword("My.User")]
	internal static User IncludeReader
	{
		[DebuggerHidden]
		get
		{
			return modelAdvisor.AssetReader();
		}
	}

	// My.Forms 访问入口（映射到 ItemAdvisor，代码中大量经此获得窗体单例）。
	[HelpKeyword("My.Forms")]
	internal static ItemAdvisor ComputeReader
	{
		[DebuggerHidden]
		get
		{
			return strategyAdvisor.AssetReader();
		}
	}

	// My.WebServices 访问入口（本工程未实际使用）。
	[HelpKeyword("My.WebServices")]
	internal static AdapterAdvisor VisitReader
	{
		[DebuggerHidden]
		get
		{
			return iteratorAdvisor.AssetReader();
		}
	}

	// 静态构造：创建各依赖组件（ServiceAdvisor 系列）实例。
	static BroadcasterAdvisor()
	{
		_ConfigAdvisor = new ServiceAdvisor<AdvisorAdvisor>();
		statusAdvisor = new ServiceAdvisor<ReaderAdvisor>();
		modelAdvisor = new ServiceAdvisor<User>();
		strategyAdvisor = new ServiceAdvisor<ItemAdvisor>();
		iteratorAdvisor = new ServiceAdvisor<AdapterAdvisor>();
	}
}

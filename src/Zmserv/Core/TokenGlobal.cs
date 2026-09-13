// =============================================================================
// TokenGlobal.cs —— zmserv.exe 的“My”全局命名宿主模板（My 容器）
//
// VB.NET 编译器为 My 命名空间生成的宿主模板块，集中托管四个 My 全局对象：
//   My.Computer（GlobalGlobal）、My.Application（UtilsGlobal）、
//   My.User（User）、My.WebServices（ProductGlobal）。
// 全以液惰单例（PrinterGlobal）方式暴露，业务逻辑几乎不使用，
// 主要作为模板骨架保留，混淆命名 TokenGlobal 实际角色是 My 宿主。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace zmserv.Internal;

/// <summary>
/// My 命名空间宿主：以单例集合形式提供 My.Computer / My.Application / My.User / My.WebServices。
/// 混淆命名 TokenGlobal 实际为 VB 生成的 My 全局对象容器（模板类）。
/// </summary>
[GeneratedCode("MyTemplate", "11.0.0.0")]
[StandardModule]
[HideModuleName]
internal sealed class TokenGlobal
{
	/// <summary>
	/// My.WebServices 对应的强类型 Web 服务集合（临时空模板）。
	/// 原为 SoapHttpClientProtocol 集合，反编译后仅剩空实现，业务不使用。
	/// </summary>
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	internal sealed class ProductGlobal
	{
		/// <summary>重写 Equals，仅剥离运行时包装后委托基类（模板方法）。</summary>
		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(obj));
		}

		/// <summary>重写 GetHashCode，委托基类（模板方法）。</summary>
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>返回自身类型（模板方法）。</summary>
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		internal Type SortUtils()
		{
			return typeof(ProductGlobal);
		}

		/// <summary>重写 ToString，委托基类（模板方法）。</summary>
		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <summary>若实例为空则创建新实例，否则原样返回（模板辅助方法）。</summary>
		[DebuggerHidden]
		private static T TestUtils<T>(T instance) where T : new()
		{
			if (instance != null)
			{
				return instance;
			}
			return new T();
		}

		/// <summary>将泛型引用参数置为默认值（模板辅助方法）。</summary>
		[DebuggerHidden]
		private void ViewUtils<T>(ref T gparam_0)
		{
			gparam_0 = default(T);
		}

		/// <summary>构造函数：空实现。</summary>
		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ProductGlobal()
		{
		}
	}

	/// <summary>
	/// 线程级惰性单例容器：为给定类型保证每线程仅一个实例。
	/// 混淆命名 PrinterGlobal 实际角色是 My 对象的单例加载器。
	/// </summary>
	[ComVisible(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class PrinterGlobal<T> where T : new()
	{
		[CompilerGenerated]
		[ThreadStatic]
		private static T prototypeGlobal;

		/// <summary>获取（必要时创建）当前线程的单例实例。</summary>
		[SpecialName]
		[DebuggerHidden]
		internal T CancelUtils()
		{
			if (prototypeGlobal == null)
			{
				// 首次访问时创建实例并缓存
				prototypeGlobal = new T();
			}
			return prototypeGlobal;
		}

		/// <summary>构造函数：空实现。</summary>
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public PrinterGlobal()
		{
		}
	}

	// 以下四个静态只读字段分别为四类 My 全局对象的单例容器

	// My.Computer 对象容器（GlobalGlobal）
	private static readonly PrinterGlobal<GlobalGlobal> m_CallbackGlobal;

	// My.Application 对象容器（UtilsGlobal）
	private static readonly PrinterGlobal<UtilsGlobal> m_AttrGlobal;

	// My.User 对象容器（VB 内置 User 类型）
	private static readonly PrinterGlobal<User> m_InitializerGlobal;

	// My.WebServices 对象容器（ProductGlobal）
	private static readonly PrinterGlobal<ProductGlobal> m_FactoryGlobal;

	/// <summary>My.Computer：计算机级信息访问入口。</summary>
	[HelpKeyword("My.Computer")]
	internal static GlobalGlobal FindUtils
	{
		[DebuggerHidden]
		get
		{
			return m_CallbackGlobal.CancelUtils();
		}
	}

	/// <summary>My.Application：应用级信息访问入口。</summary>
	[HelpKeyword("My.Application")]
	internal static UtilsGlobal ConnectUtils
	{
		[DebuggerHidden]
		get
		{
			return m_AttrGlobal.CancelUtils();
		}
	}

	/// <summary>My.User：当前用户身份信息访问入口。</summary>
	[HelpKeyword("My.User")]
	internal static User IncludeUtils
	{
		[DebuggerHidden]
		get
		{
			return m_InitializerGlobal.CancelUtils();
		}
	}

	/// <summary>My.WebServices：强类型 Web 服务集合访问入口（空模板）。</summary>
	[HelpKeyword("My.WebServices")]
	internal static ProductGlobal DisableUtils
	{
		[DebuggerHidden]
		get
		{
			return m_FactoryGlobal.CancelUtils();
		}
	}

	/// <summary>静态构造：初始化四类 My 对象的惰性单例容器。</summary>
	static TokenGlobal()
	{
		// 初始化 My.Computer 容器
		m_CallbackGlobal = new PrinterGlobal<GlobalGlobal>();
		// 初始化 My.Application 容器
		m_AttrGlobal = new PrinterGlobal<UtilsGlobal>();
		// 初始化 My.User 容器
		m_InitializerGlobal = new PrinterGlobal<User>();
		// 初始化 My.WebServices 容器
		m_FactoryGlobal = new PrinterGlobal<ProductGlobal>();
	}
}

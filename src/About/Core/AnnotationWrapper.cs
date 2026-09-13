// =============================================================================
// AnnotationWrapper.cs —— about.exe 的“My”命名空间宿主（VB 自动生成模板）
//
// VB.NET 的 My.Forms / My.Computer / My.Application / My.User / My.WebServices
// 在反编译后合并成此宿主类：以线程惰性单例的方式对外暴露整套程序的
// 窗体集合（Form1/Form3）、计算机设备访问、应用启动框架与用户信息等。
// 本身不包含业务逻辑，业务见 ModelWrapper.cs 与各 Form。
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
using WindowsApplication1;

namespace about.Internal;

[GeneratedCode("MyTemplate", "11.0.0.0")]
[StandardModule]
[HideModuleName]
// 混淆宿主类：集中提供 My.Computer / My.Application / My.Forms 等全局对象。
// 命名含混淆残留词缀“Wrapper”，代表真实角色“My 命名空间宿主”。
internal sealed class AnnotationWrapper
{
	// My.Forms:about.exe 的窗体集合容器（对应 VB 的 My.Forms）。
	// 首次访问某窗体时按需 new 一个实例并缓存（线程本地），避免重复创建。
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	internal sealed class DatabaseWrapper
	{
		// 线程本地窗体缓存表（键为窗体类型，值为 null 占位表示正在创建）。
		[ThreadStatic]
		private static Hashtable _UtilsWrapper;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form1 _GetterWrapper;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form3 merchantWrapper;

		// Form1 单例访问器：主窗体（机器码/关于窗口）。
		public Form1 Form1
		{
			get
			{
				// 为空或已释放时重新创建并缓存。
				_GetterWrapper = GetRepository(_GetterWrapper);
				return _GetterWrapper;
			}
			set
			{
				// 只允许置空（释放）以强制下次重建，不允许赋值新实例。
				if (value != _GetterWrapper)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					FlushRepository(ref _GetterWrapper);
				}
			}
		}

		// Form3 单例访问器：密码操作窗体（退出/恢复监控）。
		public Form3 Form3
		{
			get
			{
				merchantWrapper = GetRepository(merchantWrapper);
				return merchantWrapper;
			}
			set
			{
				if (value != merchantWrapper)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					FlushRepository(ref merchantWrapper);
				}
			}
		}

		// 通用窗体获取逻辑：实例为空或已释放时，线程本地缓存表中注册“创建中”，
		// 然后 new 一个 T 实例；VB 反射创建异常转为 InvalidOperationException。
		[DebuggerHidden]
		private static T GetRepository<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || Instance.IsDisposed)
			{
				if (_UtilsWrapper == null)
				{
					_UtilsWrapper = new Hashtable();
				}
				else if (_UtilsWrapper.ContainsKey(typeof(T)))
				{
					// 已在该线程创建中：防止递归重复创建窗体。
					throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
				}
				_UtilsWrapper.Add(typeof(T), null);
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
					_UtilsWrapper.Remove(typeof(T));
				}
			}
			return Instance;
		}

		// 释放窗体并把引用置空（置空后下次访问会重建）。
		[DebuggerHidden]
		private void FlushRepository<T>(ref T gparam_0) where T : Form
		{
			gparam_0.Dispose();
			gparam_0 = null;
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DatabaseWrapper()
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
		internal Type FillRepository()
		{
			return typeof(DatabaseWrapper);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	// My.WebServices:Web 服务访问容器（本工程未使用，保留空模板骨架）。
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	internal sealed class ExpressionWrapper
	{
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
		internal Type AddRepository()
		{
			return typeof(ExpressionWrapper);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public override string ToString()
		{
			return base.ToString();
		}

		[DebuggerHidden]
		private static T RateRepository<T>(T instance) where T : new()
		{
			if (instance != null)
			{
				return instance;
			}
			return new T();
		}

		[DebuggerHidden]
		private void RemoveRepository<T>(ref T gparam_0)
		{
			gparam_0 = default(T);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public ExpressionWrapper()
		{
		}
	}

	// 自定义惰性单例容器（对应 VB 的 SingleInstance 泛型模式）。
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class IdentifierWrapper<T> where T : new()
	{
		// 线程本地单例实例。
		[CompilerGenerated]
		[ThreadStatic]
		private static T _ProcessWrapper;

		// 返回线程本地单例：为空则先 new 一个再返回。
		[SpecialName]
		[DebuggerHidden]
		internal T StartRepository()
		{
			if (_ProcessWrapper == null)
			{
				_ProcessWrapper = new T();
			}
			return _ProcessWrapper;
		}
		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IdentifierWrapper()
		{
		}
	}

	// 各单例字段：分别对应 My.Computer / My.Application / My.User / My.Forms / My.WebServices。
	private static readonly IdentifierWrapper<WrapperWrapper> _AccountWrapper;

	private static readonly IdentifierWrapper<RepositoryWrapper> managerWrapper;

	private static readonly IdentifierWrapper<User> _InfoWrapper;

	private static IdentifierWrapper<DatabaseWrapper> m_ConfigurationWrapper;

	private static readonly IdentifierWrapper<ExpressionWrapper> _GlobalWrapper;

	// My.Computer：计算机设备访问（磁盘、键盘、网络等 VB 模板）。
	[HelpKeyword("My.Computer")]
	internal static WrapperWrapper SetRepository
	{
		[DebuggerHidden]
		get
		{
			return _AccountWrapper.StartRepository();
		}
	}

	// My.Application：应用启动框架（含退出回调，见 RepositoryWrapper）。
	[HelpKeyword("My.Application")]
	internal static RepositoryWrapper CollectRepository
	{
		[DebuggerHidden]
		get
		{
			return managerWrapper.StartRepository();
		}
	}

	// My.User：当前用户身份信息（VB 模板，本工程未使用）。
	[HelpKeyword("My.User")]
	internal static User PopRepository
	{
		[DebuggerHidden]
		get
		{
			return _InfoWrapper.StartRepository();
		}
	}

	// My.Forms：窗体集合容器（Form1/Form3 的访问入口）。
	[HelpKeyword("My.Forms")]
	internal static DatabaseWrapper InterruptRepository
	{
		[DebuggerHidden]
		get
		{
			return m_ConfigurationWrapper.StartRepository();
		}
	}

	// My.WebServices：Web 服务容器（空模板）。
	[HelpKeyword("My.WebServices")]
	internal static ExpressionWrapper ResolveRepository
	{
		[DebuggerHidden]
		get
		{
			return _GlobalWrapper.StartRepository();
		}
	}

	// 静态构造：一次性初始化五个全局单例容器。
	static AnnotationWrapper()
	{
		_AccountWrapper = new IdentifierWrapper<WrapperWrapper>();
		managerWrapper = new IdentifierWrapper<RepositoryWrapper>();
		_InfoWrapper = new IdentifierWrapper<User>();
		m_ConfigurationWrapper = new IdentifierWrapper<DatabaseWrapper>();
		_GlobalWrapper = new IdentifierWrapper<ExpressionWrapper>();
	}
}

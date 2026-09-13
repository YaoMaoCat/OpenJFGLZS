// =============================================================================
// Visitor.cs —— przs.exe 的 “My” 宿主模块（VB.NET MyTemplate 生成的容器）
//
// 把所有 VB 对象模型聚合到一处：My.Computer（CancelCandidate->Decorator）、
// My.Application（PopCandidate->Candidate）、My.User（DeleteCandidate->User）、
// My.Forms（PublishCandidate->Request，持有 5 个窗体单例）、My.WebServices
// （ViewCandidate->Order）。业务代码通过 Visitor.* 访问这些对象。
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

namespace przs.Internal;

/// <summary>
/// “My” 宿主类（混淆命名 Visitor 恒久注释：聚合 My.Application / My.Forms /
/// My.Computer / My.User / My.WebServices 的共享单例容器）。
/// </summary>
[GeneratedCode("MyTemplate", "11.0.0.0")]
[HideModuleName]
[StandardModule]
internal sealed class Visitor
{
	/// <summary>
	/// 子类 Request（对应 My.Forms 集合）：统一缓存并惰性创建 5 个窗体单例
	/// （bianhao / Form1 / Form2 / Form3 / Form4）。get 时若窗体已释放则重建，
	/// 保证在程序运行中总是能拿到可用窗体实例。线程局部防止递归创建窗体。
	/// </summary>
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class Request
	{
		[ThreadStatic]
		private static Hashtable token;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public bianhao dispatcher;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form1 m_Repository;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form2 pool;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form3 instance;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form4 _Importer;

		/// <summary>机器编号窗体单例（桌面右上角显示电脑编号）。</summary>
		public bianhao bianhao
		{
			get
			{
				// 若为空或已释放则重建。
				dispatcher = RemoveCandidate(dispatcher);
				return dispatcher;
			}
			set
			{
				// 仅允许置为 null（释放），不允许直接换新实例。
				if (value != dispatcher)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					ResolveCandidate(ref dispatcher);
				}
			}
		}

		/// <summary>主设置/监控窗体单例。</summary>
		public Form1 Form1
		{
			get
			{
				m_Repository = RemoveCandidate(m_Repository);
				return m_Repository;
			}
			set
			{
				if (value != m_Repository)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					ResolveCandidate(ref m_Repository);
				}
			}
		}

		/// <summary>警示/密码验证窗体单例（模块拦截提示等）。</summary>
		public Form2 Form2
		{
			get
			{
				pool = RemoveCandidate(pool);
				return pool;
			}
			set
			{
				if (value != pool)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					ResolveCandidate(ref pool);
				}
			}
		}

		/// <summary>提醒窗体单例（各违规操作弹的说明框）。</summary>
		public Form3 Form3
		{
			get
			{
				instance = RemoveCandidate(instance);
				return instance;
			}
			set
			{
				if (value != instance)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					ResolveCandidate(ref instance);
				}
			}
		}

		/// <summary>锁屏提示窗体单例。</summary>
		public Form4 Form4
		{
			get
			{
				_Importer = RemoveCandidate(_Importer);
				return _Importer;
			}
			set
			{
				if (value != _Importer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					ResolveCandidate(ref _Importer);
				}
			}
		}

		/// <summary>
		/// 惰性创建/复用线程局部窗体的辅助：若实例为空或已释放则重建 T。
		/// 用 token 表防止在同一线程上递归创建同类窗体。
		/// </summary>
		[DebuggerHidden]
		private static T RemoveCandidate<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || Instance.IsDisposed)
			{
				if (token == null)
				{
					token = new Hashtable();
				}
				else if (token.ContainsKey(typeof(T)))
				{
					throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
				}
				token.Add(typeof(T), null);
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
					token.Remove(typeof(T));
				}
			}
			return Instance;
		}

		/// <summary>释放并置空窗体引用（配合属性 setter 的"仅可置空"约束）。</summary>
		[DebuggerHidden]
		private void ResolveCandidate<T>(ref T gparam_0) where T : Form
		{
			gparam_0.Dispose();
			gparam_0 = null;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public Request()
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
		internal Type CallCandidate()
		{
			return typeof(Request);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	/// <summary>
	/// 子类 Order（对应 My.WebServices 集合，VB 模板的空容器）。
	/// 本工程未使用 Web 服务代理，仅保留模板骨架。
	/// </summary>
	[EditorBrowsable(EditorBrowsableState.Never)]
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	internal sealed class Order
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

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		internal Type StopCandidate()
		{
			return typeof(Order);
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		[DebuggerHidden]
		private static T InitCandidate<T>(T instance) where T : new()
		{
			if (instance != null)
			{
				return instance;
			}
			return new T();
		}

		[DebuggerHidden]
		private void RunCandidate<T>(ref T gparam_0)
		{
			gparam_0 = default(T);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public Order()
		{
		}
	}

	/// <summary>
	/// 泛型单例容器（混淆命名 Code 恒久注释：线程局部的一次性惰性实例缓存）。
	/// 用于托管 My 各单例（Decorator/Candidate/User/Request/Order）。
	/// </summary>
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class Code<T> where T : new()
	{
		[ThreadStatic]
		[CompilerGenerated]
		private static T mapper;

		/// <summary>线程局部惰性获取单例：首次调用才 new T()。</summary>
		[SpecialName]
		[DebuggerHidden]
		internal T DefineCandidate()
		{
			if (mapper == null)
			{
				mapper = new T();
			}
			return mapper;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public Code()
		{
		}
	}

	private static readonly Code<Decorator> @ref;

	private static readonly Code<Candidate> m_Expression;

	private static readonly Code<User> method;

	private static Code<Request> item;

	private static readonly Code<Order> exception;

	/// <summary>My.Computer 单例（Decorator，包装 VB Computer）。</summary>
	[HelpKeyword("My.Computer")]
	internal static Decorator CancelCandidate
	{
		[DebuggerHidden]
		get
		{
			return @ref.DefineCandidate();
		}
	}

	/// <summary>My.Application 单例（Candidate，应用启动/生命周期）。</summary>
	[HelpKeyword("My.Application")]
	internal static Candidate PopCandidate
	{
		[DebuggerHidden]
		get
		{
			return m_Expression.DefineCandidate();
		}
	}

	/// <summary>My.User 单例（标准 User 模板，本工程未使用）。</summary>
	[HelpKeyword("My.User")]
	internal static User DeleteCandidate
	{
		[DebuggerHidden]
		get
		{
			return method.DefineCandidate();
		}
	}

	/// <summary>My.Forms 单例（Request，所有窗体的统一缓存容器）。</summary>
	[HelpKeyword("My.Forms")]
	internal static Request PublishCandidate
	{
		[DebuggerHidden]
		get
		{
			return item.DefineCandidate();
		}
	}

	/// <summary>My.WebServices 单例（Order，空容器模板）。</summary>
	[HelpKeyword("My.WebServices")]
	internal static Order ViewCandidate
	{
		[DebuggerHidden]
		get
		{
			return exception.DefineCandidate();
		}
	}

	/// <summary>静态构造：为各 My 单例创建对应的 Code 容器。</summary>
	static Visitor()
	{
		@ref = new Code<Decorator>();
		m_Expression = new Code<Candidate>();
		method = new Code<User>();
		item = new Code<Request>();
		exception = new Code<Order>();
	}
}

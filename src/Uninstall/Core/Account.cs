// =============================================================================
// Account.cs —— 卸载程序的“My 宿主”模板（VB 自动生成）
//
// VB.NET 编译器为工程生成的 My 根对象容器：集中管理 My.Application /
// My.Computer / My.User / My.Forms / My.WebServices 等强类型引用。
// 本工程由反混淆保留大量 Issuer/Visitor 混淆词缀命名，切勿改名。
// 卸载流程主要借助 InvokeVisitor（My.Forms）访问 Form1/Form2。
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

namespace uninstall.Internal;

/// <summary>
/// My 根对象容器（[StandardModule]）：提供 My.Application / My.Computer 等入口。
/// </summary>
[StandardModule]
[GeneratedCode("MyTemplate", "11.0.0.0")]
[HideModuleName]
internal sealed class Account
{
	/// <summary>
	/// My.Forms 容器：懒加载并缓存本程序的 Form1（卸载入口）与 Form2（卸载密码窗体）。
	/// </summary>
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class RecordIssuer
	{
		// 线程本地表：防止同一线程内递归创建窗体（Form 构造期间再次 new 会抛异常）。
		[ThreadStatic]
		private static Hashtable m_EventIssuer;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form1 m_ParserIssuer;

		[EditorBrowsable(EditorBrowsableState.Never)]
		public Form2 m_TemplateIssuer;

		/// <summary>返回卸载入口窗体 Form1（不存在时自动创建）。</summary>
		public Form1 Form1
		{
			get
			{
				m_ParserIssuer = ExcludeVisitor(m_ParserIssuer);
				return m_ParserIssuer;
			}
			set
			{
				if (value != m_ParserIssuer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					InitVisitor(ref m_ParserIssuer);
				}
			}
		}

		/// <summary>返回卸载密码窗体 Form2（不存在时自动创建）。</summary>
		public Form2 Form2
		{
			get
			{
				m_TemplateIssuer = ExcludeVisitor(m_TemplateIssuer);
				return m_TemplateIssuer;
			}
			set
			{
				if (value != m_TemplateIssuer)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					InitVisitor(ref m_TemplateIssuer);
				}
			}
		}

		/// <summary>
		/// 经典 My.Forms 懒加载器：若窗体为 null 或已释放则 new 一个并缓存；
		/// 若当前线程已在创建同一类型（m_EventIssuer 含键）则视为递归创建而报错。
		/// </summary>
		[DebuggerHidden]
		private static T ExcludeVisitor<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || Instance.IsDisposed)
			{
				if (m_EventIssuer == null)
				{
					m_EventIssuer = new Hashtable();
				}
				else if (m_EventIssuer.ContainsKey(typeof(T)))
				{
					throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
				}
				m_EventIssuer.Add(typeof(T), null);
				TargetInvocationException ex = default(TargetInvocationException);
				try
				{
					return new T();
				}
				catch (TargetInvocationException obj) when (obj.InnerException != null)
				{
					// 保留触发者上下文信息，向上抛出。 
					throw new InvalidOperationException(Utils.GetResourceString("WinForms_SeeInnerException", obj.InnerException.Message), obj.InnerException);
				}
				finally
				{
					// 无论成败都移除递归标记，允许后续再次创建。
					m_EventIssuer.Remove(typeof(T));
				}
			}
			return Instance;
		}

		/// <summary>释放并置空窗体缓存（用于 setter 赋空时）。</summary>
		[DebuggerHidden]
		private void InitVisitor<T>(ref T gparam_0) where T : Form
		{
			gparam_0.Dispose();
			gparam_0 = null;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public RecordIssuer()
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
		internal Type StopVisitor()
		{
			return typeof(RecordIssuer);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	/// <summary>
	/// My.WebServices 容器（模板占位）：本工程未使用 Web 服务，仅保留结构。
	/// </summary>
	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class AdapterIssuer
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
		internal Type CheckVisitor()
		{
			return typeof(AdapterIssuer);
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		[DebuggerHidden]
		private static T ResetVisitor<T>(T instance) where T : new()
		{
			if (instance != null)
			{
				return instance;
			}
			return new T();
		}

		[DebuggerHidden]
		private void CallVisitor<T>(ref T gparam_0)
		{
			gparam_0 = default(T);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public AdapterIssuer()
		{
		}
	}

	/// <summary>
	/// 泛型懒加载缓存器：每个 My 对象对应一个实例，同一线程内只建一次（线程本地）。
	/// </summary>
	[ComVisible(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class SpecificationIssuer<T> where T : new()
	{
		[CompilerGenerated]
		[ThreadStatic]
		private static T _RulesIssuer;

		[SpecialName]
		[DebuggerHidden]
		internal T PrintVisitor()
		{
			// 线程本地惰性创建：首个访问才 new。
			if (_RulesIssuer == null)
			{
				_RulesIssuer = new T();
			}
			return _RulesIssuer;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public SpecificationIssuer()
		{
		}
	}

	// 与各“My.*”入口一一对应的缓存器实例。
	private static readonly SpecificationIssuer<Mapping> m_Composer;

	private static readonly SpecificationIssuer<Record> m_Collection;

	private static readonly SpecificationIssuer<User> _Tokenizer;

	private static SpecificationIssuer<RecordIssuer> _Tag;

	private static readonly SpecificationIssuer<AdapterIssuer> m_Getter;

	/// <summary>My.Computer：返回 My.Computer 模板（Mapping）实例。</summary>
	[HelpKeyword("My.Computer")]
	internal static Mapping MapVisitor
	{
		[DebuggerHidden]
		get
		{
			return m_Composer.PrintVisitor();
		}
	}

	/// <summary>My.Application：返回应用宿主模板（Record）实例。</summary>
	[HelpKeyword("My.Application")]
	internal static Record FindVisitor
	{
		[DebuggerHidden]
		get
		{
			return m_Collection.PrintVisitor();
		}
	}

	/// <summary>My.User：返回当前用户主体（User），本工程未实际使用。</summary>
	[HelpKeyword("My.User")]
	internal static User ConcatVisitor
	{
		[DebuggerHidden]
		get
		{
			return _Tokenizer.PrintVisitor();
		}
	}

	/// <summary>My.Forms：返回窗体容器（RecordIssuer），用于访问 Form1/Form2。</summary>
	[HelpKeyword("My.Forms")]
	internal static RecordIssuer InvokeVisitor
	{
		[DebuggerHidden]
		get
		{
			return _Tag.PrintVisitor();
		}
	}

	/// <summary>My.WebServices：返回 Web 服务容器（模板占位）。</summary>
	[HelpKeyword("My.WebServices")]
	internal static AdapterIssuer ResolveVisitor
	{
		[DebuggerHidden]
		get
		{
			return m_Getter.PrintVisitor();
		}
	}

	/// <summary>静态初始化：为各 My.* 入口创建对应的缓存器。</summary>
	static Account()
	{
		m_Composer = new SpecificationIssuer<Mapping>();
		m_Collection = new SpecificationIssuer<Record>();
		_Tokenizer = new SpecificationIssuer<User>();
		_Tag = new SpecificationIssuer<RecordIssuer>();
		m_Getter = new SpecificationIssuer<AdapterIssuer>();
	}
}

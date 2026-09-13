// =============================================================================
// IndexerGlobal.cs —— zmserv.exe 的“My.Resources”强类型资源模板
//
// VB.NET 编译时为 My.Resources 生成的强类型资源访问器模板，用于
// 延迟加载程序集内嵌资源（资源名 "zmserv.Resources"）并提供
// 当前区域（Culture）访问。本工程业务逻辑未使用，仅作模板骨架保留。
// 混淆命名 IndexerGlobal 实际角色是 My.Resources 宿主。
// =============================================================================

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace zmserv.Internal;

/// <summary>
/// My.Resources 强类型资源访问器：惰性加载 ResourceManager 并暴露当前区域。
/// 模板类，由 StronglyTypedResourceBuilder 生成。
/// </summary>
[StandardModule]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
[HideModuleName]
internal sealed class IndexerGlobal
{
	private static ResourceManager resourceMan;

	private static object resourceCulture;

	/// <summary>
	/// 程序集内嵌资源管理器实例（线程安全惰性单例）。
	/// 首次访问时按资源根名 "zmserv.Resources" 创建。
	/// </summary>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				// 按命名空间 "zmserv.Resources" 定位程序集内嵌资源
				resourceMan = new ResourceManager("zmserv.Resources", typeof(IndexerGlobal).Assembly);
			}
			return resourceMan;
		}
	}

	/// <summary>
	/// 资源区域设置（Culture）：用于按语言选择资源版本，未显式设置时为 null。
	/// </summary>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return (CultureInfo)resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}
}

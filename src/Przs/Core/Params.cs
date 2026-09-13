// =============================================================================
// Params.cs —— przs.exe 的“My.Resources”强类型资源入口（VB 自动生成模板）
//
// 由 StronglyTypedResourceBuilder 生成的模板：提供访问嵌入资源
// （Resources.resx，如图标、窗体图标等）的 ResourceManager 入口。
// 纯模板骨架，本工程资源使用见各窗体的 InitializeComponent。
// =============================================================================

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace przs.Internal;

/// <summary>
/// My.Resources 的强类型资源访问器：惰性创建并复用 ResourceManager。
/// </summary>
[HideModuleName]
[CompilerGenerated]
[StandardModule]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
internal sealed class Params
{
	private static ResourceManager resourceMan;

	private static object resourceCulture;

	/// <summary>
	/// 惰性创建的 ResourceManager，指向本程序集内置的 "Resources" 资源。
	/// </summary>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				resourceMan = new ResourceManager("Resources", typeof(Params).Assembly);
			}
			return resourceMan;
		}
	}

	/// <summary>当前资源使用的区域性（CultureInfo）。</summary>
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

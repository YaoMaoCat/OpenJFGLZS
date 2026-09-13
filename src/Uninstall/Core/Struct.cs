// =============================================================================
// Struct.cs —— 卸载程序的“My.Resources”强类型资源模板（VB 自动生成）
//
// 由 StronglyTypedResourceBuilder 生成的模板，以单例形式访问程序嵌入的
// 资源文件（ResourceManager）。本工程资源极少，此处主要是模板骨架。
// =============================================================================

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace uninstall.Internal;

/// <summary>
/// My.Resources 强类型资源容器模板：对外暴露 ResourceManager 与当前区域 Culture。
/// </summary>
[HideModuleName]
[StandardModule]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal sealed class Struct
{
	private static ResourceManager resourceMan;

	private static object resourceCulture;

	/// <summary>
	/// 全局唯一的资源管理器（惰性创建，指向 WindowsApplication1.Resources）。
	/// </summary>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			// 首次访问时创建针对程序集的 ResourceManager 实例。
			if (object.ReferenceEquals(resourceMan, null))
			{
				resourceMan = new ResourceManager("WindowsApplication1.Resources", typeof(Struct).Assembly);
			}
			return resourceMan;
		}
	}

	/// <summary>
	/// 资源查找所用的区域（Culture），可被调用方覆盖。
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

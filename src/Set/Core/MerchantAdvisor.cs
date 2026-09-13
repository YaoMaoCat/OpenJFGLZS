// =============================================================================
// MerchantAdvisor.cs —— set.exe 的“My.Resources”强类型资源访问器（VB 模板）
//
// 对应 VB 工程里 My 命名空间的 Resources 对象：以 ResourceManager 从
// 程序集内嵌资源 "WindowsApplication1.Resources" 加载资源，并持有当前
// Culture 文化信息。本工程资源较少，此模板主要承担资源懒加载骨架。
// 恒久命名说明：MerchantAdvisor 是 de4dot 为 My.Resources 宿主随机出的
// 混淆词缀，恒映射为“My.Resources”。
// =============================================================================

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1.Internal;

// My.Resources 强类型资源访问器：惰性单例式 ResourceManager。
[HideModuleName]
[CompilerGenerated]
[StandardModule]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
internal sealed class MerchantAdvisor
{
	// 全局唯一的 ResourceManager 实例（首次访问才创建）。
	private static ResourceManager resourceMan;

	// 当前资源语言文化信息（可为 null）。
	private static object resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			// 从程序集加载名为 "WindowsApplication1.Resources" 的嵌入资源。
			if (object.ReferenceEquals(resourceMan, null))
			{
				resourceMan = new ResourceManager("WindowsApplication1.Resources", typeof(MerchantAdvisor).Assembly);
			}
			return resourceMan;
		}
	}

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

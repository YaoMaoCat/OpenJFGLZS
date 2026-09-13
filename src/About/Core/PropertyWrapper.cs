// =============================================================================
// PropertyWrapper.cs —— about.exe 的"My.Resources"资源访问模板
//
// 强类型资源包装：对应 VB 生成的 My.Resources，加载程序集内嵌资源
// （WindowsApplication1.Resources），提供 ResourceManager 与 Culture 访问。
// 本工程业务未直接引用资源文件，属模板骨架。命名"PropertyWrapper"为混淆残留。
// =============================================================================

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace about.Internal;

[StandardModule]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
[HideModuleName]
[CompilerGenerated]
// 强类型资源包装宿主（对应 VB My.Resources）。
internal sealed class PropertyWrapper
{
	private static ResourceManager resourceMan;

	private static object resourceCulture;

	// 全局资源管理单例：按程序集内嵌资源"WindowsApplication1.Resources"加载。
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				resourceMan = new ResourceManager("WindowsApplication1.Resources", typeof(PropertyWrapper).Assembly);
			}
			return resourceMan;
		}
	}

	// 当前资源区域文化（缺省为系统区域，可显式设定）。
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

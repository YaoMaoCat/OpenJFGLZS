// =============================================================================
// PrototypeStub.cs —— jfglzsn.exe 的强类型资源访问器（VB 自动生成模板）
//
// 由 StronglyTypedResourceBuilder 生成的资源类模板：以惰性单例方式提供
// 程序集内置资源（Resources）的访问入口（ResourceManager / Culture）。
// 本工程较少直接取用嵌入资源，保留此模板以维持 VB 模板结构完整性。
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

[HideModuleName]
[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
[DebuggerNonUserCode]
[StandardModule]
internal sealed class PrototypeStub
{
	// 惰性初始化的 ResourceManager 单例字段。
	private static ResourceManager resourceMan;

	private static object resourceCulture;

	// 获取资源管理器（指向程序集的 Resources 资源）。
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				resourceMan = new ResourceManager("WindowsApplication1.Resources", typeof(PrototypeStub).Assembly);
			}
			return resourceMan;
		}
	}

	// 当前线程的区域文化设置（本地化资源用）。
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

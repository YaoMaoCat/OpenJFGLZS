// =============================================================================
// Mapping.cs —— 卸载程序的“My.Computer”模板（VB 自动生成）
//
// 继承 Microsoft.VisualBasic.Devices.Computer，提供 My.Computer 强类型
// 宿主能力（文件/注册表/网络等）。本工程主要借用其 Registry 属性访问本地
// 注册表（见 RepositoryIssuer.CloneVisitor），自身无额外业务。
// =============================================================================

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.VisualBasic.Devices;

namespace uninstall.Internal;

/// <summary>
/// My.Computer 强类型模板类：作为 Account.MapVisitor（"My.Computer"）的宿主。
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("MyTemplate", "11.0.0.0")]
internal class Mapping : Computer
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerHidden]
	public Mapping()
	{
	}
}

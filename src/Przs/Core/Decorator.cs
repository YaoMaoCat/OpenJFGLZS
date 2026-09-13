// =============================================================================
// Decorator.cs —— przs.exe 的“My.Computer”强类型宿主类（VB 自动生成模板）
//
// 由 MyTemplate 生成：继承 VB.NET 的 Computer 基类，供本工程以
// 强类型方式访问 My.Computer（文件系统、剪贴板、注册表等设备服务）。
// 纯模板骨架，无自定义业务逻辑。
// =============================================================================

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.VisualBasic.Devices;

namespace przs.Internal;

/// <summary>
/// My.Computer 宿主类：包装 Microsoft.VisualBasic.Devices.Computer，
/// 供 Visitor（My 宿主）的 CancelCandidate 属性返回。无附加业务逻辑。
/// </summary>
[GeneratedCode("MyTemplate", "11.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
internal class Decorator : Computer
{
	/// <summary>空构造，交由基类 Computer 完成初始化。</summary>
	[DebuggerHidden]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Decorator()
	{
	}
}

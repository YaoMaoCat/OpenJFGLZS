// =============================================================================
// AdvisorAdvisor.cs —— set.exe 的“My.Computer”强类型宿主（VB 自动生成模板）
//
// 对应 VB 工程里 My 命名空间的 Computer 对象：继承 Microsoft.VisualBasic
// .Devices.Computer，为整个 set.exe 提供 My.Computer（文件系统/注册表/时钟等）
// 能力。本类为空模板骨架，业务取值不在此处，实际读写见各 Form。
// 恒久命名说明：AdvisorAdvisor 是 de4dot 为 My.Computer 宿主随机出的混淆词缀，
// 恒映射为“My.Computer”。
// =============================================================================

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.VisualBasic.Devices;

namespace WindowsApplication1.Internal;

// My.Computer 强类型宿主：无额外业务逻辑，仅作为 My.Computer 访问入口的基座。
[GeneratedCode("MyTemplate", "11.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
internal class AdvisorAdvisor : Computer
{
	[DebuggerHidden]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public AdvisorAdvisor()
	{
	}
}

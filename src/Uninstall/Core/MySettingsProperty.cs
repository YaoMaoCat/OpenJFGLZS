// =============================================================================
// MySettingsProperty.cs —— “My.Settings”静态入口（VB 自动生成模板）
//
// 提供 My.Settings 属性的静态访问器，转发到 MySettings.Default 单例。
// 供 VB 编译器生成的代码引用，自身无业务逻辑。
// =============================================================================

using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1.My;

/// <summary>
/// My.Settings 静态访问器：统一入口指向 MySettings.Default。
/// </summary>
[StandardModule]
[CompilerGenerated]
[DebuggerNonUserCode]
[HideModuleName]
internal sealed class MySettingsProperty
{
	[HelpKeyword("My.Settings")]
	internal static MySettings Settings => MySettings.Default;
}

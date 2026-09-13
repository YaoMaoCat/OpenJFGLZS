// =============================================================================
// MySettingsProperty.cs —— zmserv.exe 的 My.Settings 属性访问器模板
//
// VB.NET 编译器生成的 My.Settings 语法桥接模板块：把 My.Settings
// 语法映射到 MySettings.Default 单例。本工程业务逻辑未使用，
// 仅作模板骨架保留。
// =============================================================================

using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace zmserv.My;

/// <summary>
/// My.Settings 语法访问器（模板类）：将 My.Settings 映射到 MySettings 单例。
/// </summary>
[CompilerGenerated]
[HideModuleName]
[StandardModule]
[DebuggerNonUserCode]
internal sealed class MySettingsProperty
{
	/// <summary>返回全局 MySettings 单例。</summary>
	[HelpKeyword("My.Settings")]
	internal static MySettings Settings => MySettings.Default;
}

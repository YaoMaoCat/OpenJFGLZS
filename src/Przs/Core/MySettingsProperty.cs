// =============================================================================
// MySettingsProperty.cs —— przs.exe 的“My.Settings”访问器入口（VB 模板）
//
// VB.NET 生成的模板模块：把 My.Settings 简化成一个静态 Settings 属性，
// 代码中通过 MySettingsProperty.Settings 拿到强类型设置实例（MySettings）。
// 纯模板骨架，无业务逻辑。
// =============================================================================

using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace My;

/// <summary>
/// My.Settings 的模块级访问器：Settings 属性返回 MySettings.Default 单例。
/// </summary>
[StandardModule]
[CompilerGenerated]
[HideModuleName]
[DebuggerNonUserCode]
internal sealed class MySettingsProperty
{
	/// <summary>返回全局唯一 MySettings 实例。</summary>
	[HelpKeyword("My.Settings")]
	internal static MySettings Settings => MySettings.Default;
}

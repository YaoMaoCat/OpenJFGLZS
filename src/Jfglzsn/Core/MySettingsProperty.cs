// =============================================================================
// MySettingsProperty.cs —— jfglzsn.exe 的“My.Settings”访问静态门面（VB 自动生成）
//
// 提供 MySettings.Default 的简化访问入口（My.Settings）。业务上本程序
// 的设置实际存于注册表，此处为模板残留，仅被 MySettings.AutoSaveSettings 引用。
// =============================================================================

using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1.My;

[CompilerGenerated]
[StandardModule]
[HideModuleName]
[DebuggerNonUserCode]
internal sealed class MySettingsProperty
{
	// 对应 VB 的 My.Settings：直接代理到 MySettings 单例。
	[HelpKeyword("My.Settings")]
	internal static MySettings Settings => MySettings.Default;
}

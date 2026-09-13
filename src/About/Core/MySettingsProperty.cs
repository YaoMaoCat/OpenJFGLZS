// =============================================================================
// MySettingsProperty.cs —— about.exe 的"My.Settings"访问桥（VB 自动生成模板）
//
// VB 的 My.Settings 入口：一行属性把 MySettings 单例暴露给业务代码使用。
// 本身无业务逻辑，仅为编译期模板骨架。
// =============================================================================

using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1.My;

[StandardModule]
[HideModuleName]
[CompilerGenerated]
[DebuggerNonUserCode]
internal sealed class MySettingsProperty
{
	// 返回全局设置实例（等同 MySettings.Default）。
	[HelpKeyword("My.Settings")]
	internal static MySettings Settings => MySettings.Default;
}

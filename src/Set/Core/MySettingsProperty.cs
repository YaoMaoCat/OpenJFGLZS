// =============================================================================
// MySettingsProperty.cs —— set.exe 的“My.Settings”访问入口（VB 自动生成）
//
// 把强类型设置容器 MySettings.Default（单例）暴露为属性 Settings，供
// My.Application/My.Forms 等在 “退出时保存设置”时引用。无业务逻辑。
// =============================================================================

using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1.My;

// My.Settings 属性宿主：外化为 MySettings 单例的只读入口。
[HideModuleName]
[DebuggerNonUserCode]
[StandardModule]
[CompilerGenerated]
internal sealed class MySettingsProperty
{
	[HelpKeyword("My.Settings")]
	internal static MySettings Settings => MySettings.Default;
}

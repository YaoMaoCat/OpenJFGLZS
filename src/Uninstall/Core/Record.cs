// =============================================================================
// Record.cs —— 卸载程序的进程入口（VB My.Application 模板）
//
// 继承 WindowsFormsApplicationBase，是 uninstall.exe 控制台/窗体启动模板：
// InstantiateVisitor 作为真正的入口装配 WinForms 应用并运行；
// 主窗体指定为 Form1（卸载流程入口窗体）。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace uninstall.Internal;

/// <summary>
/// My.Application 宿主（入口模板）：配置并运行卸载程序主循环。
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("MyTemplate", "11.0.0.0")]
internal class Record : WindowsFormsApplicationBase
{
	/// <summary>
	/// 进程真正入口：设置兼容文本渲染后，以当前应用模板运行（VB 原有 Main）。
	/// </summary>
	[MethodImpl(MethodImplOptions.NoOptimization)]
	[DebuggerHidden]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[STAThread]
	internal static void InstantiateVisitor(string[] args)
	{
		// 兼容旧版字体渲染（UseCompatibleTextRendering）。
		Application.SetCompatibleTextRenderingDefault(WindowsFormsApplicationBase.UseCompatibleTextRendering);
		// 以默认应用模板（Record）运行，单实例关闭、启用视觉样式等见构造函数。
		Account.FindVisitor.Run(args);
	}

	/// <summary>
	/// 初始化应用运行参数：非单实例、启用视觉样式、退出时保存设置、
	/// 主窗体关闭即退出程序。
	/// </summary>
	[DebuggerStepThrough]
	public Record()
		: base(AuthenticationMode.Windows)
	{
		base.IsSingleInstance = false;
		base.EnableVisualStyles = true;
		base.SaveMySettingsOnExit = true;
		base.ShutdownStyle = ShutdownMode.AfterMainFormCloses;
	}

	/// <summary>
	/// 主窗体回调：把卸载入口窗体 Form1 指定为应用主窗体。
	/// </summary>
	[DebuggerStepThrough]
	protected override void OnCreateMainForm()
	{
		base.MainForm = Account.InvokeVisitor.Form1;
	}
}

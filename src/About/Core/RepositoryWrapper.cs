// =============================================================================
// RepositoryWrapper.cs —— about.exe 的应用启动框架（VB My.Application 模板）
//
// VB 的 My.Application：继承 WindowsFormsApplicationBase 定义 WinForms 应用
// 的启动/退出行为。InsertRepository 即 Main 入口（Program.cs 委托调用），
// 随后把主窗体设为我（AnnotationWrapper）的 Form1。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace about.Internal;

[GeneratedCode("MyTemplate", "11.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
// 应用启动框架（对应 VB My.Application）。命名"RepositoryWrapper"为混淆残留。
internal class RepositoryWrapper : WindowsFormsApplicationBase
{
	// 进程入口：等价原 VB Application.Run 流程。
	// 副作用：启动应用并进入消息循环；由 Program.Main 调用。
	[MethodImpl(MethodImplOptions.NoOptimization)]
	[STAThread]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[DebuggerHidden]
	internal static void InsertRepository(string[] args)
	{
		// 兼容旧版 GDI+ 文本渲染设置（VB 模板默认行为）。
		Application.SetCompatibleTextRenderingDefault(WindowsFormsApplicationBase.UseCompatibleTextRendering);
		// 进入 WinForms 应用生命周期（由本类配置启动/退出策略）。
		AnnotationWrapper.CollectRepository.Run(args);
	}

	// 构造函数：配置应用运行策略（单实例关闭、视觉样式、退出保存设置、关闭风格）。
	[DebuggerStepThrough]
	public RepositoryWrapper()
		: base(AuthenticationMode.Windows)
	{
		base.IsSingleInstance = false;
		base.EnableVisualStyles = true;
		base.SaveMySettingsOnExit = true;
		base.ShutdownStyle = ShutdownMode.AfterMainFormCloses;
	}

	// 启动主窗体回调：把 about.exe 的主窗体设为 Form1（机器码/关于窗口）。
	[DebuggerStepThrough]
	protected override void OnCreateMainForm()
	{
		base.MainForm = AnnotationWrapper.InterruptRepository.Form1;
	}
}

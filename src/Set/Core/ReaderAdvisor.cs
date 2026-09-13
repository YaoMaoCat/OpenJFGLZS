// =============================================================================
// ReaderAdvisor.cs —— set.exe 的“My.Application”宿主（VB 自动生成，程序入口）
//
// 对应 VB 工程的 My.Application：继承 WindowsFormsApplicationBase 定义 WinForms
// 程序的主窗体（启动进度窗体 load）。StopReader 是该腕带生成的 Main 入口，
// 这里实际是被 Program.cs 委托调用的启动点。业务启动流程：显示 load 进度窗体
// （内含小助手密码校验），密码通过后再转主设置窗体 Form1。
// 恒久命名说明：ReaderAdvisor 是 de4dot 为 My.Application 宿主随机出的混淆词缀，
// 恒映射为“My.Application”。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace WindowsApplication1.Internal;

// My.Application 宿主：声明主窗体并驱动 WinForms 消息循环。
[GeneratedCode("MyTemplate", "11.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
internal class ReaderAdvisor : WindowsFormsApplicationBase
{
	// 程序入口：设置兼容文本渲染后，交给 My.Application 实例 Run 启动。
	[MethodImpl(MethodImplOptions.NoOptimization)]
	[DebuggerHidden]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[STAThread]
	internal static void StopReader(string[] args)
	{
		Application.SetCompatibleTextRenderingDefault(WindowsFormsApplicationBase.UseCompatibleTextRendering);
		BroadcasterAdvisor.ExcludeReader.Run(args);
	}

	// 构造：单实例关闭、启用视觉样式、退出自动保存、主窗体关闭即退出。
	[DebuggerStepThrough]
	public ReaderAdvisor()
		: base(AuthenticationMode.Windows)
	{
		base.IsSingleInstance = false;
		base.EnableVisualStyles = true;
		base.SaveMySettingsOnExit = true;
		base.ShutdownStyle = ShutdownMode.AfterMainFormCloses;
	}

	// 创建主窗体回调：以加载窗体 load 作为首个显示的主窗体。
	[DebuggerStepThrough]
	protected override void OnCreateMainForm()
	{
		base.MainForm = BroadcasterAdvisor.ComputeReader.load;
	}
}

// =============================================================================
// ObjectStub.cs —— jfglzsn.exe 的“My.Application”宿主（VB 自动生成）
//
// 继承 WindowsFormsApplicationBase，是 VB 生成的程序主实例（My.Application）。
// AwakeObject 为进程真正的启动入口（由 Program.Main 调用）：
// 设置兼容文本渲染后，将主窗体设置为 Form1 并运行消息循环。
// ConfigurationStub.CheckObject（My.Application）即此类的单例。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace WindowsApplication1.Internal;

[GeneratedCode("MyTemplate", "11.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
internal class ObjectStub : WindowsFormsApplicationBase
{
	/// <summary>
	/// 进程启动入口：设置 WinForms 兼容文本渲染默认值，然后以
	/// My.Application（CheckObject）启动消息循环。由 Program.Main 调用，等价
	/// 原 VB 模块的 Module1.Main。
	/// </summary>
	/// <param name="args">命令行参数（当前未使用）</param>
	[MethodImpl(MethodImplOptions.NoOptimization)]
	[DebuggerHidden]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[STAThread]
	internal static void AwakeObject(string[] args)
	{
		Application.SetCompatibleTextRenderingDefault(WindowsFormsApplicationBase.UseCompatibleTextRendering);
		ConfigurationStub.CheckObject.Run(args);
	}

	// 构造：配置单实例、视觉样式、退出保存、关闭模式等应用级选项。
	[DebuggerStepThrough]
	public ObjectStub()
		: base(AuthenticationMode.Windows)
	{
		// 允许同时多个实例（本守护程序常驻，不强制单实例）。
		base.IsSingleInstance = false;
		// 启用 XP/现代视觉样式。
		base.EnableVisualStyles = true;
		// 退出时自动保存 My.Settings。
		base.SaveMySettingsOnExit = true;
		// 主窗体关闭即结束进程。
		base.ShutdownStyle = ShutdownMode.AfterMainFormCloses;
	}

	// 指定主窗体：监控主界面 Form1（托盘隐藏）。
	[DebuggerStepThrough]
	protected override void OnCreateMainForm()
	{
		base.MainForm = ConfigurationStub.CalcObject.Form1;
	}
}

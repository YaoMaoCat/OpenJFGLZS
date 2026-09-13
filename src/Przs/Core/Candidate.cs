// =============================================================================
// Candidate.cs —— przs.exe 的 VB.NET 应用程序启动模板（等价 Module1.Main）
//
// 本文件是 VB.NET MyTemplate 生成的入口骨架：CreateCandidate 是实际 Main，
// 负责初始化 WinForms 渲染后把执行权交给 Visitor（My.Application 单例），
// 最终打开主窗体 Form1（设置/监控主界面）。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace przs.Internal;

/// <summary>
/// VB.NET 应用程序基类的本工程子类，对应 My.Application 对象。
/// 通过 MyTemplate 自动生成，管理窗体生命周期和退出设置保存。
/// </summary>
[GeneratedCode("MyTemplate", "11.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
internal class Candidate : WindowsFormsApplicationBase
{
	/// <summary>
	/// 程序入口点（等价 VB 的 Sub Main）。
	/// 设置文本渲染兼容性后，委托给 Visitor.PopCandidate.Run 启动应用。
	/// </summary>
	[MethodImpl(MethodImplOptions.NoOptimization)]
	[DebuggerHidden]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[STAThread]
	internal static void CreateCandidate(string[] args)
	{
		Application.SetCompatibleTextRenderingDefault(WindowsFormsApplicationBase.UseCompatibleTextRendering);
		// Visitor.PopCandidate 即 My.Application 单例，Run 进入消息循环。
		Visitor.PopCandidate.Run(args);
	}

	/// <summary>
	/// 构造函数：配置应用程序行为。
	/// </summary>
	[DebuggerStepThrough]
	public Candidate()
		: base(AuthenticationMode.Windows)
	{
		base.IsSingleInstance = false;          // 允许多实例（学生端不强制单例）
		base.EnableVisualStyles = true;         // 启用 XP 视觉样式
		base.SaveMySettingsOnExit = true;       // 退出时自动保存 My.Settings
		base.ShutdownStyle = ShutdownMode.AfterMainFormCloses; // 主窗体关闭即退出进程
	}

	/// <summary>
	/// 框架回调：指定主窗体为 Form1（设置与监控主界面）。
	/// </summary>
	[DebuggerStepThrough]
	protected override void OnCreateMainForm()
	{
		base.MainForm = Visitor.PublishCandidate.Form1;
	}
}

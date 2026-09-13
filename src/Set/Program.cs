// =============================================================================
// Program.cs —— set.exe（管理员设置中心）的进程入口
//
// VB.NET 编译时生成的 Main 在反编译中丢失，这里补一个等价入口：
// 直接调用原程序的主启动模板 Internal.ReaderAdvisor.StopReader
// （对应 VB 的 Application.Run 流程：先显示 load 加载进度窗体，再进入主界面）。
// =============================================================================

using System;

namespace WindowsApplication1
{
	internal static class Program
	{
		// [STAThread]：WinForms 必需的单线程单元模型，保证 COM/剪贴板/控件线程安全。
		[STAThread]
		private static void Main(string[] args)
		{
			// 委托给 My.Application 启动模板（等价原 VB 生成的 Main）。
			Internal.ReaderAdvisor.StopReader(args);
		}
	}
}

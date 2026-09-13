// =============================================================================
// Program.cs —— about.exe（管理控制台小窗）的进程入口
//
// VB.NET 编译时生成的 Main 在反编译中丢失，这里补一个等价入口：
// 直接调用原程序的主启动模板 about.Internal.RepositoryWrapper.InsertRepository
// （对应 VB 的 Application.Run 流程：设置主窗体为 Form1 后进入消息循环）。
// =============================================================================

using System;

namespace about
{
	internal static class Program
	{
		// [STAThread]：WinForms 必需的单线程单元模型，保证 COM/剪贴板/控件线程安全。
		[STAThread]
		private static void Main(string[] args)
		{
			// 委托给 My.Application 启动模板（等价原 VB 生成的 Main）。
			about.Internal.RepositoryWrapper.InsertRepository(args);
		}
	}
}

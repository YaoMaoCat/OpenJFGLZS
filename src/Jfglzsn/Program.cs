// =============================================================================
// Program.cs —— jfglzsn.exe（机房监控主程序）的进程入口
//
// VB.NET 编译时生成的 Main 在反编译中丢失，这里补一个等价入口：
// 直接调用原程序的主启动模板 Internal.ObjectStub.AwakeObject
// （对应 VB 的 Application.Run(启动窗体) 流程，见 ObjectStub 类注释）。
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
			// 委托给原程序主模板启动（等价原 VB 生成的 Module1.Main）。
			Internal.ObjectStub.AwakeObject(args);
		}
	}
}
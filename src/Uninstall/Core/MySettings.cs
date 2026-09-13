// =============================================================================
// MySettings.cs —— 卸载程序的“My.Settings”强类型设置容器（VB 自动生成模板）
//
// 由 SettingsSingleFileGenerator 生成的模板：以单例形式提供
// uninstall.exe 的完整设置集合（Default），并在程序退出时自动落盘保存。
// 本工程未使用独立配置文件，设置均存在于内存/注册表中，故此处主要是
// 模板骨架，业务取值见各 Form 与 RepositoryIssuer 对注册表的读写。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;
using uninstall.Internal;

namespace WindowsApplication1.My;

/// <summary>
/// My.Settings 单例包装：惰性创建全局唯一设置实例，退出时自动保存。
/// </summary>
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.10.0.0")]
[CompilerGenerated]
[EditorBrowsable(EditorBrowsableState.Advanced)]
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance;

	private static bool addedHandler;

	private static object addedHandlerLockObject;

	/// <summary>全局唯一设置实例（线程安全惰性单例）。</summary>
	public static MySettings Default
	{
		get
		{
			// 首次访问时把“退出自动保存”事件挂到宿主（VB My.Application）上，
			// 用锁保证只挂一次。
			if (!addedHandler)
			{
				object obj = addedHandlerLockObject;
				// VB 的 SyncLock 检查是否值类型（防误用）。
				ObjectFlowControl.CheckForSyncLockOnValueType(obj);
				bool lockTaken = false;
				try
				{
					Monitor.Enter(obj, ref lockTaken);
					if (!addedHandler)
					{
						// My.Application.Shutdown 时自动调用 AutoSaveSettings 保存设置。
						Account.FindVisitor.Shutdown += AutoSaveSettings;
						addedHandler = true;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
			return defaultInstance;
		}
	}

	// 静态构造：初始化线程安全的单例实例与设置变更锁对象。
	static MySettings()
	{
		// SettingsBase.Synchronized 返回线程安全的包装实例。
		defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());
		addedHandlerLockObject = RuntimeHelpers.GetObjectValue(new object());
	}

	/// <summary>应用退出回调：若 My.Application 配置了“退出时保存”，则写入设置文件。</summary>
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	private static void AutoSaveSettings(object sender, EventArgs e)
	{
		if (Account.FindVisitor.SaveMySettingsOnExit)
		{
			MySettingsProperty.Settings.Save();
		}
	}
}

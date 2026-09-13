// =============================================================================
// MySettings.cs —— about.exe 的"My.Settings"强类型设置容器（VB 自动生成模板）
//
// 由 SettingsSingleFileGenerator 生成：以单例形式提供 about.exe 的设置集合，
// 并在应用退出时自动保存。本工程未使用配置文件，全部设置存于内存/注册表，
// 此处仅为模板骨架，业务逻辑见 ModelWrapper.cs 与各 Form。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;
using about.Internal;

namespace WindowsApplication1.My;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.10.0.0")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
// 设置单例容器（仅模板，无实际设置项）。
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance;

	private static bool addedHandler;

	private static object addedHandlerLockObject;

	// 全局唯一设置实例（线程安全惰性单例）。
	public static MySettings Default
	{
		get
		{
			// 首次访问时把"退出自动保存"事件挂到宿主（VB My.Application）上，只挂一次。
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
						// 应用 Shutdown 时自动调用 AutoSaveSettings 保存设置。
						AnnotationWrapper.CollectRepository.Shutdown += AutoSaveSettings;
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

	// 应用退出回调：若 My.Application 配置了"退出时保存"，则写入设置文件（本工程无写盘项）。
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	private static void AutoSaveSettings(object sender, EventArgs e)
	{
		if (AnnotationWrapper.CollectRepository.SaveMySettingsOnExit)
		{
			MySettingsProperty.Settings.Save();
		}
	}
}

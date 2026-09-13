// =============================================================================
// MySettings.cs —— jfglzsn.exe 的“My.Settings”强类型设置容器（VB 自动生成模板）
//
// 与 set.exe 中同名文件几乎一致的 SettingsSingleFileGenerator 生成模板：
// 以单例（Default）形式承载程序的设置集合，并在程序退出时自动落盘保存。
// 本工程设置实际存在于注册表 HKCU\Software\jfglzs（见主窗体 Form1 对
// ComposerStub.ManageObject 的调用），此处仅提供模板骨架。区别在于宿主为
// ConfigurationStub.CheckObject（My.Application），而非 set 里的 BroadcasterAdvisor。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.Internal;

namespace WindowsApplication1.My;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.10.0.0")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
internal sealed class MySettings : ApplicationSettingsBase
{
	// 线程安全惰性单例的实例字段。
	private static MySettings defaultInstance;

	private static bool addedHandler;

	private static object addedHandlerLockObject;

	/// <summary>全局唯一设置实例（线程安全惰性单例）。</summary>
	public static MySettings Default
	{
		get
		{
			// 首次访问时把“退出自动保存”事件挂到宿主（My.Application）上，用锁保证只挂一次。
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
						ConfigurationStub.CheckObject.Shutdown += AutoSaveSettings;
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
		if (ConfigurationStub.CheckObject.SaveMySettingsOnExit)
		{
			MySettingsProperty.Settings.Save();
		}
	}
}

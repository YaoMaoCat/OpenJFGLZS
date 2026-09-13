// =============================================================================
// MySettings.cs —— przs.exe 的“My.Settings”强类型设置容器（VB 自动生成模板）
//
// 由 SettingsSingleFileGenerator 生成的模板：以单例形式提供本工程设置集合
// （Default），并在应用退出时自动落盘保存。本工程未使用独立配置文件，
// 实际配置全部写在注册表 HKCU\Software\jfglzs 中（见 Val.cs / Form1.cs），
// 故这里仅是模板骨架。
// =============================================================================

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;
using przs.Internal;

namespace My;

/// <summary>全局唯一设置实例（线程安全惰性单例）。</summary>
[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.10.0.0")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance;

	private static bool addedHandler;

	private static object addedHandlerLockObject;

	/// <summary>获取 MySettings 单例；首次访问时挂接“退出自动保存”回调。</summary>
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
						Visitor.PopCandidate.Shutdown += AutoSaveSettings;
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

	/// <summary>
	/// 静态构造：SettingsBase.Synchronized 返回线程安全的包装实例。
	/// </summary>
	static MySettings()
	{
		defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());
		addedHandlerLockObject = RuntimeHelpers.GetObjectValue(new object());
	}

	/// <summary>
	/// 应用退出回调：若 My.Application 配置了“退出时保存”，则写入设置文件。
	/// </summary>
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[DebuggerNonUserCode]
	private static void AutoSaveSettings(object sender, EventArgs e)
	{
		if (Visitor.PopCandidate.SaveMySettingsOnExit)
		{
			MySettingsProperty.Settings.Save();
		}
	}
}

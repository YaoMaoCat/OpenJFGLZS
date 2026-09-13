// =============================================================================
// MySettings.cs —— zmserv.exe 的“My.Settings”强类型设置容器（VB 自动生成模板）
//
// 由 SettingsSingleFileGenerator 生成的模板，以单例形式提供 zmserv 的
// 设置集合（Default）。本工程不使用独立配置文件（配置均在内核级逻辑中），
// 故此模板仅作骨架保留，业务取值与其它组件无关。
// =============================================================================

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace zmserv.My;

/// <summary>
/// My.Settings 强类型设置容器（模板类），Default 为线程安全惰性单例。
/// </summary>
[EditorBrowsable(EditorBrowsableState.Advanced)]
[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.10.0.0")]
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance;

	/// <summary>全局唯一设置实例。</summary>
	public static MySettings Default => defaultInstance;

	/// <summary>静态构造：以线程安全包装方式初始化单例。</summary>
	static MySettings()
	{
		// SettingsBase.Synchronized 返回线程安全的包装实例
		defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());
	}
}

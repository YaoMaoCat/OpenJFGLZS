// =============================================================================
// RepositoryIssuer.cs —— 卸载核心业务（uninstall.exe 的“大脑”）
//
// 负责整套卸载动作：读取/删除注册表项（HKCU\Software\jfglzs 及其各开关、
// HKCU\Software\n 卸载密码、Run 自启项、usbstor 服务、系统加固项等）、
// 停止并删除 zmserv 服务、杀进程（jfglzsn/przs/zmserv/随机名副本/explorer）、
// 还原 hosts 与系统策略、删除 C:\windows\jf 及 C:\Program Files (x86)\<随机>
// 下的自装文件、执行 huifu.reg 还原、最后重启资源管理器。字段与方法名带
// Issuer/Visitor 混淆词缀（逆向还原产物），切勿改名。
// =============================================================================

using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace uninstall.Internal;

/// <summary>
/// 卸载核心业务单例模块：[StandardModule] 静态封装全部卸载动作与注册表工具；
/// 其中 PatchVisitor 提供统一密码哈希算法 SHA256(pwd+"bfdshgs")。
/// </summary>
[StandardModule]
internal sealed class RepositoryIssuer
{
	// 静态路径缓存：%SystemRoot%\System32\drivers\etc\hosts（线上黑名单被写入处）。
	private static string _AttributeIssuer;

	// 静态路径缓存：hosts 的备份文件 hosts-bak（卸载时用于还原 hosts）。
	private static string exporterIssuer;

	// 静态路径缓存：主程序安装目录 C:\windows\jf。
	private static string _ErrorIssuer;

	// 公有静态字段：随机名副本的进程名（由 Form1.Load 依据日期派生）。
	public static string _QueueIssuer;

	// 公有静态字段：随机名副本的可执行文件名（<随机名>.exe）。
	public static string _RegIssuer;

	// 公有静态字段：随机名副本的安装目录（C:\Program Files (x86)\<中段4字符>）。
	public static string _MapIssuer;

	// 以下常量为 VB 标准模块编译残留（反混淆遗留），本工程未使用。
	private const int m_FacadeIssuer = 1;

	private const int _StubIssuer = -268435456;

	private const int decoratorIssuer = 32771;

	private const int m_UtilsIssuer = 2;

	/// <summary>静态初始化：固化 hosts / hosts-bak / C:\windows\jf 三个关键路径。</summary>
	static RepositoryIssuer()
	{
		// hosts 文件路径（%SystemRoot%\System32\drivers\etc\hosts）。
		_AttributeIssuer = Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\drivers\\etc\\hosts";
		// hosts 备份路径（卸载时把该备份覆盖回 hosts 完成还原）。
		exporterIssuer = Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\drivers\\etc\\hosts-bak";
		// 主程序安装目录 C:\windows\jf（存放 jfglzsn.dat/przs.dat/zmserv.dat）。
		_ErrorIssuer = "C:\\windows\\jf";
	}

	/// <summary>
	/// 整套卸载主流程（由 Form1 无密码时直接调用，或 Form2 密码校验通过后调用）：
	/// 1) 查杀随机名副本、jfglzsn、zmserv 进程；2) 删除 C:\windows\jf 下各 .dat 与
	/// obj 安装目录下的 exe/wav；3) 恢复被 set 加固的系统策略（禁用 cmd/注册表/运行、
	/// usbstor 启动、锁屏、IE 加固、浏览器下载策略等）；4) 删除注册表值（Run 项、
	/// 卸载密码 HKCU\Software\n、dtmm/czmm、jfglzs 策略键、IFEO 劫持项、Chrome/Edge
	/// 策略键）；5) 停止并删除 zmserv 服务、还原 hosts；6) 执行 obj\huifu.reg 还原；
	/// 7) 第二轮清文件与杀 explorer 后重启资源管理器。
	/// 副作用：杀多个进程、删服务、删目录与文件、删注册表、改系统策略。
	/// </summary>
	public static void CloneVisitor()
	{
		// 原方法带 On Error Resume Next：任一语句失败即跳过该语句继续执行。
		// 卸载各步骤相互独立（第二轮清理时文件首轮已删、IFEO 键可能本就不存在），
		// 故所有可失败语句统一经 RunQuietly 逐语句容错，保证后续步骤不被中断。
		// 第一步：取出 64 位 (HKLM\SOFTWARE\...) 与 32 位 (WOW6432NODE\...)
		// Run 自启项中 "prozs" 的隐藏副本路径（两个候选 hive）。
		object objectValue = RuntimeHelpers.GetObjectValue(AwakeVisitor(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", ""));
		if (Operators.ConditionalCompareObjectEqual(objectValue, "", TextCompare: false))
		{
			// 64 位 hive 为空时，改从 WOW6432NODE hive 读取。
			objectValue = RuntimeHelpers.GetObjectValue(AwakeVisitor(Registry.LocalMachine, "SOFTWARE\\WOW6432NODE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", ""));
		}
		// 剥离路径末 9 个字符（文件名+引号之类），得到副本安装目录 obj；
		// 路径异常为空时跳过（后续对 obj 的操作会自然失败并被吞掉）。
		string obj = (Strings.Len(objectValue) > 9) ? Strings.Mid(Conversions.ToString(objectValue), 1, Strings.Len(objectValue) - 9) : "";
		// 待清理的进程集：zmserv 守护服务、随机名副本（_QueueIssuer 由 Form1 派生）、机房主程序。
		string processName = "zmserv";
		string processName2 = Conversions.ToString(_QueueIssuer);
		string processName3 = "jfglzsn";
		// 轮询查杀随机名副本与 jfglzsn，直到两者都不存在。
		Process[] processesByName;
		Process[] processesByName2;
		do
		{
			processesByName = Process.GetProcessesByName(processName2);
			if (processesByName.Length != 0)
			{
				processesByName[0].Kill();
			}
			processesByName2 = Process.GetProcessesByName(processName3);
			if (processesByName2.Length != 0)
			{
				processesByName2[0].Kill();
			}
		}
		while (processesByName.Length != 0 || processesByName2.Length != 0);
		// 第二步：解除 C:\windows\jf 下各驻留文件与目录的隐藏/只读属性后整目录删除。
		RunQuietly(() => File.SetAttributes(_ErrorIssuer + "\\jfglzsn.dat", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(_ErrorIssuer + "\\przs.dat", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(_ErrorIssuer + "\\zmserv.dat", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(_ErrorIssuer, FileAttributes.Normal));
		// 删除 C:\windows\jf\jfglzsn.dat / przs.dat / zmserv.dat 后整目录删除。
		RunQuietly(() => File.Delete(_ErrorIssuer + "\\jfglzsn.dat"));
		RunQuietly(() => File.Delete(_ErrorIssuer + "\\przs.dat"));
		RunQuietly(() => File.Delete(_ErrorIssuer + "\\zmserv.dat"));
		RunQuietly(() => Directory.Delete(_ErrorIssuer));
		// 解除 obj（Run"prozs"副本目录）下各文件隐藏/只读属性。
		RunQuietly(() => File.SetAttributes(obj + "\\jfglzsn.exe", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(obj + "\\zmserv.exe", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(obj + "\\przs.exe", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(obj + "\\yl.wav", FileAttributes.Normal));
		// 删除副本目录下的 jfglzsn.exe / zmserv.exe / przs.exe / yl.wav（提示音效）。
		RunQuietly(() => File.Delete(obj + "\\jfglzsn.exe"));
		RunQuietly(() => File.Delete(obj + "\\zmserv.exe"));
		RunQuietly(() => File.Delete(obj + "\\przs.exe"));
		RunQuietly(() => File.Delete(obj + "\\yl.wav"));
		// 第三步：撤销 set 的系统加固策略（禁用 cmd / 注册表 / 开始菜单“运行”）。
		// DisableCMD=0：恢复允许运行 cmd。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Windows\\System", "DisableCMD", 0, RegistryValueKind.DWord));
		// DisableRegistryTools=0：恢复允许使用注册表编辑器。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "DisableRegistryTools", 0, RegistryValueKind.DWord));
		// NoRun=0：恢复开始菜单“运行”入口。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer", "NoRun", 0, RegistryValueKind.DWord));
		// 读取“电子教室”开关 dzjs（值内嵌了 SpecialSet.exe 所在目录），
		// 剥离末 16 字符得到目录前缀；读取失败/过短时跳过后续放开操作。
		string text = Conversions.ToString(AwakeVisitor(Registry.CurrentUser, "Software\\jfglzs", "dzjs", ""));
		string text3 = (Strings.Len(text) > 16) ? Strings.Mid(text, 1, Strings.Len(text) - 16) : "";
		// 解除 SpecialSet.exe 文件隐藏属性（后续不再删除，仅放开）。
		RunQuietly(() => File.SetAttributes(text3 + "\\SpecialSet.exe", FileAttributes.Normal));
		// 第四步：停止并删除 zmserv 守护服务：先 net stop，等 3 秒，
		// 再按进程名兜底查杀残留 zmserv 进程。
		RunQuietly(() => Interaction.Shell("net stop zmserv", AppWinStyle.Hide, Wait: true));
		RunQuietly(() => Thread.Sleep(3000));
		RunQuietly(delegate
		{
			Process[] array = Process.GetProcessesByName(processName);
			if (array.Length != 0)
			{
				array[0].Kill();
			}
		});
		// 删除 Run 自启项 prozs / jfglzsn（64 位与 WOW6432NODE 两个 hive）。
		RunQuietly(() => LogoutVisitor(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs"));
		RunQuietly(() => LogoutVisitor(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "jfglzsn"));
		RunQuietly(() => LogoutVisitor(Registry.LocalMachine, "SOFTWARE\\WOW6432NODE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs"));
		RunQuietly(() => LogoutVisitor(Registry.LocalMachine, "SOFTWARE\\WOW6432NODE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "jfglzsn"));
		// bcdedit：恢复显示启动菜单（撤销 set 的 displaybootmenu no）。
		RunQuietly(() => Interaction.Shell("cmd /c bcdedit /set {bootmgr} displaybootmenu yes"));
		// 第五步：恢复 usbstor 服务为手动(3)（撤销禁用的 4），逐 ControlSet 清理。
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord));
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SYSTEM\\ControlSet001\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord));
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SYSTEM\\ControlSet002\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord));
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SYSTEM\\ControlSet003\\Services\\usbstor", "Start", 3, RegistryValueKind.DWord));
		// 恢复锁屏保护：DisableLockWorkstation=0。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "DisableLockWorkstation", 0, RegistryValueKind.DWord));
		// 第六步：删除卸载密码与备用口令（HKCU\Software\n / dtmm / czmm）。
		RunQuietly(() => LogoutVisitor(Registry.CurrentUser, "software", "n"));
		RunQuietly(() => LogoutVisitor(Registry.CurrentUser, "software", "dtmm"));
		RunQuietly(() => LogoutVisitor(Registry.CurrentUser, "software", "czmm"));
		// 第七步：删除整个策略主键 HKCU\Software\jfglzs
		// （dzjs/usb_jianche/games_jianche 等全部开关，键存在才删）。
		RunQuietly(() => RegisterVisitor(Account.MapVisitor.Registry.CurrentUser, "Software\\jfglzs"));
		// 第八步：撤销 IFEO（Image File Execution Options）对常用工具/游戏的
		// “调试器劫持”禁用项（set 曾用其封锁任务管理器、游戏、远程等）。
		// 以下键未必都存在（set 版本差异），逐项容错删除。
		RegistryKey registryKey = Account.MapVisitor.Registry.LocalMachine;
		string ifeo = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\";
		// 恢复 taskkill.exe（解除无法结束进程的限制）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "taskkill.exe"));
		// 恢复 ntsd.exe（调试器）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "ntsd.exe"));
		// 恢复 sidebar.exe（Windows 边栏）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "sidebar.exe"));
		// 恢复 Chess.exe（国际象棋）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "Chess.exe"));
		// 恢复 FreeCell.exe（空当接龙）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "FreeCell.exe"));
		// 恢复 Hearts.exe（红心大战）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "Hearts.exe"));
		// 恢复 Minesweeper.exe（扫雷）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "Minesweeper.exe"));
		// 恢复 PurblePlace.exe（Purble Place）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "PurblePlace.exe"));
		// 恢复 Mahjong.exe（麻将）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "Mahjong.exe"));
		// 恢复 SpiderSolitaire.exe（蜘蛛纸牌）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "SpiderSolitaire.exe"));
		// 恢复 bckgzm.exe（纸牌/背景游戏）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "bckgzm.exe"));
		// 恢复 chkrzm.exe。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "chkrzm.exe"));
		// 恢复 shvlzm.exe。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "shvlzm.exe"));
		// 恢复 Solitaire.exe（纸牌）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "Solitaire.exe"));
		// 恢复 winmine（经典扫雷）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "winmine"));
		// 再次清理 PurblePlace.exe（冗余条目）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "PurblePlace.exe"));
		// 恢复 Magnify.exe（放大镜）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "Magnify.exe"));
		// 恢复 sethc.exe（粘滞键，卸载曾封禁以防提权）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "sethc.exe"));
		// 恢复 tasklist.exe。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "tasklist.exe"));
		// 恢复 taskkill.exe（重复清理，确保放开）。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "taskkill.exe"));
		// 恢复 route.exe。
		RunQuietly(() => registryKey.DeleteSubKey(ifeo + "route.exe"));
		// 第九步：删除浏览器下载策略键（Chrome / Edge，存在才删）。
		RunQuietly(() => RegisterVisitor(Account.MapVisitor.Registry.LocalMachine, "Software\\Policies\\Google\\Chrome"));
		RunQuietly(() => RegisterVisitor(Account.MapVisitor.Registry.LocalMachine, "Software\\Policies\\Microsoft\\Edge"));
		// 第十步：用 hosts-bak 备份覆盖还原 hosts，并撤销相关策略。
		// 解除 hosts / hosts-bak / etc 目录的 read-only 属性以便覆盖。
		RunQuietly(() => File.SetAttributes(_AttributeIssuer, FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(exporterIssuer, FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes("C:\\Windows\\System32\\drivers\\etc", FileAttributes.Normal));
		// 用 hosts-bak 覆盖 hosts（还原被改写的域名拦截表）。
		RunQuietly(() => File.Copy(exporterIssuer, _AttributeIssuer, overwrite: true));
		// NoFolderOptions=0：恢复文件夹选项（显示隐藏文件可用）。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer", "NoFolderOptions", 0, RegistryValueKind.DWord));
		// CheckedValue=1：允许“显示隐藏文件”。
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\\Folder\\Hidden\\SHOWALL", "CheckedValue", 1, RegistryValueKind.DWord));
		// IE 安全区恢复：Zones\3 的 1803/2200 归零。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "1803", 0, RegistryValueKind.DWord));
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", "2200", 0, RegistryValueKind.DWord));
		// NoBrowserSaveAs=0：恢复 IE“另存为”。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "Software\\Policies\\Microsoft\\Internet Explorer\\Restrictions", "NoBrowserSaveAs", 0, RegistryValueKind.DWord));
		// 撤销 Edge 下载限制 / 另存为开关 / 开发者工具限制。
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DownloadRestrictions", 0, RegistryValueKind.DWord));
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "SaveAs", 1, RegistryValueKind.DWord));
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SOFTWARE\\Policies\\Microsoft\\Edge", "DeveloperToolsAvailability", 0, RegistryValueKind.DWord));
		// 撤销 Chrome 下载限制 / 另存为开关 / 开发者工具限制。
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DownloadRestrictions", 0, RegistryValueKind.DWord));
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "SaveAs", 1, RegistryValueKind.DWord));
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SOFTWARE\\Policies\\Google\\Chrome", "DeveloperToolsAvailability", 0, RegistryValueKind.DWord));
		// 撤销 Firefox 下载限制 / about:downloads 封锁 / 开发者工具限制。
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "DisableDownloads", 0, RegistryValueKind.DWord));
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "BlockAboutDownloads", 0, RegistryValueKind.DWord));
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SOFTWARE\\Policies\\Mozilla\\Firefox", "DeveloperToolsAvailability", 0, RegistryValueKind.DWord));
		// 第十一步：删除 zmserv 服务并执行 huifu.reg 完成注册表还原。
		// sc delete 删除 zmserv 服务（失守即关机锁）。
		RunQuietly(() => Interaction.Shell("sc delete zmserv", AppWinStyle.Hide, Wait: true));
		// 把副本目录中的 huifu.wav 复制为 huifu.reg（内嵌还原脚本）。
		RunQuietly(() => File.Copy(obj + "\\huifu.wav", obj + "\\huifu.reg", overwrite: true));
		// 静默导入 huifu.reg（恢复 set 改写的注册表）并等待导入完成。
		RunQuietly(() => Interaction.Shell("regedit.exe /s " + obj + "\\huifu.reg", AppWinStyle.Hide, Wait: true));
		RunQuietly(() => Thread.Sleep(2000));
		// 清理恢复脚本 huifu.reg 与临时 yl.reg。
		RunQuietly(() => File.SetAttributes(obj + "\\huifu.reg", FileAttributes.Normal));
		RunQuietly(() => File.Delete(obj + "\\huifu.reg"));
		RunQuietly(() => File.SetAttributes(obj + "\\yl.reg", FileAttributes.Normal));
		RunQuietly(() => File.Delete(obj + "\\yl.reg"));
		// 恢复任务栏右键菜单（NoTrayContextMenu=0）。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer", "NoTrayContextMenu", 0, RegistryValueKind.DWord));
		// ShowTaskViewButton=1：显示“任务视图”按钮。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", "ShowTaskViewButton", 1, RegistryValueKind.DWord));
		// 删除 AutoEndTasks（恢复正常结束任务行为）。
		RunQuietly(() => LogoutVisitor(Registry.CurrentUser, "Control Panel\\Desktop", "AutoEndTasks"));
		// 恢复 HungAppTimeout=3000ms / WaitToKillAppTimeout=10000ms。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "Control Panel\\Desktop", "HungAppTimeout", 3000));
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "Control Panel\\Desktop", "WaitToKillAppTimeout", 10000));
		// 删除启动延迟 StartupDelayInMSec。
		RunQuietly(() => LogoutVisitor(Registry.CurrentUser, "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Serialize", "StartupDelayInMSec"));
		// 解除 Microsoft Games 目录属性（恢复为普通目录）。
		RunQuietly(() => File.SetAttributes("C:\\Program Files\\Microsoft Games", FileAttributes.Normal));
		// DisabledComponents=0：恢复 IPv6 组件（撤销禁用）。
		RunQuietly(() => PostVisitor(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Services\\Tcpip6\\Parameters", "DisabledComponents", 0, RegistryValueKind.DWord));
		// 恢复触摸键盘显示（TipbandDesiredVisibility=1）。
		RunQuietly(() => PostVisitor(Registry.CurrentUser, "SOFTWARE\\Microsoft\\TabletTip\\1.7", "TipbandDesiredVisibility", 1, RegistryValueKind.DWord));
		// 第十二步：第二轮查杀（防止个别副本再次写入）并二次清理全部文件。
		Process[] processesByName4;
		Process[] processesByName5;
		do
		{
			processesByName4 = Process.GetProcessesByName(processName2);
			if (processesByName4.Length != 0)
			{
				processesByName4[0].Kill();
			}
			processesByName5 = Process.GetProcessesByName(processName3);
			if (processesByName5.Length != 0)
			{
				processesByName5[0].Kill();
			}
		}
		while (processesByName4.Length != 0 || processesByName5.Length != 0);
		// 再次删除 C:\windows\jf 下三个 .dat 与目录（首轮已删则静默跳过）。
		RunQuietly(() => File.SetAttributes(_ErrorIssuer + "\\jfglzsn.dat", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(_ErrorIssuer + "\\przs.dat", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(_ErrorIssuer + "\\zmserv.dat", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(_ErrorIssuer, FileAttributes.Normal));
		RunQuietly(() => File.Delete(_ErrorIssuer + "\\jfglzsn.dat"));
		RunQuietly(() => File.Delete(_ErrorIssuer + "\\przs.dat"));
		RunQuietly(() => File.Delete(_ErrorIssuer + "\\zmserv.dat"));
		RunQuietly(() => Directory.Delete(_ErrorIssuer));
		// 再次删除 obj 副本目录下的各 exe/wav（含 huifu.wav 还原脚本）。
		RunQuietly(() => File.SetAttributes(obj + "\\jfglzsn.exe", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(obj + "\\zmserv.exe", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(obj + "\\przs.exe", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(obj + "\\yl.wav", FileAttributes.Normal));
		RunQuietly(() => File.SetAttributes(obj + "\\huifu.wav", FileAttributes.Normal));
		RunQuietly(() => File.Delete(obj + "\\jfglzsn.exe"));
		RunQuietly(() => File.Delete(obj + "\\zmserv.exe"));
		RunQuietly(() => File.Delete(obj + "\\przs.exe"));
		RunQuietly(() => File.Delete(obj + "\\yl.wav"));
		RunQuietly(() => File.Delete(obj + "\\huifu.wav"));
		// 解除 C:\Windows\Microsoft.NET 目录属性（撤销文件/目录封禁）。
		RunQuietly(() => File.SetAttributes("C:\\Windows\\Microsoft.NET", FileAttributes.Normal));
		// 等待文件句柄释放。
		RunQuietly(() => Thread.Sleep(3000));
		// 结束全部 explorer 进程（刷新注册表/文件变动生效）。
		Process[] processesByName6 = Process.GetProcessesByName("explorer");
		foreach (Process process in processesByName6)
		{
			RunQuietly(process.Kill);
		}
		// 重新启动桌面资源管理器。
		RunQuietly(() => Process.Start("explorer.exe"));
	}

	// On Error Resume Next 的等价执行器：吞掉单条语句的异常继续下一步。
	// 卸载流程各步骤相互独立（文件/注册表项可能本就不存在），必须逐语句容错，
	// 不能用单个 try/catch 包整段（否则一步失败会中断后续全部步骤）。
	private static void RunQuietly(Action action)
	{
		try
		{
			action();
		}
		catch
		{
		}
	}

	// 以下为 advapi32 的 CryptoAPI 声明（Crypto 哈希例程），
	// 早期版本用 CryptoAPI 计算哈希，当前 PatchVisitor 已改用托管 SHA256。
	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool CryptAcquireContext(ref IntPtr phProv, string szContainer, string szProvider, int dwProvType, int dwFlags);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool CryptCreateHash(IntPtr hProv, int algId, IntPtr hKey, int dwFlags, ref IntPtr phHash);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool CryptHashData(IntPtr hHash, byte[] pbData, int dwDataLen, int dwFlags);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool CryptGetHashParam(IntPtr hHash, int dwParam, byte[] pbData, ref int pdwDataLen, int dwFlags);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool CryptDestroyHash(IntPtr hHash);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool CryptReleaseContext(IntPtr hProv, int dwFlags);

	/// <summary>
	/// 卸载密码哈希算法：SHA256(明文+"bfdshgs") 的十六进制小写串（UTF-8 编码），
	/// 与 set.exe（CallbackAdvisor）及 jfglzsn 的校验算法一致（见 docs/03）。
	/// </summary>
	public static string PatchVisitor(string plaintext)
	{
		// 对 "明文+盐(bfdshgs)" 做 UTF-8 编码后计算 SHA256。
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(plaintext + "bfdshgs"));
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		// 逐字节转成两位十六进制小写，组成最终哈希串。
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	/// <summary>
	/// 读取注册表值：以只读方式打开指定子键并返回值；不存在则返回默认值 defaultObject。
	/// </summary>
	public static object AwakeVisitor(RegistryKey rootKey, string subKey, string valueName, object value = null)
	{
		object result = default(object);
		try
		{
			// 打开子键并取指定值；子键不存在则返回默认值。
			using RegistryKey registryKey = rootKey.OpenSubKey(subKey);
			result = ((registryKey != null) ? registryKey.GetValue(valueName, RuntimeHelpers.GetObjectValue(value)) : value);
		}
		catch
		{
			// 原方法带 On Error Resume Next：读失败时保持 result 初始值（null）返回。
		}
		return result;
	}

	/// <summary>
	/// 写入注册表值：子键不存在则先创建再写入；失败抛“写入注册表值时发生错误”。
	/// </summary>
	public static void PostVisitor(RegistryKey rootKey, string subKey, string valueName, object value, RegistryValueKind kind = RegistryValueKind.String)
	{
		try
		{
			// 尽量以可写方式打开现有子键。
			using RegistryKey registryKey = rootKey.OpenSubKey(subKey, writable: true);
			if (registryKey != null)
			{
				registryKey.SetValue(valueName, RuntimeHelpers.GetObjectValue(value), kind);
				return;
			}
			// 子键不存在则创建后写入。
			using RegistryKey registryKey2 = rootKey.CreateSubKey(subKey);
			registryKey2.SetValue(valueName, RuntimeHelpers.GetObjectValue(value), kind);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			throw new Exception("写入注册表值时发生错误: " + ex2.Message);
		}
	}

	/// <summary>
	/// 删除注册表值：值不存在也不报错（throwOnMissingValue: false）。
	/// 副作用：删除注册表值。
	/// </summary>
	public static void LogoutVisitor(RegistryKey rootKey, string subKey, string valueName)
	{
		try
		{
			using RegistryKey registryKey = rootKey.OpenSubKey(subKey, writable: true);
			registryKey?.DeleteValue(valueName, throwOnMissingValue: false);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			throw new Exception("删除注册表值时发生错误: " + ex2.Message);
		}
	}

	/// <summary>
	/// 判断注册表子键是否存在：存在返回 true；异常时返回 false。
	/// </summary>
	public static bool NewVisitor(RegistryKey rootKey, string subKey)
	{
		bool result;
		try
		{
			// 尝试只读打开子键，非 null 即存在。
			using RegistryKey registryKey = rootKey.OpenSubKey(subKey);
			result = registryKey != null;
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	/// <summary>
	/// 确保注册表子键存在：键不存在则创建并返回 true；已存在也返回 true。
	/// </summary>
	public static bool ChangeVisitor(RegistryKey rootKey, string subKey)
	{
		try
		{
			using RegistryKey registryKey = rootKey.OpenSubKey(subKey);
			if (registryKey == null)
			{
				// 键缺失时创建它。
				using (rootKey.CreateSubKey(subKey))
				{
					return true;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			throw new Exception("确保注册表键存在操作失败: " + ex2.Message);
		}
	}

	/// <summary>
	/// 删除注册表子键：键存在则删除；不存在则忽略。
	/// 副作用：删除注册表键。
	/// </summary>
	public static void RegisterVisitor(RegistryKey rootKey, string subKey)
	{
		try
		{
			// 仅当子键真实存在时才执行删除。
			if (NewVisitor(rootKey, subKey))
			{
				rootKey.DeleteSubKey(subKey);
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			throw new Exception("删除注册表键时发生错误: " + ex2.Message);
		}
	}
}

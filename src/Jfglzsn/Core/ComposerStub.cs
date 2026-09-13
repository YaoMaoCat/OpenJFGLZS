// =============================================================================
// ComposerStub.cs —— jfglzsn.exe 的工具类（密码哈希 + 注册表增删改查）
//
// 本文件是机房监控主程序的静态工具模块，提供两套能力：
//  1) 密码校验：SHA256(明文 + "bfdshgs") 生成十六进制哈希，
//     用于验证“退出小助手”时输入的密码（与 set.exe 密码算法一致）。
//  2) 注册表工具：读/写/删除指定键下的值，是主窗体读写
//     HKCU\Software\jfglzs 策略开关、密码键 Software\n 的唯一入口。
// 命名含大量混淆残留词缀（Stub/Watcher/...），保留原样不重命名。
// =============================================================================

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace WindowsApplication1.Internal;

// 静态工具模块：全部成员为 static，通过代码行为推断业务角色。
[StandardModule]
internal sealed class ComposerStub
{
	// 守护副本进程名（m_WatcherStub / _TestsStub）：由主窗体动态生成，
	// 指向 przs.exe/自身 的随机名隐藏副本，zmserv 等进程按此名互查存活。
	public static string m_WatcherStub;

	public static string _TestsStub;

	// 是否处于“已授权退出”状态：set 成功后置 true，允许关闭本守护程序。
	public static bool _CodeStub;

	private const int _FilterStub = 1;

	private const int consumerStub = -268435456;

	private const int producerStub = 32771;

	private const int m_ProcStub = 2;

	// 黑名单中的产品名常量：出现在主窗体进程巡检名单（m_CandidateStub）中。
	public static string objectConfiguration;

	// 黑名单中的产品名常量（“易语言程序”），同理用于可疑进程特征匹配。
	public static string m_StubConfiguration;

	// 静态构造：初始化开关与两个“可疑产品名”常量（用于进程/标题特征匹配）。
	static ComposerStub()
	{
		_CodeStub = false;
		objectConfiguration = "教室终结者";
		m_StubConfiguration = "易语言程序";
	}

	// ===== 以下为 Windows 加密 API（CryptoAPI）声明，后缀 *Stub 均为混淆残留 =====
	// 此套 DllImport 在本还原工程中未再被实际调用（已用 .NET 的 SHA256 路径替代），
	// 保留以维持原始签名完整性。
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
	/// 计算密码哈希：SHA256(明文 + "bfdshgs")，十六进制小写输出。
	/// 校验“退出小助手”密码的核心算法，与 set.exe 的 CallbackAdvisor.cs:48 一致；
	/// 输入的 subKey 为管理员输入的明文密码。
	/// </summary>
	/// <param name="plaintext">明文密码</param>
	/// <returns>64 位十六进制哈希串</returns>
	public static string ResolveObject(string plaintext)
	{
		using SHA256 sHA = SHA256.Create();
		// 拼接固定盐 "bfdshgs" 后做 SHA-256（UTF-8 编码）。
		byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(plaintext + "bfdshgs"));
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			// 逐字节转小写十六进制（x2 每字节占 2 位十六进制）。
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	/// <summary>
	/// 读取注册表值：在 rootKey 的 subKey 子键下读取名为 valueName 的值，
	/// 找不到时返回默认值 value。注册表访问失败（如不存在）时返回默认值而不抛错。
	/// </summary>
	/// <param name="rootKey">根键（如 Registry.CurrentUser / LocalMachine）</param>
	/// <param name="subKey">子键路径（如 Software\jfglzs）</param>
	/// <param name="valueName">值名（如 usb_jianche / zhuye）</param>
	/// <param name="value">默认值</param>
	/// <returns>读取到的值</returns>
	public static object ManageObject(RegistryKey rootKey, string subKey, string valueName, object value = null)
	{
		object result = default(object);
		try
		{
			// 打开子键读取值；子键缺失则回退到默认值。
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
	/// 写入注册表值：在 rootKey 的 subKey 子键下写入 valueName = value；
	/// 子键不存在则先创建。写失败时抛出“写入注册表值时发生错误”的异常。
	/// 副作用：修改注册表，可能影响系统策略（如 DisableCMD、usbstor Start）。
	/// </summary>
	/// <param name="rootKey">根键</param>
	/// <param name="subKey">子键路径</param>
	/// <param name="valueName">值名</param>
	/// <param name="value">写入的值</param>
	/// <param name="kind">值类型（默认字符串 String）</param>
	public static void RunObject(RegistryKey rootKey, string subKey, string valueName, object value, RegistryValueKind kind = RegistryValueKind.String)
	{
		try
		{
			using RegistryKey registryKey = rootKey.OpenSubKey(subKey, writable: true);
			if (registryKey != null)
			{
				registryKey.SetValue(valueName, RuntimeHelpers.GetObjectValue(value), kind);
				return;
			}
			// 子键不存在：先创建再写入。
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
	/// 删除注册表值：将 rootKey\subKey 下名为 valueName 的值删除（值不存在不报错）。
	/// 副作用：修改注册表。
	/// </summary>
	public static void DestroyObject(RegistryKey rootKey, string subKey, string valueName)
	{
		try
		{
			using RegistryKey registryKey = rootKey.OpenSubKey(subKey, writable: true);
			// 删除值，值缺失时静默忽略（throwOnMissingValue: false）。
			registryKey?.DeleteValue(valueName, throwOnMissingValue: false);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			throw new Exception("删除注册表值时发生错误: " + ex2.Message);
		}
	}

	/// <summary>
	/// 判断注册表子键是否存在：打开 rootKey 的 subKey 子键，
	/// 存在返回 true，不存在（或打开异常）返回 false。
	/// 只读查询，无副作用。
	/// </summary>
	public static bool ViewObject(RegistryKey rootKey, string subKey)
	{
		bool result;
		try
		{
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
	/// 确保注册表子键存在：若 subKey 子键不存在则创建之，并返回 true；
	/// 失败时抛出“确保注册表键存在操作失败”异常。
	/// 副作用：可能创建注册表键。
	/// </summary>
	public static bool AssetObject(RegistryKey rootKey, string subKey)
	{
		try
		{
			using RegistryKey registryKey = rootKey.OpenSubKey(subKey);
			if (registryKey == null)
			{
				// 子键缺失时创建并返回 true。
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
	/// 删除注册表子键：若 rootKey 下存在 subKey 子键则整体删除。
	/// 副作用：修改注册表（删除键及其所有子值）。
	/// </summary>
	public static void ComputeObject(RegistryKey rootKey, string subKey)
	{
		try
		{
			if (ViewObject(rootKey, subKey))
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

// =============================================================================
// ModelWrapper.cs —— about.exe 的注册表读写与密码哈希业务核心
//
// 集中封装了两类基础能力：
// 1) 密码校验：SHA256(明文 + "bfdshgs")，十六进制小写输出，与套件其余
//    程序（set / jfglzsn / przs / uninstall）完全一致（见 docs/03）。
// 2) 注册表操作：在指定根键下读写/删除值、判断/创建/删除子键，供
//    Form1/Form3 的密码门、usbstor 服务启动类型、浏览器下载策略使用。
// 仍保留 de4dot 混淆命名（PostRepository/DefineRepository 等），含义见各处注释。
// =============================================================================

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace about.Internal;

[StandardModule]
// 密码/注册表业务核心宿主（静态工具类）。见文件头注释。
internal sealed class ModelWrapper
{
	// 全局共享字段：当前监控进程的“随机伪装基名”。
	// WriteRepository(Form1) 每次启动按日期动态生成，ValidateRepository(Form3)
	// 据此结束对应进程。Form1 中与 policyWrapper 成对写入。
	public static string _FacadeWrapper;

	// 全局共享字段：当前监控进程的完整伪装文件名（基名 + ".exe"）。
	public static string policyWrapper;

	// CryptAcquireContext 的 PROV_RSA_FULL 型别参数（下面一组 DllImport 未实际调用，
	// 是原始工程剪切残留，保留以维持结构）。
	private const int _CallbackWrapper = 1;

	// 微软 CryptoAPI 的 CRYPT_VERIFYCONTEXT 标志位（同注释：未实际调用）。
	private const int helperWrapper = -268435456;

	// CryptAcquireContext 的 PROV_RSA_FULL 标志（同上，残留常量）。
	private const int _ReaderWrapper = 32771;

	// CryptGetHashParam 的 HP_HASHVAL 参数（同上，残留常量）。
	private const int m_PredicateWrapper = 2;

	// —— 以下一组 advapi32.dll CryptoAPI 声明未在任何代码路径被调用，
	// 为原始工程（VB 时代密码哈希实现）的反编译残留，保留不删。——

	// 获取 CSP 上下文（未调用）。
	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool CryptAcquireContext(ref IntPtr phProv, string szContainer, string szProvider, int dwProvType, int dwFlags);

	// 创建哈希对象（未调用）。
	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool CryptCreateHash(IntPtr hProv, int algId, IntPtr hKey, int dwFlags, ref IntPtr phHash);

	// 向哈希对象喂入数据（未调用）。
	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool CryptHashData(IntPtr hHash, byte[] pbData, int dwDataLen, int dwFlags);

	// 取回哈希结果（未调用）。
	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool CryptGetHashParam(IntPtr hHash, int dwParam, byte[] pbData, ref int pdwDataLen, int dwFlags);

	// 销毁哈希对象（未调用）。
	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool CryptDestroyHash(IntPtr hHash);

	// 释放 CSP 上下文（未调用）。
	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool CryptReleaseContext(IntPtr hProv, int dwFlags);

	// 密码哈希核心：对 明文+"bfdshgs" 做 UTF-8 SHA256，转小写十六进制字符串。
	// 参数 plaintext 为待校验的明文密码；返回 64 位哈希串（与 HKCU\Software\n 比对用）。
	// 副作用：无（纯计算）。
	public static string PostRepository(string plaintext)
	{
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(plaintext + "bfdshgs"));
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	// 注册表读取：在 rootKey 下打开子键 subKey，读取值 valueName，
	// 若键或值不存在则返回默认值 value。
	// 参数：rootKey=根键（如 HKCU \ Registry.LocalMachine）；
	//       subKey=子键路径（如 "Software"、"n" 等）；
	//       valueName=值名；value=缺省回退值。
	// 副作用：无（只读；若键不存在不创建）。
	// 注意：原为 VB On Error 样板，已剥离为等价 try/catch 结构。
	public static object ComputeRepository(RegistryKey rootKey, string subKey, string valueName, object value = null)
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

	// 注册表写入：在 rootKey 下打开子键 subKey（可写），设置值 valueName=value。
	// 若子键不存在则先创建再写入；类型由 kind 指定（默认字符串）。
	// 副作用：写注册表；失败时抛"写入注册表值时发生错误"异常。
	public static void DefineRepository(RegistryKey rootKey, string subKey, string valueName, object value, RegistryValueKind kind = RegistryValueKind.String)
	{
		try
		{
			using RegistryKey registryKey = rootKey.OpenSubKey(subKey, writable: true);
			if (registryKey != null)
			{
				registryKey.SetValue(valueName, RuntimeHelpers.GetObjectValue(value), kind);
				return;
			}
			using RegistryKey registryKey2 = rootKey.CreateSubKey(subKey);
			registryKey2.SetValue(valueName, RuntimeHelpers.GetObjectValue(value), kind);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			throw new Exception("写入注册表值时发生错误: " + ex2.Message);
		}
	}

	// 注册表值删除：打开子键 subKey 删除值 valueName（值不存在不报错）。
	// 副作用：删注册表值；失败时抛"删除注册表值时发生错误"异常。
	public static void ResetRepository(RegistryKey rootKey, string subKey, string valueName)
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

	// 注册表键存在性判断：为 true 表示子键 subKey 已存在（只读打开成功）。
	// 副作用：无（异常时静默返回 false）。
	public static bool CustomizeRepository(RegistryKey rootKey, string subKey)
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

	// 确保注册表键存在：若子键 subKey 不存在则创建之，始终返回 true。
	// 副作用：可能创建注册表子键；失败时抛"确保注册表键存在操作失败"异常。
	// 注意：原代码使用 using 声明后立即返回，导致刚创建的 RegistryKey 立即释放，
	// 该键在释放后仍保留在注册表中（业务上用于"确保键在"）。
	public static bool ViewRepository(RegistryKey rootKey, string subKey)
	{
		try
		{
			using RegistryKey registryKey = rootKey.OpenSubKey(subKey);
			if (registryKey == null)
			{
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

	// 注册表子键删除：若子键 subKey 存在则整键删除（含其下所有值，不含子子键）。
	// 副作用：删注册表键；失败时抛"删除注册表键时发生错误"异常。
	public static void ListRepository(RegistryKey rootKey, string subKey)
	{
		try
		{
			if (CustomizeRepository(rootKey, subKey))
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

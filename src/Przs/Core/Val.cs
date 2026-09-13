// =============================================================================
// Val.cs —— przs.exe 的注册表读写工具 + 密码计算（核心业务类）
//
// 为整个学生端提供统一的 HKCU\Software\jfglzs 策略键读写封装
// （NewCandidate 读 / CalculateCandidate 写 / CheckCandidate 删值 /
//  InvokeCandidate 判存在 / SetupCandidate 确保键存在 / PatchCandidate 删键），
// 以及等价 set 工程的密码哈希 PrintCandidate(SHA256(pwd+"bfdshgs"))。
// 同时以静态字段供 Form1 主界面保存随机化副本名与默认下载目录等共享状态。
// =============================================================================

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace przs.Internal;

/// <summary>
/// 注册表与密码计算的工具模块（混淆命名 Val 恒久注释：即"值/工具"提供者，
/// 业务上同时充当跨窗体共享状态容器，如 _Algo、_Status、m_Publisher）。
/// </summary>
[StandardModule]
internal sealed class Val
{
	public static object m_Rule;

	public static object m_Callback;

	// 混淆字段 _Algo：存放主程序 exe 所在目录（从 Run 启动项截取而来），
	// 供 Form1/Form2/InsertCandidate 定位 jfglzsn.exe、about.exe 等副本。
	public static string _Algo;

	// 混淆字段 tests：Form4 中控制"是否允许关闭"的测试开关（true 时禁止退出）。
	public static bool tests;

	// 混淆字段 _Status：默认下载目录名（默认 "360安全浏览器下载"），
	// 供 Form1 在 d/e/f/c 盘查找并监控该下载目录。
	public static string _Status;

	// 混淆字段 m_Publisher：另一个默认下载目录名（默认 "360极速浏览器下载"）。
	public static string m_Publisher;

	private const int policy = 1;

	private const int _Base = -268435456;

	private const int dic = 32771;

	private const int m_Context = 2;

	// 静态构造：初始化共享下载目录名（均为 360 系浏览器默认下载目录名，
	// 用于在本地盘判断是否存在该目录进而对其做文件监控）。
	static Val()
	{
		tests = false;
		_Status = "360安全浏览器下载";
		m_Publisher = "360极速浏览器下载";
	}

	// ---- 以下为 advapi32.dll 的 CryptoAPI(PROV) 哈希调用封装（见 PrintCandidate） ----
	// 反混淆保留的 P/Invoke：获取密钥容器、创建哈希、(未使用)哈希数据、取哈希参数、
	// 销毁哈希与释放上下文。本工程实际哈希走的是托管 SHA256，这些声明保留未用。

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
	/// 计算口令的 SHA256 十六进制哈希：SHA256(明文 + "bfdshgs")，UTF-8 编码。
	/// 与 set/企业端密码校验算法一致（见 docs/03），用于比对 HKCU\Software\n 中的密码哈希。
	/// </summary>
	/// <param name="subKey">要哈希的明文密码。</param>
	/// <returns>小写 64 位十六进制 SHA256 摘要。</returns>
	/// <remarks>副作用：无（纯计算）。</remarks>
	public static string PrintCandidate(string plaintext)
	{
		using SHA256 sHA = SHA256.Create();
		// 关键：固定盐 "bfdshgs" 拼接在后，保证与 set 端一致。
		byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(plaintext + "bfdshgs"));
		StringBuilder stringBuilder = new StringBuilder();
		// 逐字节转成两位小写十六进制。
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	/// <summary>
	/// 读取注册表字符串/值（等价 On Error 的容错版 RegistryKey.GetValue）。
	/// 业务上用于读取 HKCU\Software\jfglzs 及浏览器策略等开关位。
	/// </summary>
	/// <param name="rootKey">根键（Registry.CurrentUser / LocalMachine 等）。</param>
	/// <param name="subKey">子键路径。</param>
	/// <param name="valueName">值名。</param>
	/// <param name="value">取不到值时的默认返回。</param>
	/// <returns>读取到的值；失败或不存在时返回默认值。</returns>
	/// <remarks>副作用：无（只读）。</remarks>
	public static object NewCandidate(RegistryKey rootKey, string subKey, string valueName, object value = null)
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
	/// 写入注册表值（等价 On Error 容错版）。用于写浏览器下载策略、jfglzs 开关位等。
	/// </summary>
	/// <param name="rootKey">根键。</param>
	/// <param name="subKey">子键路径。</param>
	/// <param name="valueName">值名。</param>
	/// <param name="value">要写入的值。</param>
	/// <param name="kind">值类型，默认字符串。</param>
	/// <remarks>副作用：写注册表（持久化策略）。</remarks>
	public static void CalculateCandidate(RegistryKey rootKey, string subKey, string valueName, object value, RegistryValueKind kind = RegistryValueKind.String)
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

	/// <summary>
	/// 删除注册表中的单个值（容错版，值不存在不报错）。
	/// </summary>
	/// <remarks>副作用：写注册表（删除策略值）。</remarks>
	public static void CheckCandidate(RegistryKey rootKey, string subKey, string valueName)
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
	/// 判断注册表子键是否存在（容错版）。
	/// </summary>
	/// <returns>子键存在返回 true；访问异常时返回 false。</returns>
	/// <remarks>副作用：无（只读）。</remarks>
	public static bool InvokeCandidate(RegistryKey rootKey, string subKey)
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
	/// 确保指定注册表子键存在（不存在则创建），容错版。
	/// </summary>
	/// <returns>总是返回 true（成功或键已存在）。</returns>
	/// <remarks>副作用：可能创建注册表键。</remarks>
	public static bool SetupCandidate(RegistryKey rootKey, string subKey)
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

	/// <summary>
	/// 删除注册表子键（连同其下所有内容，容错版）。
	/// </summary>
	/// <remarks>副作用：写注册表（删除整个子键）。</remarks>
	public static void PatchCandidate(RegistryKey rootKey, string subKey)
	{
		try
		{
			if (InvokeCandidate(rootKey, subKey))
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

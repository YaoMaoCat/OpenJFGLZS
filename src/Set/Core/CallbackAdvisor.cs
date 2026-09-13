// =============================================================================
// CallbackAdvisor.cs —— set.exe 的注册表/密码等业务辅助类（原密码工具模块）
//
// 集中封装对 HKCU\Software\jfglzs 配置键的读、写、删、建等操作（经 RegistryKey
// 断言），以及软件密码的 SHA256 摘要算法。多张窗体（Form1/load/Form3）都依赖
// 它完成策略开关与密码的落盘/读取。核心算法：SHA256(明文+"bfdshgs")，与
// 套件内 przs/jfglzsn/uninstall/about 完全一致。
// 恒久命名说明：CallbackAdvisor 是 de4dot 对原“密码/注册表工具模块”的混淆词缀。
// =============================================================================

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace WindowsApplication1.Internal;

// 业务辅助类：提供注册表读写/删除/建键/存在性判断与密码哈希等工具方法。
[StandardModule]
internal sealed class CallbackAdvisor
{
	// 随机进程名（由 load.CheckReader 按日期生成，*.exe 伪装名），供杀进程使用。
	public static string m_RecordAdvisor;

	// 上面随机进程名对应的全名（含 .exe）。
	public static string _RegAdvisor;

	// —— 以下为 Crypt API 相关常量与 P/Invoke 声明（反编译保留，实际代码未直接调用）。
	private const int identifierAdvisor = 1;

	private const int _InterceptorAdvisor = -268435456;

	private const int _ParamAdvisor = 32771;

	private const int m_ExporterAdvisor = 2;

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

	// 软件密码摘要：返回 SHA256(明文 + "bfdshgs") 的十六进制小写字符串。
	// 副作用：无（纯计算）。存储于 HKCU\Software\n。
	public static string PopReader(string plaintext)
	{
		using SHA256 sHA = SHA256.Create();
		// 对“明文 + 固定盐 bfdshgs”做 UTF-8 编码后计算 SHA256。
		byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(plaintext + "bfdshgs"));
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	// 程序启动：启用视觉样式，显示启动进度窗体 load 后进入消息循环。
	// 副作用：显示窗体、启动 WinForms 消息泵。
	public static void RemoveReader()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		BroadcasterAdvisor.ComputeReader.load.Show();
		Application.Run();
	}

	// 读取注册表值：打开指定子键读取 valueName 值，键不存在时返回默认值 value。
	// 副作用：无（只读）。原为 VB On Error 样板，已剥离为等价 try/catch 结构。
	public static object ReflectReader(RegistryKey rootKey, string subKey, string valueName, object value = null)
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

	// 写入注册表值：在指定子键下写 valueName = value（可指定值类型）。
	// 副作用：写注册表（键不存在则自动创建）。失败时抛“写入注册表值时发生错误”。
	public static void QueryReader(RegistryKey rootKey, string subKey, string valueName, object value, RegistryValueKind kind = RegistryValueKind.String)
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

	// 删除注册表值：在指定子键下删除 valueName 值（不存在也不报错）。
	// 副作用：写注册表（删除值）。失败时抛“删除注册表值时发生错误”。
	public static void SortReader(RegistryKey rootKey, string subKey, string valueName)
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

	// 判断注册表子键是否存在（能打开即 true）。
	// 副作用：无（只读）。异常时返回 false。
	public static bool NewReader(RegistryKey rootKey, string subKey)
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

	// 确保注册表键存在：不存在则创建，始终返回 true。
	// 副作用：写注册表（必要时创建键）。失败时抛“确保注册表键存在操作失败”。
	public static bool PrintReader(RegistryKey rootKey, string subKey)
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

	// 删除注册表子键：若该键存在则整键删除。
	// 副作用：写注册表（删除子键）。失败时抛“删除注册表键时发生错误”。
	public static void ValidateReader(RegistryKey rootKey, string subKey)
	{
		try
		{
			if (NewReader(rootKey, subKey))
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

// =============================================================================
// Form2.cs —— 卸载密码窗体（全屏置顶交互）
//
// 在 Form1 检测到已设置卸载密码（HKCU\Software\n）后被弹出。验证密码为
// SHA256(输入+"bfdshgs")（见 RepositoryIssuer.PatchVisitor），正确则执行整套
// 卸载（RepositoryIssuer.CloneVisitor），随后恢复壁纸、钳制鼠标、等待后重启/
// 结束系统；另提供“重启电脑”按钮与密码校验不足/出错提示。窗体禁止关闭、
// 置顶全屏，配合 Timer 与定时器持续锁鼠标。
// =============================================================================

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using uninstall.Internal;

namespace WindowsApplication1;

/// <summary>
/// 卸载密码窗体：密码校验、执行卸载、重启/结束、壁纸恢复与鼠标锁定。
/// </summary>
[DesignerGenerated]
public class Form2 : Form
{
	/// <summary>壁纸平铺方式（对应 Win32 值：1/2/6）。</summary>
	public enum WallpaperStyle
	{
		Tiled = 1,
		Centered = 2,
		Stretched = 6
	}

	/// <summary>Win32 RECT 结构（供 ClipCursor 使用）。</summary>
	public struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private IContainer _List;

	[AccessedThroughProperty("Button2")]
	[CompilerGenerated]
	private Button m_Reponse;

	[AccessedThroughProperty("Label1")]
	[CompilerGenerated]
	private Label m_Thread;

	[AccessedThroughProperty("TextBox1")]
	[CompilerGenerated]
	private TextBox writer;

	[CompilerGenerated]
	[AccessedThroughProperty("Button1")]
	private Button process;

	[CompilerGenerated]
	[AccessedThroughProperty("Timer_frm2")]
	private System.Windows.Forms.Timer m_Initializer;

	[CompilerGenerated]
	[AccessedThroughProperty("Label2")]
	private Label broadcaster;

	[CompilerGenerated]
	[AccessedThroughProperty("Label3")]
	private Label m_Proc;

	[CompilerGenerated]
	[AccessedThroughProperty("Label_pd")]
	private Label visitorIssuer;

	// SystemParametersInfo 动作码：SPI_SETDESKWALLPAPER。
	private const int _IssuerIssuer = 20;

	// SPI_SETDESKWALLPAPER 的 fWinIni 之一：SPIF_UPDATEINIFILE。
	private const int m_AttrIssuer = 1;

	// SPI_SETDESKWALLPAPER 的 fWinIni 之二：SPIF_SENDWININICHANGE。
	private const int _ProductIssuer = 2;

	// 计时计数：用于定时器多次触发后报警。
	private int _SingletonIssuer;

	// Button2（重启电脑）属性的 setter 同步挂载 FlushVisitor（Click）事件。
	internal virtual Button Button2
	{
		[CompilerGenerated]
		get
		{
			return m_Reponse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = FlushVisitor;
			Button button = m_Reponse;
			if (button != null)
			{
				button.Click -= value2;
			}
			m_Reponse = value;
			button = m_Reponse;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	// Label1（提示文字）属性。
	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return m_Thread;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_Thread = value;
		}
	}

	// TextBox1（密码输入框）属性。
	internal virtual TextBox TextBox1
	{
		[CompilerGenerated]
		get
		{
			return writer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			writer = value;
		}
	}

	// Button1（确定）属性的 setter 同步挂载 MoveVisitor（Click）事件。
	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return process;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = MoveVisitor;
			Button button = process;
			if (button != null)
			{
				button.Click -= value2;
			}
			process = value;
			button = process;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	// Timer_frm2 属性的 setter 同步挂载 VerifyVisitor（Tick）事件。
	internal virtual System.Windows.Forms.Timer Timer_frm2
	{
		[CompilerGenerated]
		get
		{
			return m_Initializer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = VerifyVisitor;
			System.Windows.Forms.Timer timer = m_Initializer;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			m_Initializer = value;
			timer = m_Initializer;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	// Label2（校验状态提示）属性。
	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return broadcaster;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			broadcaster = value;
		}
	}

	// Label4（说明文字）属性。
	[field: AccessedThroughProperty("Label4")]
	internal virtual Label Label4
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	// Label3（提醒文字）属性。
	internal virtual Label Label3
	{
		[CompilerGenerated]
		get
		{
			return m_Proc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_Proc = value;
		}
	}

	// Label_pd 属性的 setter 同步挂载 CustomizeVisitor（DoubleClick）事件。
	internal virtual Label Label_pd
	{
		[CompilerGenerated]
		get
		{
			return visitorIssuer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CustomizeVisitor;
			Label label = visitorIssuer;
			if (label != null)
			{
				label.DoubleClick -= value2;
			}
			visitorIssuer = value;
			label = visitorIssuer;
			if (label != null)
			{
				label.DoubleClick += value2;
			}
		}
	}

	/// <summary>构造：挂载 FormClosing/Load 事件并初始化设计器控件。</summary>
	public Form2()
	{
		base.FormClosing += CalcVisitor;
		base.Load += CompareVisitor;
		CountVisitor();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && _List != null)
			{
				_List.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	/// <summary>设计器样板：创建并布局窗体各控件（密码框、按钮、提示文案等）。</summary>
	[DebuggerStepThrough]
	private void CountVisitor()
	{
		_List = new Container();
		Button2 = new Button();
		Label1 = new Label();
		TextBox1 = new TextBox();
		Button1 = new Button();
		Timer_frm2 = new System.Windows.Forms.Timer(_List);
		Label2 = new Label();
		Label4 = new Label();
		Label3 = new Label();
		Label_pd = new Label();
		SuspendLayout();
		Button2.Location = new Point(397, 27);
		Button2.Name = "Button2";
		Button2.Size = new Size(84, 26);
		Button2.TabIndex = 19;
		Button2.Text = "重启电脑";
		Button2.UseVisualStyleBackColor = true;
		Label1.AutoSize = true;
		Label1.Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label1.ForeColor = Color.White;
		Label1.Location = new Point(39, 31);
		Label1.Name = "Label1";
		Label1.Size = new Size(119, 14);
		Label1.TabIndex = 18;
		Label1.Text = "卸载小助手密码：";
		TextBox1.Location = new Point(164, 29);
		TextBox1.Name = "TextBox1";
		TextBox1.PasswordChar = '*';
		TextBox1.Size = new Size(104, 21);
		TextBox1.TabIndex = 17;
		Button1.Location = new Point(284, 26);
		Button1.Name = "Button1";
		Button1.Size = new Size(92, 27);
		Button1.TabIndex = 16;
		Button1.Text = "确定(需10秒)";
		Button1.UseVisualStyleBackColor = true;
		Timer_frm2.Interval = 1000;
		Label2.AutoSize = true;
		Label2.Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label2.ForeColor = Color.DarkRed;
		Label2.Location = new Point(32, 63);
		Label2.Name = "Label2";
		Label2.Size = new Size(0, 14);
		Label2.TabIndex = 20;
		Label4.AutoSize = true;
		Label4.Location = new Point(77, 135);
		Label4.Name = "Label4";
		Label4.Size = new Size(299, 12);
		Label4.TabIndex = 23;
		Label4.Text = "2、卸载后记得在硬盘保护系统中创建进度或保存系统。";
		Label3.AutoSize = true;
		Label3.Location = new Point(40, 104);
		Label3.Name = "Label3";
		Label3.Size = new Size(455, 12);
		Label3.TabIndex = 24;
		Label3.Text = "提醒：1、软件有问题请联系QQ：1023411046，下载最新版本请访问：www.jfglzs.com";
		Label_pd.AutoSize = true;
		Label_pd.Font = new Font("宋体", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label_pd.Location = new Point(487, 26);
		Label_pd.Name = "Label_pd";
		Label_pd.Size = new Size(87, 35);
		Label_pd.TabIndex = 25;
		Label_pd.Text = "    ";
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = SystemColors.Highlight;
		base.ClientSize = new Size(637, 407);
		base.Controls.Add(Label_pd);
		base.Controls.Add(Label3);
		base.Controls.Add(Label4);
		base.Controls.Add(Label2);
		base.Controls.Add(Button2);
		base.Controls.Add(Label1);
		base.Controls.Add(TextBox1);
		base.Controls.Add(Button1);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "Form2";
		base.ShowInTaskbar = false;
		Text = "Form2";
		base.TopMost = true;
		base.WindowState = FormWindowState.Maximized;
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	/// <summary>Win32 API：设置桌面壁纸等相关系统参数。</summary>
	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern bool SystemParametersInfo(int uiAction, int uiParam, string pvParam, int fWinIni);

	/// <summary>Win32 API：将鼠标限制在指定的屏幕矩形区域内。</summary>
	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int ClipCursor(RECT lpRect);

	/// <summary>Win32 API：发出蜂鸣声（用于多次倒计时后的提示）。</summary>
	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long Beep(long dwFreq, long dwDuration);

	/// <summary>
	/// Button1 “确定”点击：校验密码（SHA256(pwd+"bfdshgs") 与 HKCU\Software\n 比对），
	/// 正确则执行整套卸载（CloneVisitor）；随后恢复壁纸、将鼠标钳制在屏幕范围内、
	/// 等待后结束进程。副作用：执行卸载、杀进程/删注册表、结束自身进程。
	/// </summary>
	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void MoveVisitor(object sender, EventArgs e)
	{
		// 密码必须至少 6 位，否则提示并清空输入。
		if (Strings.Len(TextBox1.Text) < 6)
		{
			Label2.Text = "密码应该是6位以上的字母或数字，请重新输入！";
			TextBox1.Text = "";
			return;
		}
		// 计算输入密码的 SHA256(+"bfdshgs") 十六进制哈希，
		// 读取已存密码哈希（HKCU\Software\n），两者相等才算密码正确。
		string left = RepositoryIssuer.PatchVisitor(Strings.Trim(TextBox1.Text));
		string right = Conversions.ToString(RepositoryIssuer.AwakeVisitor(Registry.CurrentUser, "Software", "n", ""));
		if (Operators.CompareString(left, right, TextCompare: false) != 0)
		{
			// 密码错误：提示并清空输入。
			Label2.Text = "密码不正确，请重新输入！";
			TextBox1.Text = "";
			return;
		}
		// 密码正确：禁用确定按钮、清空提示、进入等待光标状态。
		Button1.Enabled = false;
		Label2.Text = "";
		Cursor = Cursors.WaitCursor;
		// 执行整套卸载逻辑（杀进程、删服务、清注册表、删文件等）。
		RepositoryIssuer.CloneVisitor();
		Cursor = Cursors.Default;
		// 读取当前壁纸设置，若为自装“壁纸”则改回系统默认图
		// （原带 On Error Resume Next：读取失败时跳过恢复）。
		string @string = null;
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop", writable: true);
			@string = Conversions.ToString(registryKey.GetValue("Wallpaper"));
		}
		catch
		{
		}
		if (@string != null && Strings.InStr(@string, "壁纸") != 0)
		{
			// 拉伸方式应用默认壁纸。
			AssetVisitor("C:\\Windows\\Web\\Wallpaper\\Windows\\img0.jpg", WallpaperStyle.Stretched);
		}
		// 把鼠标钳制在整个主屏幕范围内（卸载期间禁止乱动）。
		RECT lpRect = default(RECT);
		lpRect.Left = 0;
		lpRect.Top = 0;
		lpRect.Right = Screen.PrimaryScreen.Bounds.Width;
		lpRect.Bottom = Screen.PrimaryScreen.Bounds.Height;
		ClipCursor(lpRect);
		// 等待 7 秒后结束进程。
		Thread.Sleep(7000);
		ProjectData.EndApp();
	}

	/// <summary>Label_pd 双击事件（模板占位，无实际业务）。</summary>
	private void CustomizeVisitor(object sender, EventArgs e)
	{
		// 反编译后方法体为空（原程序预留的隐藏逻辑入口）。
	}

	/// <summary>
	/// 定时器 Tick（每秒）：保持窗口最前、把鼠标钳制在上方回执区域，
	/// 累计 5 次后开始蜂鸣提醒（提示使用者即将完成/重启）。
	/// </summary>
	private void VerifyVisitor(object sender, EventArgs e)
	{
		base.TopMost = true;
		// 将鼠标限制在屏幕顶部 200px 高度区域（卸载提示条）。
		RECT lpRect = default(RECT);
		lpRect.Left = 0;
		lpRect.Top = 0;
		lpRect.Right = 800;
		lpRect.Bottom = 200;
		ClipCursor(lpRect);
		checked
		{
			_SingletonIssuer++;
			if (_SingletonIssuer >= 5)
			{
				// 每 5 秒蜂鸣一次，持续提醒。
				Beep(2000L, 500L);
			}
		}
	}

	/// <summary>禁止关闭窗体：拦截 FormClosing，总是取消关闭。</summary>
	private void CalcVisitor(object sender, FormClosingEventArgs e)
	{
		e.Cancel = true;
	}

	/// <summary>Load 事件：窗体加载后启动每秒定时器（配合鼠标钳制与提示）。</summary>
	private void CompareVisitor(object sender, EventArgs e)
	{
		Timer_frm2.Enabled = true;
	}

	/// <summary>
	/// Button2 “重启电脑”点击：调用 shutdown 立即重启。
	/// 副作用：强制重启系统。
	/// </summary>
	private void FlushVisitor(object sender, EventArgs e)
	{
		// 原方法带 On Error Resume Next：异常静默忽略（粗粒度等价还原）。
		try
		{
			// 强制立即重启（/r 重启 /f 强制 /t 0 无延迟）。
			Interaction.Shell("shutdown /r /f /t 0");
		}
		catch
		{
		}
	}

	/// <summary>打开官网 www.jfglzs.com（链接点击事件）。</summary>
	private void TestVisitor(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start("http://www.jfglzs.com");
	}

	/// <summary>
	/// 应用 Windows 壁纸：设置注册表 Wallpaper/WallpaperStyle 并调用
	/// SystemParametersInfo 立即刷新；文件不存在则抛异常。
	/// </summary>
	private void AssetVisitor(string imagePath, WallpaperStyle style)
	{
		if (File.Exists(imagePath))
		{
			// 写入壁纸路径与平铺方式（固定 "2" 居中）。
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop", writable: true))
			{
				registryKey.SetValue("Wallpaper", imagePath);
				registryKey.SetValue("WallpaperStyle", "2");
			}
			// SPI_SETDESKWALLPAPER + SPIF_UPDATEINIFILE|SPIF_SENDWININICHANGE 立即生效。
			if (!SystemParametersInfo(20, 0, imagePath, 3))
			{
				throw new Win32Exception();
			}
			return;
		}
		throw new ArgumentException("指定的图片文件不存在");
	}
}

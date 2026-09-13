// =============================================================================
// load.cs —— set.exe 的启动进度/小助手密码窗体（程序首屏）
//
// 作为 My.Application 的主窗体，set.exe 启动后首先显示本窗体：加载时根据当前
// 日期随机生成四个字母+a 进程名（存进 CallbackAdvisor.m_RecordAdvisor/_RegAdvisor，
// 供后续杀防护进程用），并要求管理员输入“小助手密码”。若 HKCU\Software\n 尚未
// 设置密码则直接放行进入主设置窗体 Form1；已设置则校验 SHA256(明文+"bfdshgs")。
// 密码确定后隐藏窗体重定向到 Form1。
// 恒久命名说明：load 各字段混淆词缀（_CodeAdvisor/m_ParamsAdvisor/m_UtilsAdvisor/
// valueAdvisor/m_ExpressionAdvisor）映射为：组件容器/编号标签/密码提示标签/
// 密码输入框/确定按钮。
// =============================================================================

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using WindowsApplication1.Internal;

namespace WindowsApplication1;

[DesignerGenerated]
public class load : Form
{
	// 组件容器（用于释放窗体所有资源）。
	private IContainer _CodeAdvisor;

	// 编号标签 Label_pd（双击触发的“重输密码”隐藏流程，实际方法为空）。
	[AccessedThroughProperty("Label_pd")]
	[CompilerGenerated]
	private Label m_ParamsAdvisor;

	// 提示标签（“输入小助手密码：”）。
	[AccessedThroughProperty("Label3")]
	[CompilerGenerated]
	private Label m_UtilsAdvisor;

	// 密码输入框（掩码 *）。
	[CompilerGenerated]
	[AccessedThroughProperty("TextBox1")]
	private TextBox valueAdvisor;

	// 确定按钮。
	[CompilerGenerated]
	[AccessedThroughProperty("Button1")]
	private Button m_ExpressionAdvisor;

	internal virtual Label Label_pd
	{
		[CompilerGenerated]
		get
		{
			return m_ParamsAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = FillReader;
			Label label = m_ParamsAdvisor;
			if (label != null)
			{
				label.DoubleClick -= value2;
			}
			m_ParamsAdvisor = value;
			label = m_ParamsAdvisor;
			if (label != null)
			{
				label.DoubleClick += value2;
			}
		}
	}

	[field: AccessedThroughProperty("Label1")]
	internal virtual Label Label1
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	internal virtual Label Label3
	{
		[CompilerGenerated]
		get
		{
			return m_UtilsAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_UtilsAdvisor = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[CompilerGenerated]
		get
		{
			return valueAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			valueAdvisor = value;
		}
	}

	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return m_ExpressionAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = StartReader;
			Button button = m_ExpressionAdvisor;
			if (button != null)
			{
				button.Click -= value2;
			}
			m_ExpressionAdvisor = value;
			button = m_ExpressionAdvisor;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	// 构造：注册 Shown（判断是否已有密码）与 Load（生成随机进程名）事件并布控件。
	public load()
	{
		base.Shown += ResolveReader;
		base.Load += CheckReader;
		CloneReader();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && _CodeAdvisor != null)
			{
				_CodeAdvisor.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	// —— 设计器 InitializeComponent 落盘：创建并布局窗体上的控件。
	[DebuggerStepThrough]
	private void CloneReader()
	{
		Label_pd = new Label();
		Label1 = new Label();
		Label3 = new Label();
		TextBox1 = new TextBox();
		Button1 = new Button();
		SuspendLayout();
		Label_pd.AutoSize = true;
		Label_pd.Font = new Font("宋体", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label_pd.Location = new Point(356, 70);
		Label_pd.Name = "Label_pd";
		Label_pd.Size = new Size(69, 35);
		Label_pd.TabIndex = 25;
		Label_pd.Text = "   ";
		Label1.AutoSize = true;
		Label1.ForeColor = Color.Red;
		Label1.Location = new Point(52, 136);
		Label1.Name = "Label1";
		Label1.Size = new Size(0, 12);
		Label1.TabIndex = 24;
		Label3.AutoSize = true;
		Label3.Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label3.ForeColor = Color.DarkRed;
		Label3.Location = new Point(46, 82);
		Label3.Name = "Label3";
		Label3.Size = new Size(119, 14);
		Label3.TabIndex = 23;
		Label3.Text = "输入小助手密码：";
		TextBox1.Location = new Point(163, 78);
		TextBox1.Name = "TextBox1";
		TextBox1.PasswordChar = '*';
		TextBox1.Size = new Size(122, 21);
		TextBox1.TabIndex = 22;
		Button1.Location = new Point(296, 75);
		Button1.Name = "Button1";
		Button1.Size = new Size(54, 27);
		Button1.TabIndex = 21;
		Button1.Text = "确 定";
		Button1.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(534, 262);
		base.Controls.Add(Label_pd);
		base.Controls.Add(Label1);
		base.Controls.Add(Label3);
		base.Controls.Add(TextBox1);
		base.Controls.Add(Button1);
		base.Name = "load";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "load";
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	// 确定按钮点击：校验小助手密码。
	// 流程：①长度<6 提示重输 → ②计算 SHA256(明文+"bfdshgs")（PopReader）并与
	// 已存密码（HKCU\Software\n）比对 → ③不一致则清空提示重输 → ④一致则禁用
	// 按钮、隐藏本窗体并显示主设置窗 Form1。副作用：读注册表、校验密码、切窗体。
	private void StartReader(object sender, EventArgs e)
	{
		// 密码长度必须 >=6（6 位以上字母或数字），不达标提示并清空。
		if (Strings.Len(TextBox1.Text) < 6)
		{
			Label1.Text = "密码应该是6位以上的字母或数字，请重新输入！";
			TextBox1.Text = "";
			return;
		}
		// 计算输入密码的 SHA256(明文+"bfdshgs") 摘要，
		// 读取已存密码哈希（HKCU\Software\n），与刚才算出的摘要比对。
		string left = CallbackAdvisor.PopReader(Strings.Trim(TextBox1.Text));
		string right = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software", "n", ""));
		if (Operators.CompareString(left, right, TextCompare: false) != 0)
		{
			// 不一致：清空提示重输。
			Label1.Text = "密码不正确，请重新输入！";
			TextBox1.Text = "";
			return;
		}
		// 一致：清提示、禁用按钮、隐藏本窗体并显示主设置窗 Form1。
		Label1.Text = "";
		Button1.Enabled = false;
		Hide();
		BroadcasterAdvisor.ComputeReader.Form1.Show();
	}

	// Label_pd 双击事件：反编译后为空实现（原“回到密码输入”流程，未使用）。
	private void FillReader(object sender, EventArgs e)
	{
		// 反编译后方法体为空（原程序预留的隐藏逻辑入口）。
	}

	// 窗体 Shown（首次显示）事件：若 HKCU\Software\n 尚无密码，说明是首次设置，
	// 跳过密码门直接显示主设置窗体 Form1。副作用：读注册表、切换窗体。
	private void ResolveReader(object sender, EventArgs e)
	{
		// 读取已存密码哈希；非空说明已设过密码，留在本窗体等待输入。
		string left = Conversions.ToString(CallbackAdvisor.ReflectReader(Registry.CurrentUser, "Software", "n", ""));
		if (Operators.CompareString(left, "", TextCompare: false) != 0)
		{
			return;
		}
		// 为空=首次使用，无需密码直接放行：隐藏启动窗并显示主设置窗体。
		Hide();
		BroadcasterAdvisor.ComputeReader.Form1.Show();
	}

	// 窗体 Load 事件：按当天“月×日”生成随机“×××.exe”名字的防护进程名。
	// 说明：m_RecordAdvisor 先赋一个“字母+.exe”的临时名，随后被 5 位数字转字母
	// 的名字覆盖（最终进程名形如 “ijkl+.exe”）。这两个静态变量被 Form1.
	// CollectReader 用来定位并结束随机名进程，是反被学生结束防护的反制举措。
	// 副作用：无（仅写静态字段）。
	private void CheckReader(object sender, EventArgs e)
	{
		int num = checked(DateAndTime.Month(DateAndTime.Now) * DateAndTime.Day(DateAndTime.Now));
		int num2 = num % 7;
		int num3 = num % 9;
		int num4 = num % 5;
		int num5 = num % 3;
		checked
		{
			// 由日期衍生一个 4 字母名 + ".exe"，偶日期与奇日期取不同的字母组合。
			CallbackAdvisor._RegAdvisor = (CallbackAdvisor.m_RecordAdvisor = ((unchecked(num % 2) == 0) ? (Conversions.ToString(Strings.Chr(97 + num2)) + Conversions.ToString(Strings.Chr(98 + num3)) + Conversions.ToString(Strings.Chr(101 + num4)) + Conversions.ToString(Strings.Chr(99 + num5))) : (Conversions.ToString(Strings.Chr(97 + num3)) + Conversions.ToString(Strings.Chr(98 + num2)) + Conversions.ToString(Strings.Chr(101 + num5)) + Conversions.ToString(Strings.Chr(99 + num4))))) + ".exe";
			// 以日期为种子随机生成 5 位数字，再转成 105+i 的字母串（“自改名”进程名）。
			VBMath.Randomize(num);
			long num6 = (long)Math.Round((double)VBMath.Rnd() * 100000.0 * 3.0 + 1.0);
			string text = "";
			int num7 = 1;
			do
			{
				text = Conversions.ToString(Strings.Chr((int)(unchecked(num6 % 10L) + 105L))) + text;
				num6 = unchecked(num6 / 10L);
				num7++;
			}
			while (num7 <= 5);
			// 以最终随机名覆盖临时名，同时保存带 .exe 的全名。
			CallbackAdvisor.m_RecordAdvisor = text;
			CallbackAdvisor._RegAdvisor = text + ".exe";
		}
	}
}

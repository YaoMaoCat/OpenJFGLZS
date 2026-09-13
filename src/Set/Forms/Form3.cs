// =============================================================================
// Form3.cs —— set.exe 的“提醒”提示窗体（保存设置完成后的收尾提示）
//
// 保存/设置流程结束（Form1.CustomizeReader 末尾）弹出此窗体，提示管理员：
// “请在硬盘保护系统中创建进度或保存系统（此步可省略）”以及“软件在重启电脑后
// 自动运行”。窗体加载时检测自启动 Run 键是否已写入 przs，若权限不足则用红字
// 提示以管理员身份运行 set.exe。FRM3 因此作“设置完成后的收尾提示”。
// 恒久命名说明：Form3 成员字段的混淆词缀（m_MappingAdvisor/m_WorkerAdvisor/
// messageAdvisor/m_RepositoryAdvisor）分别映射为容器/确定按钮/提示文本/标题文本。
// =============================================================================

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using WindowsApplication1.Internal;

namespace WindowsApplication1;

[DesignerGenerated]
public class Form3 : Form
{
	// 组件容器（用于释放窗体所有资源）。
	private IContainer m_MappingAdvisor;

	// 确定按钮。
	[CompilerGenerated]
	[AccessedThroughProperty("Button2")]
	private Button m_WorkerAdvisor;

	// 提示正文标签（初始为“请在硬盘保护系统中创建进度…”）。
	[CompilerGenerated]
	[AccessedThroughProperty("Label2")]
	private Label messageAdvisor;

	// 标题旁说明标签（“注：软件在重启电脑后自动运行。”）。
	[AccessedThroughProperty("Label1")]
	[CompilerGenerated]
	private Label m_RepositoryAdvisor;

	internal virtual Button Button2
	{
		[CompilerGenerated]
		get
		{
			return m_WorkerAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = RunReader;
			Button button = m_WorkerAdvisor;
			if (button != null)
			{
				button.Click -= value2;
			}
			m_WorkerAdvisor = value;
			button = m_WorkerAdvisor;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return messageAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			messageAdvisor = value;
		}
	}

	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return m_RepositoryAdvisor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_RepositoryAdvisor = value;
		}
	}

	// 构造：注册 Load 事件并初始化控件。
	public Form3()
	{
		base.Load += OrderReader;
		WriteReader();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_MappingAdvisor != null)
			{
				m_MappingAdvisor.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	// —— 设计器 InitializeComponent 落盘：创建并布局窗体上的三个控件。
	[DebuggerStepThrough]
	private void WriteReader()
	{
		Button2 = new Button();
		Label2 = new Label();
		Label1 = new Label();
		SuspendLayout();
		Button2.Location = new Point(348, 161);
		Button2.Name = "Button2";
		Button2.Size = new Size(78, 27);
		Button2.TabIndex = 1;
		Button2.Text = "确  定";
		Button2.UseVisualStyleBackColor = true;
		Label2.ForeColor = SystemColors.ControlText;
		Label2.Location = new Point(20, 20);
		Label2.Name = "Label2";
		Label2.Size = new Size(406, 59);
		Label2.TabIndex = 3;
		Label2.Text = "请在硬盘保护系统中创建进度或者保存系统（此步可省略）。";
		Label1.Location = new Point(20, 92);
		Label1.Name = "Label1";
		Label1.Size = new Size(406, 55);
		Label1.TabIndex = 4;
		Label1.Text = "注：软件在重启电脑后自动运行。";
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(457, 215);
		base.Controls.Add(Label1);
		base.Controls.Add(Label2);
		base.Controls.Add(Button2);
		base.Name = "Form3";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "提醒";
		base.TopMost = true;
		ResumeLayout(performLayout: false);
	}

	// 确定按钮点击：直接结束整个程序（ProjectData.EndApp 等价 Application.Exit）。
	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void RunReader(object sender, EventArgs e)
	{
		ProjectData.EndApp();
	}

	// 窗体加载事件：检测 przs 是否已写入自启动 Run 键（先查 64 位、再查 WOW6432
	// 两处）；若都不存在，说明权限不足写入失败，改用红字提示管理员右键 set.exe
	// “以管理员身份运行”后重新设置。副作用：读注册表、弹文本提示。
	private void OrderReader(object sender, EventArgs e)
	{
		// 读 64 位路径 HKLM\...\RUN 下的 prozs 自启动值（przs.exe 隐藏副本）。
		object objectValue = RuntimeHelpers.GetObjectValue(CallbackAdvisor.ReflectReader(Registry.LocalMachine, "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", ""));
		if (Operators.ConditionalCompareObjectEqual(objectValue, "", TextCompare: false))
		{
			// 32 位程序视角下自启动值位于 WOW6432NODE 分支，此处再查一次。
			objectValue = RuntimeHelpers.GetObjectValue(CallbackAdvisor.ReflectReader(Registry.LocalMachine, "SOFTWARE\\WOW6432NODE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN", "prozs", ""));
		}
		// 任一 hive 查到自启动值即说明 przs 已成功写入自启，直接结束。
		if (!Operators.ConditionalCompareObjectEqual(objectValue, "", TextCompare: false))
		{
			return;
		}
		// 两个 hive 都查不到：说明 przs 写入 Run 键失败（权限不足），
		// 红字提示管理员以管理员身份运行 set.exe 后重新设置。
		Label2.ForeColor = Color.Red;
		Label2.Text = "因权限不够设置不成功，请打开机房管理助手的安装文件夹（C盘j开头的文件夹），右击文件set.exe，选择 以管理员身份运行，再次设置。";
	}
}

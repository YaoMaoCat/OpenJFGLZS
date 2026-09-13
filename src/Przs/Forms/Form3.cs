using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

// =============================================================================
// Form3 —— 提醒窗（半屏规格，TopMost 置顶）
//
// 蓝底（SystemColors.Highlight）置顶窗体，含 3 个 Label：
//   shuoming  —— 提醒主标题（红色宋体大字，如“hosts文件被删除！现在恢复。”
//                /“你违规修改了注册表的禁止下载项！”）
//   shuoming2 —— 提醒副标题（红色宋体大字，如“现在助手强制恢复”）
//   shuoming3 —— 备用第三行说明文字（原程序未赋值，留空）
// 由 Form1 的巡检逻辑在检测到 hosts 被删 / 下载策略被篡改时 Show() 弹出，
// 恢复完成后 Close() 收起。
// =============================================================================
[DesignerGenerated]
public class Form3 : Form
{
	// 设计器组件容器（承载 Label 等控件的生命周期）。
	private IContainer m_Singleton;

	// 提醒副标题 Label（shuoming2）的后备字段。
	[CompilerGenerated]
	[AccessedThroughProperty("shuoming2")]
	private Label descriptor;

	// 提醒主标题 Label（shuoming）的后备字段。
	[AccessedThroughProperty("shuoming")]
	[CompilerGenerated]
	private Label m_Consumer;

	// 第三行说明文字（原程序未赋值，留空备用）的后备字段。
	[CompilerGenerated]
	[AccessedThroughProperty("shuoming3")]
	private Label @object;

	// 提醒副标题（第二行红字）。
	internal virtual Label shuoming2
	{
		[CompilerGenerated]
		get
		{
			return descriptor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			descriptor = value;
		}
	}

	// 提醒主标题（第一行红字）。
	internal virtual Label shuoming
	{
		[CompilerGenerated]
		get
		{
			return m_Consumer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_Consumer = value;
		}
	}

	// 第三行说明文字（留空备用）。
	internal virtual Label shuoming3
	{
		[CompilerGenerated]
		get
		{
			return @object;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			@object = value;
		}
	}

	// 构造函数：进入设计器生成的 UI 装配流程。
	public Form3()
	{
		CountCandidate();
	}

	// 标准Dispose模式：释放设计器组件容器。
	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_Singleton != null)
			{
				m_Singleton.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	// UI 装配（等价 Designer generated code / InitializeComponent）：
	// 2 个红色宋体大字 Label + 1 个留空 Label，蓝底置顶 1248x559 窗体，
	// 屏幕居中，标题“提醒”。
	[DebuggerStepThrough]
	private void CountCandidate()
	{
		shuoming2 = new Label();
		shuoming = new Label();
		shuoming3 = new Label();
		SuspendLayout();
		shuoming2.AutoSize = true;
		shuoming2.Font = new Font("宋体", 15.75f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming2.ForeColor = Color.Red;
		shuoming2.Location = new Point(54, 193);
		shuoming2.Name = "shuoming2";
		shuoming2.Size = new Size(21, 21);
		shuoming2.TabIndex = 20;
		shuoming2.Text = " ";
		shuoming.AutoSize = true;
		shuoming.Font = new Font("宋体", 15.75f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming.ForeColor = Color.Red;
		shuoming.Location = new Point(54, 129);
		shuoming.Name = "shuoming";
		shuoming.Size = new Size(21, 21);
		shuoming.TabIndex = 19;
		shuoming.Text = " ";
		shuoming3.AutoSize = true;
		shuoming3.Location = new Point(56, 279);
		shuoming3.Name = "shuoming3";
		shuoming3.Size = new Size(0, 12);
		shuoming3.TabIndex = 21;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = SystemColors.Highlight;
		base.ClientSize = new Size(1248, 559);
		base.Controls.Add(shuoming3);
		base.Controls.Add(shuoming2);
		base.Controls.Add(shuoming);
		base.Name = "Form3";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "提醒";
		base.TopMost = true;
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}

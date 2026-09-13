using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

// =============================================================================
// Form3 —— 警告提示窗（半屏规格，TopMost 置顶）
//
// 蓝底（SystemColors.Highlight）置顶窗体，含 3 个红色宋体大字 Label：
//   shuoming  —— 警告主标题（如“你修改了助手的密码！”/“你修改了极域电子教室的参数！”）
//   shuoming2 —— 警告副标题（如“现在强制恢复密码！”/“请马上恢复，否则会锁屏！”）
//   shuoming3 —— 备用第三行说明文字（原程序未赋值，留空）
// 由 Form1 的巡检逻辑在检测到密码/极域参数被篡改时 Show() 弹出；
// 篡改持续升级后由 Form2（全屏规格）接管。
// =============================================================================
[DesignerGenerated]
public class Form3 : Form
{
	// 设计器组件容器（承载 Label 等控件的生命周期）。
	private IContainer _PolicyStub;

	// 警告主标题 Label（shuoming）的后备字段。
	[CompilerGenerated]
	[AccessedThroughProperty("shuoming")]
	private Label m_GetterStub;

	[AccessedThroughProperty("shuoming2")]
	[CompilerGenerated]
	private Label repositoryStub;

	[AccessedThroughProperty("shuoming3")]
	[CompilerGenerated]
	private Label ruleStub;

	// 警告主标题（第一行红字）。
	internal virtual Label shuoming
	{
		[CompilerGenerated]
		get
		{
			return m_GetterStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_GetterStub = value;
		}
	}

	// 警告副标题（第二行红字）。
	internal virtual Label shuoming2
	{
		[CompilerGenerated]
		get
		{
			return repositoryStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			repositoryStub = value;
		}
	}

	// 第三行说明文字（原程序未赋值，留空备用）。
	internal virtual Label shuoming3
	{
		[CompilerGenerated]
		get
		{
			return ruleStub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			ruleStub = value;
		}
	}

	// 构造函数：进入设计器生成的 UI 装配流程。
	public Form3()
	{
		PublishObject();
	}

	// 标准Dispose模式：释放设计器组件容器。
	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && _PolicyStub != null)
			{
				_PolicyStub.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	// UI 装配（等价 Designer generated code / InitializeComponent）：
	// 3 个红色宋体大字 Label + 蓝底置顶 1260x558 窗体，屏幕居中，标题“警告”。
	[DebuggerStepThrough]
	private void PublishObject()
	{
		shuoming = new Label();
		shuoming2 = new Label();
		shuoming3 = new Label();
		SuspendLayout();
		shuoming.AutoSize = true;
		shuoming.Font = new Font("宋体", 15.75f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming.ForeColor = Color.Red;
		shuoming.Location = new Point(72, 202);
		shuoming.Name = "shuoming";
		shuoming.Size = new Size(0, 21);
		shuoming.TabIndex = 17;
		shuoming2.AutoSize = true;
		shuoming2.Font = new Font("宋体", 15.75f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming2.ForeColor = Color.Red;
		shuoming2.Location = new Point(72, 266);
		shuoming2.Name = "shuoming2";
		shuoming2.Size = new Size(21, 21);
		shuoming2.TabIndex = 18;
		shuoming2.Text = " ";
		shuoming3.AutoSize = true;
		shuoming3.Font = new Font("宋体", 14.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		shuoming3.Location = new Point(76, 337);
		shuoming3.Name = "shuoming3";
		shuoming3.Size = new Size(0, 19);
		shuoming3.TabIndex = 19;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = SystemColors.Highlight;
		base.ClientSize = new Size(1260, 558);
		base.Controls.Add(shuoming3);
		base.Controls.Add(shuoming2);
		base.Controls.Add(shuoming);
		base.Name = "Form3";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "警告";
		base.TopMost = true;
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}

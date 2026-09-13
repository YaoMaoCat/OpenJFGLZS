// =============================================================================
// bianhao.cs —— 机器编号悬浮窗体（桌面右上角显示本机编号）
//
// 当 HKCU\Software\jfglzs\bianhao = "on" 时，由主窗体 Timer1 定时器唤出。
// 无边框、透明背景、置顶于屏幕右上角，取电脑名末 6 位作为编号显示；
// 鼠标悬停时提示"由机房管理助手自动生成"。
// =============================================================================

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using przs.Internal;

/// <summary>
/// 机器编号窗体（混淆命名 bianhao = 中文"编号"的拼音，与策略项同名）。
/// 功能：把本机识别号（电脑名末 6 位）常驻显示在屏幕右上角。
/// </summary>
[DesignerGenerated]
public class bianhao : Form
{
	private IContainer m_Indexer;

	[AccessedThroughProperty("Label1")]
	[CompilerGenerated]
	private Label _Connection;

	[AccessedThroughProperty("Label2")]
	[CompilerGenerated]
	private Label m_Identifier;

	/// <summary>编号大字标签（黑体 65 号橙色，显示如 "stu30" 的编号文本）。</summary>
	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return _Connection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = DestroyCandidate;
			EventHandler value3 = ComputeCandidate;
			Label label = _Connection;
			if (label != null)
			{
				label.MouseHover -= value2;
				label.MouseLeave -= value3;
			}
			_Connection = value;
			label = _Connection;
			if (label != null)
			{
				label.MouseHover += value2;
				label.MouseLeave += value3;
			}
		}
	}

	/// <summary>提示小字标签（悬停时显示提示文字）。</summary>
	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return m_Identifier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			m_Identifier = value;
		}
	}

	/// <summary>构造：挂载 Load 事件并初始化控件。</summary>
	public bianhao()
	{
		base.Load += VisitCandidate;
		RestartCandidate();
	}

	/// <summary>释放窗体持有的图标/控件资源。</summary>
	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_Indexer != null)
			{
				m_Indexer.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	/// <summary>
	/// InitializeComponent 等价物（设计器样板）：创建两个 Label 并设置
	/// 字体/颜色/位置/无边框窗体/透明背景色。
	/// </summary>
	[DebuggerStepThrough]
	private void RestartCandidate()
	{
		Label1 = new Label();
		Label2 = new Label();
		SuspendLayout();
		Label1.AutoSize = true;
		Label1.Font = new Font("黑体", 65.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label1.ForeColor = Color.FromArgb(255, 128, 0);
		Label1.Location = new Point(2, 2);
		Label1.Name = "Label1";
		Label1.Size = new Size(257, 87);
		Label1.TabIndex = 1;
		Label1.Text = "stu30";
		Label2.AutoSize = true;
		Label2.Font = new Font("宋体", 12f, FontStyle.Regular, GraphicsUnit.Point, 134);
		Label2.Location = new Point(27, 9);
		Label2.Name = "Label2";
		Label2.Size = new Size(0, 16);
		Label2.TabIndex = 2;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.FromArgb(192, 64, 0);
		base.ClientSize = new Size(321, 97);
		base.Controls.Add(Label2);
		base.Controls.Add(Label1);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "bianhao";
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.Manual;
		Text = "bianhao";
		base.TransparencyKey = Color.FromArgb(192, 64, 0);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	/// <summary>
	/// Load 事件：把窗体定位到屏幕右上角（右侧留 350px），
	/// 并把 Label1 显示为电脑名（Environment 的 MachineName）末尾 6 位。
	/// </summary>
	private void VisitCandidate(object sender, EventArgs e)
	{
		checked
		{
			// 屏幕宽度减 350 作为 Left，Top 固定 100（右上角悬浮）。
			short num = (short)Screen.PrimaryScreen.Bounds.Width;
			base.Left = num - 350;
			base.Top = 100;
			// Visitor.CancelCandidate 即 My.Computer，Name 为机器名；
			// Strings.Right 取末尾 6 位作为编号显示。
			string name = Visitor.CancelCandidate.Name;
			Label1.Text = Strings.Right(name, 6);
		}
	}

	/// <summary>Label1 悬停：显示提示文字。</summary>
	private void DestroyCandidate(object sender, EventArgs e)
	{
		Label2.Text = "由机房管理助手自动生成";
	}

	/// <summary>Label1 离开：清空提示文字。</summary>
	private void ComputeCandidate(object sender, EventArgs e)
	{
		Label2.Text = "";
	}
}

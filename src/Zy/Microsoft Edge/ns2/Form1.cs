using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace ns2;

[DesignerGenerated]
public class Form1 : Form
{
	private IContainer components;

	public Form1()
	{
		base.Load += Form1_Load;
		InitializeComponent();
	}

	// 加载：隐藏窗体，把浏览器主页锁定为 www.zmyxl2008.com（用管理员记的浏览器路径 → 常见安装路径兜底）。
	[MethodImpl(MethodImplOptions.NoOptimization)]
	private void Form1_Load(object sender, EventArgs e)
	{
		Hide();
		int num5 = 0;
		string text = Conversions.ToString(ReadRegistryValue(Registry.CurrentUser, "Software", "edge", ""));
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			num5 = Interaction.Shell(text + "  www.zmyxl2008.com", AppWinStyle.MaximizedFocus);
		}
		if (num5 == 0)
		{
			Interaction.Shell("C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe  www.zmyxl2008.com", AppWinStyle.MaximizedFocus);
			Interaction.Shell("C:\\Program Files\\Microsoft\\Edge\\Application\\msedge.exe  www.zmyxl2008.com", AppWinStyle.MaximizedFocus);
		}
		ProjectData.EndApp();
	}

	// 读注册表值：读 HKCU\Software 下的浏览器路径等；键不存在或异常时返回 defaultValue。
	public object ReadRegistryValue(RegistryKey rootKey, string subKeyPath, string valueName, object defaultValue = null)
	{
		try
		{
			using RegistryKey registryKey = rootKey.OpenSubKey(subKeyPath);
			if (registryKey != null)
			{
				return registryKey.GetValue(valueName, defaultValue);
			}
		}
		catch (Exception)
		{
		}
		return defaultValue;
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ns2.Form1));
		base.SuspendLayout();
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(284, 262);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "Form1";
		base.ShowInTaskbar = false;
		this.Text = "Form1";
		base.WindowState = System.Windows.Forms.FormWindowState.Minimized;
		base.ResumeLayout(false);
	}
}

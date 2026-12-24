# 学生机房管理助手 

![deobf](picture/deobf.jpg)

本仓库由 AI 对部分未去混淆代码进行还原。

> 本仓库是针对「学生机房管理助手」（www.jfglzs.com）v13.5 的
> 反向工程还原项目。
>
> 下面每一条都有 `src/` 里可以逐行对照的实现。

## v13.5 更新

- 与 v13.1 的源码差异、结构对比方法与候选核对台账见 [`docs/05-V13.5更新差异.md`](docs/05-V13.5更新差异.md)。
- `src/Zy/` 新增 10 个浏览器主页锁定小程序（v13.5 `zy/` 目录中的 .NET 程序），说明见 [`docs/06-zy浏览器主页锁定程序.md`](docs/06-zy浏览器主页锁定程序.md)。
- 更新后的解决方案含 16 个工程（原 6 个 + `src/Zy` 10 个），`dotnet build OpenJFGLZS.sln` 通过。

---

## 它本质上是什么

它以「机房管理工具」的名义安装，运行形态如下：

- 6 个 .NET 进程（主监控 / 下载防护 / 设置中心 / 守护服务 / 卸载器 / 关于窗）
  **互相守护、隐藏窗体后台常驻、被杀就自我恢复**；
- 1 个原生 `regini.exe` 配合 `.ini` 批量锁注册表 ACL；
- 守护失败的最后手段是**强制关机**。

## 行为清单

| # | 行为 | 对应实现 |
|---|---|---|
| 1 | 启动时结束任务管理器进程 `taskmgr` | `Jfglzsn.RegisterObject` |
| 2 | 用 WMI 监控**每一个新进程**，命中标题黑名单立即击杀：注册表编辑器、cmd、PowerShell、任务管理器、Process Explorer / Hacker、火绒剑、OpenArk、Procmon、PC Hunter、冰刃、SnipeSword……硬编码 **78 条窗口标题 + 28 条窗体名** | `Jfglzsn.PrepareObject` |
| 3 | 禁用 USB 存储：`usbstor` 的 `Start` 写为 4，并同步写入 CurrentControlSet / ControlSet001 / 002 / 003 | `Jfglzsn.InterruptObject` |
| 4 | 锁 cmd（`DisableCMD`），再用 IFEO 把 `route.exe` 的 `Debugger` 置 null（禁用路由表查看工具） | `ComposerStub.RunObject` |
| 5 | 联网下载黑名单**改写系统 hosts**，写完加 `只读+隐藏+系统` 三重属性 | `Jfglzsn.QueryObject` |
| 6 | **强制关闭防火墙**：`netsh advfirewall set allprofiles state off` + 注册表 `EnableFirewall=0`；检测到再次开启则再次关闭，反复 5 次后触发全屏锁 | `Jfglzsn.StopObject` |
| 7 | `ClipCursor` 把鼠标钳死在主屏全屏矩形，配合置顶全屏窗体 | `Jfglzsn.CollectReader` |
| 8 | 拔网线 / 改 IP / 动极域参数 / 改密码 / 删自启项 → 全屏弹窗 → 锁屏 → **强制关机**（`shutdown /s /f /t 0` + `NtShutdownSystem`） | `Jfglzsn.InstantiateObject` 等 |
| 9 | `zmserv` 服务 + 随机名副本互相守护：主程序连续失守约 80 秒 → 关机 | `Zmserv` / `Jfglzsn.CreateObject` |
| 10 | 隐藏副本的进程名由 `f`~`o` 区间 ASCII 的字母逐字符拼成（无可读语义，不便于按名检索） | `Jfglzsn.CollectReader` |
| 11 | 自我复制到 `C:\Program Files (x86)\`，RUN + WOW6432Node 双链自启，改了就写回 | `Jfglzsn.RegisterObject` / `NewObject` |
| 12 | 清空快速启动栏和任务栏固定区，放置伪装为 Internet Explore 的快捷方式 | `Set.DefineReader` |
| 13 | 浏览器副本替换：把桌面/公共桌面上名称匹配 360 / Chrome / Edge / QQ / 2345 / Firefox / 极速 / 双核等的浏览器 exe 与快捷方式，替换为程序目录 `zy\` 内打包的副本；删除快捷方式前，先把其目标路径记录到 `HKCU\Software\<浏览器别名>` | `Set.ReadReader` |
| 14 | 密码哈希存 `HKCU\Software\n`，改了就写回；改到第 25 次升级为全屏锁 | `Jfglzsn.NewObject` |
| 15 | 壁纸 / 屏保 / 下载策略 / IE 链接栏等设置由安装程序直接写入 | `Set.CustomizeReader` 等 |
| 16 | 创建 `HKLM\SOFTWARE\Policies\Google\Chrome`、`Policies\Microsoft\Edge` 等策略键并写入 `AllowDinosaurEasterEgg` / `AllowSurfGame`（禁用 Chrome 恐龙彩蛋与 Edge 冲浪游戏）；IE 侧写 `Restrictions\NoBrowserSaveAs`（禁另存为） | `Set.CustomizeReader` |
| 17 | 向桌面、公共桌面、IE 收藏夹 links 目录写入「百度搜索&网址导航.url」；当桌面上没有匹配浏览器时，强制投放一个到桌面 | `Set.ReadReader` / `DefineReader` |
| 18 | `zy\` 下 10 个 .NET 小程序启动即隐藏窗口，用 `浏览器路径 + " www.zmyxl2008.com"` 参数拉起浏览器，把主页锁到 www.zmyxl2008.com | `src/Zy/*/Form1.cs` |

> 关于"篡改浏览器主页"：还原出的源码中**没有**直接写浏览器主页的注册表项
> （未出现 `Homepage` / `Start Page` / `RestoreOnStartup` 之类键），但 `zy\` 下的
> 10 个 .NET 小程序会在启动时用 `浏览器路径 + " www.zmyxl2008.com"` 的命令行参数
> 拉起浏览器，从而把主页定位到 `www.zmyxl2008.com`；第 13、17 条中替换后的浏览器
> 副本与导航 `.url` 文件也参与承接。`HKCU\Software\jfglzs\zhuye` 只是黑名单服务器地址。

## 这个仓库是干嘛的

把上述程序反混淆、反编译、修成**可编译**的 C# 源码，并把行为梳理成文档，
**仅用于安全研究、逆向学习与代码审计**。

- 组件对应关系与构建方式见下表；
- 行为细节、注册表键位、还原过程见 [`docs/`](docs/)。

| 目录 | 产物 | 说明 |
|---|---|---|
| `src/Jfglzsn` | jfglzsn.exe | 主监控（进程/极域/USB/hosts/黑名单/锁屏/关机） |
| `src/Przs` | przs.exe | 下载与文件防护、自我持久化 |
| `src/Set` | set.exe | 管理端设置中心（密码门 + 12 项开关） |
| `src/Zmserv` | zmserv.exe | 守护服务：进程失守即强制关机 |
| `src/Uninstall` | uninstall.exe | 卸载器 |
| `src/About` | about.exe | 管理控制台小窗 |
| `src/Zy` | zy\*.exe（10 个） | 浏览器主页锁定小程序：`Form1_Load` 隐藏窗口并 `Shell(浏览器路径 + " www.zmyxl2008.com")` |

## 构建

需要 .NET SDK 8.0+（目标框架 `net48`，引用程序集自动还原）：

```powershell
dotnet build OpenJFGLZS.sln
```

产物在 `src/*/bin/Debug/net48/`。

> ⚠️ **不要在实体机上运行**。上述行为全部是真实的：禁 USB、改 hosts、关防火墙、
> 锁鼠标、锁屏、**强制关机**。请只在快照可回滚的虚拟机中运行。

## 鸣谢

- [de4dotEx](https://github.com/GDATAAdvancedAnalytics/de4dotEx)（.NET 去混淆器/脱壳器，de4dot 分支，本样本的 .NET Reactor 壳由它剥离）
- [ILSpy / ilspycmd](https://github.com/icsharpcode/ILSpy)（反编译与 C# 还原）

## 免责声明

- 本仓库只包含重写还原后的源码与文本配置，不含原始程序二进制及版权素材。
- 原始软件版权归原开发方所有；本仓库仅对既有二进制做还原与梳理，仅供学习研究。
- 由此产生的任何后果由使用者自行承担，请遵守所在地区关于计算机软件管理的法律规定。

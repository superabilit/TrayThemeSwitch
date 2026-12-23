# TrayThemeSwitch

在 Windows 系统托盘单击图标，同时切换系统和应用的深浅色模式。使用 C# 和 .NET Framework 编写，无需联网或安装第三方依赖。

| 当前模式 | 托盘图标 | 单击后 |
| --- | --- | --- |
| 浅色 | 黑色太阳 | 切换到深色 |
| 深色 | 白色月亮 | 切换到浅色 |

## 编译和运行

在装有 .NET Framework 4.x 编译器的 Windows 上，下载并解压源码，在项目目录打开 PowerShell。

~~~powershell
.\build.cmd
.\bin\TrayThemeSwitch.exe
~~~

图标可能位于任务栏的隐藏图标区。右键可以打开颜色设置、切换开机自启或退出。首次运行默认不添加自启。如需登录后自动运行，先将可执行文件放在固定位置，再勾选“开机自启”。

## 工作方式

程序读取当前用户的系统模式，并在单击时将注册表 HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize 下的 AppsUseLightTheme 和 SystemUsesLightTheme 设为同一模式，再通知应用刷新。如果原本使用不同的系统和应用颜色，切换后两者会统一。可在 Windows 设置 → 个性化 → 颜色中恢复自定义组合。

在 Windows 11 上测试过 Chrome、Edge 和微信的界面切换。应用需支持并启用跟随系统，网页可能有独立配色。此工具不调整屏幕色温。

## 停用

右键取消“开机自启”即可移除当前用户启动文件夹中的 TrayThemeSwitch.lnk，然后选择“退出”。退出后保留当前主题。

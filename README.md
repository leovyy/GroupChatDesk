# GroupChatDesk

Windows x64 群聊接待工作台。项目包含桌面界面、独立窗口采集、身份消歧、多群调度、模型请求、资料检索、会话记忆、成长记录、媒体处理、发送回显确认及离线回放。

仓库只含源码、构建工具与测试。首次编译可直接在本机试聊，不需要服务密钥。默认预算为零，未配置业务资料的版本只提供预览。真实发送还依赖私有资料、群身份校验、预算和本机操作员开启。

## 首次构建

使用带 .NET Framework 4.8、Windows SDK 运行时元数据和 Windows UI Automation 的 Windows 10/11 x64 系统。在仓库根目录打开 64 位 PowerShell 7.4 或更高版本。构建使用系统 C# 编译器。不要求安装 Visual Studio，也不会自动下载程序。

~~~powershell
./tools/Build.ps1 -WithTests
./tools/Verify.ps1
./tools/Test-Transfer.ps1
~~~

产物位于当前用户本机应用数据下的 GroupChatDesk/Community 文件夹。打开 GroupChatDesk.exe 后进入「设置与试聊」。可以在可执行文件旁新建 UTF-8 的 library.jsonl。每行是一个 JSON 对象，title 和 text 都是必填的非空字符串。标题经规范化后必须唯一。无需提供示例资料即可启动。

## 源码结构

| 目录 | 用途 |
| --- | --- |
| src | Windows 界面、窗口适配、队列、会话检索、记忆和模型接入 |
| tests | 离线回放、模拟端口、时钟和压力测试，及独立的可选联调入口 |
| tools | 构建、迁移、资料校验、离线历史分析 |

窗口通过系统 UI Automation 和本机图像采集提供可见信息。运行状态、消息回显和身份一致性共同决定是否继续发送。昵称与头像不能证明账号身份。变更桌面客户端版本或显示缩放后，请先用非生产窗口验证。项目不包含聊天客户端、账号或授权令牌。

### 业务资料与程序分离

代码中的 LocalData 引用对应业务词表、提示词、资料校验值、界面标签及私有测试用例。Bindings.ps1 根据源码生成字段清单。空白构建使用公共界面标签和预览路径，启用完整业务路径需要与当前源码匹配的本机 profile。业务绑定只接受字符串和数字。生成的 C# 字面量、编译出的本地程序、资料目录和报告都属于私有产物。

需要启用完整音轨分析时，向 Build.ps1 的 -Dependencies 传入本机依赖目录。构建脚本会核对 NAudio 1.10、可选的 YAMNet 模型及许可证的固定摘要。未提供依赖时保留平台缩略图路径，跳过音轨分析。

### 从本机迁移包恢复

在 Git 仓库以外保管数据包和解锁文件。解锁文件应通过另一种渠道传输。不要把它们、已恢复的目录或日志上传到代码托管平台。下面的路径均为占位路径。目标父目录应已存在，目标目录应尚未创建。

~~~powershell
./tools/Restore-Profile.ps1 -Bundle D:\Transfer\data.gdp -KeyFile E:\restore.key -CheckOnly
./tools/Install-Profile.ps1 -Bundle D:\Transfer\data.gdp -KeyFile E:\restore.key -Destination D:\Local\Desk -DependencyArchive D:\Transfer\dependencies.zip -Full
~~~

安装会在临时目录校验私有资料、重新绑定本机用户的记忆保护、编译并离线验收。通过后从目标目录的 app/GroupChatDesk.exe 手动启动。API 密钥、聊天客户端会话与待发队列均需留在各自设备上。只在获得相应授权后启用联网和发送。

日后修改源码后可重新构建。备份时先停止程序，确保资料不再写入。导出只读取本地 profile.inventory.json 中列出的文件，不会递归收集运行目录。

~~~powershell
./tools/Verify.ps1 -Profile D:\Local\Desk -Dependencies D:\Local\Desk\dependencies -Full
./tools/Build.ps1 -Profile D:\Local\Desk -Dependencies D:\Local\Desk\dependencies
./tools/Backup-Profile.ps1 -Profile D:\Local\Desk -Bundle D:\Transfer\next.gdp -KeyFile E:\next.key
~~~

## 验证边界

Verify.ps1 会复制允许的资料到隔离目录，再运行离线检查。它不会启动真实群聊或提交模型请求。完整回归需要留存的本地测试资料。独立联调工具与真实消息功能可能提交数据并产生费用，使用前请检查人群范围及授权。

可选的 Python 3.10+ 工具只依赖标准库。运行 python tools/library.py --help 可查看全文、分章与索引交叉检查及离线阅读器生成选项。运行 python tools/history.py --help 可查看按历史导出批次去重、风险分类、统计、离线回放及独立聚合档案生成选项。分析工具只解析受支持的 JSON 数据，不执行导出包内的脚本。运行 python -B -m unittest discover -s tests -p "test_*.py" 可验证这两个工具。

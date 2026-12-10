# SuitKing 项目状态

更新于 2026-12-10。0.1.3.0 将原生界面依赖升级到 KamiToolKit 3.0.46，从上游固定提交 `282fd169e444337a252e20e77dc54649165d866a` 以国服 API 15 独立构建。补回关闭和终结期间的标题保护，真正析构后清理窗口节点，热卸载逐帧等待原生窗口退出。双语说明、AGPL v3 依赖声明及迁移记录已更新。

既有冷启动同时检查 Daily Routines 已加载和精确 `/pdr` 已注册，60 秒后独立继续。依赖在后台初始化，原生回调在框架线程注册。原生主窗、品质转换和筹备预览已适配新版节点、关闭入口和列表。品质确认继续等待窗口完全释放，再核对实际投影台与物品。既有收纳、补齐、建立、还原、高亮和 IPC 流程保留。

国服 API 15 Release 编译通过，0 个错误。构建产生 2 条 NuGet 漏洞索引不可达的 NU1900 警告。322 项业务及国服资源检查和 34 项窗口生命周期、授权与线程时序检查通过。与版本和更新说明一致的安装包为 `dist/SuitKing-0.1.3.0.zip`。

游戏内验收交给用户更新后进行。重点核对主窗及预览反复开关、标题 X 与 Esc、开窗热重载，以及品质确认和筹备提交时原生窗口退出顺序。统一库链由协调会话同步 SuitKing 条目。逐项迁移结果见[迁移记录](docs/kamitoolkit-migration.md)。

[固定安装包](https://raw.githubusercontent.com/Momikk/SuitKing/d58d5235caf0f0df9497c3faa2198bb5cb14bc5b/dist/SuitKing-0.1.3.0.zip)来自提交 `d58d5235caf0f0df9497c3faa2198bb5cb14bc5b`。SHA-256 为 `8c1945ce3f4dc54023be7fc7bc18b5d48f1ca44d91174ae568d4ebf13fac2152`。用于同步的专用清单见 [repo.json](repo.json)。

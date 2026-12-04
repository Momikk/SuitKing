# SuitKing 项目状态

更新日期为 2026-12-04，当前修复版本为 0.1.2.2。

已从远端故障版 94c8a952a4623de2d5c8785ea11154da58951cdf 建立修复分支。原 main 的两笔未发布纯回退草案 381abfcb0e3f483d12d9ce1ec549fcb23ed7355c、a44d835b0e1fc891bb3ac5bd801850e3fb9f31af 保存在 backup/emergency-startup-revert-20261204 分支，其 0.1.2.2 草案 ZIP 不用于本次发布。

0.1.2.1 发布后用户回报热更新和冷启动均冻结在界面初始化附近。公开卫月源码的 Create<T>() 会 t.Wait() 等待异步解析，旧版在 Framework.Run 中调用整个 Toolkit 初始化，存在游戏线程等待自身调度的风险。没有动态线程栈，尚不能把这一判断当作实机冻结原因的最终证明。

本次保留基础加载后异步等待 DailyRoutines 的流程，IsLoaded 已就绪立即继续，否则最多等待 60 秒后独立初始化，手动启用直接继续。Toolkit 入口显式由 Task.Run 启动，服务解析使用 await CreateAsync<Services>().ConfigureAwait(false)，框架线程只负责原生回调和窗口操作。取消后等待已开始的解析任务完成再清理，解析失败时跳过依赖未就绪服务的清理，避免释放后仍继续初始化。

已验证 API 15 Release 构建为 0 警告、0 错误，309 项装备、国服资源及启动等待检查通过，13 项原生 UI 生命周期和服务调度检查通过。服务调度检查实际调用打包的 Toolkit 入口，用公开接口代理模拟未完成和失败的异步 DI，验证非阻塞、取消与继续等待解析收尾、ConfigureAwait(false)、失败清理及插件源码的 Task.Run / Framework.Run 边界。发布包为 dist/SuitKing-0.1.2.2.zip。

待验证项为游戏内真实冷启动、热更新、卸载，以及与 DailyRoutines 并发时是否还会冻结。本次仅修改并发布 SuitKing 自己的仓库。统一库链由协调会话集中更新。下一步同步修复包并对照实际启动日志中的 DR 放行原因、后台 Toolkit 启动和原生初始化完成记录。

修复包固定下载地址为 https://raw.githubusercontent.com/Momikk/SuitKing/68367c7f339bdd4b22f29e9903beda806e4138cb/dist/SuitKing-0.1.2.2.zip 。该包所在修复提交为 68367c7f339bdd4b22f29e9903beda806e4138cb，不包含任何纯回退草案提交。

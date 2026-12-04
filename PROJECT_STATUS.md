# SuitKing 项目状态

更新日期为 2026-12-04，当前版本为 0.1.2.1。

已完成冷启动加载顺序调整。Boot 加载先结束基础加载，在后台通过 Dalamud API 15 的 InstalledPlugins / IsLoaded 观察 DailyRoutines。已加载时立即继续，否则最多等待 60 秒后独立初始化。手动启用保持直接初始化。

KamiToolKit、高亮回调、原生窗口、交付控制器、命令、UI 回调、Framework 更新及 IPC 统一延后。初始化任务只启动一次，卸载时取消等待并等待任务退出，再清理窗口与回调。随插件打包的 KamiToolKit 已增加取消检查，配置读取结束后若已取消便跳过后续原生回调注册。既有游戏及窗口就绪检查保留。

验证结果为 API 15 Release 构建 0 警告、0 错误，309 项装备、国服资源及启动等待检查通过，4 项原生 UI 生命周期检查通过。启动检查覆盖立即就绪、等待中就绪、截止放行、剩余等待预算以及卸载取消。安装包路径为 dist/SuitKing-0.1.2.1.zip，版本与双语更新说明通过包内核验。

游戏内冷启动并发、手动启用和卸载兼容性仍待验证。本次未操作游戏、修改 DailyRoutines 或游戏设置。Information 日志记录 basic load complete、native initialization released 的放行原因和 native initialization complete，可用于后续实机对照。

本次仅向 SuitKing 自己的 GitHub 仓库发布，统一库链 DalamudPlugins 由协调会话集中更新。下一步同步库链并核对实际冷启动日志。

# SuitKing 项目状态

更新日期为 2026-12-04，当前版本为 0.1.2.3，基于异步 Toolkit 修复版 3bbef1a815a3866fe1edf795b2dc5ff16d3f103c。

冷启动先完成基础加载，再要求 DailyRoutines IsLoaded 与公开命令表的精确 /pdr 同时就绪才提前放行。最终等待上限为 60 秒，超时独立继续，日志区别记录就绪或超时。命令注册表仅用于只读存在性检查。

Boot 延后任务使用本插件生命周期 CTS，进入启动前尊重已取消的调用，但基础加载完成后不继承加载阶段超时令牌。手动启用保留链接取消行为并直接初始化。0.1.2.2 的后台 Toolkit、异步 CreateAsync、框架线程原生窗口注册和卸载清理均保留。

已通过 API 15 Release 构建，0 警告、0 错误。322 项业务及等待检查、13 项 UI 生命周期和服务调度检查通过，合计 335 项。测试覆盖错误放行、精确命令、延迟注册、59 秒与 60 秒截止、加载超时令牌与卸载取消、手动令牌路径。安装包为 dist/SuitKing-0.1.2.3.zip。

新的游戏内真实冷启动与命令注册时序仍待实测。本次仅发布 SuitKing 自己的 GitHub 仓库，统一库链交由协调会话更新。应急回退草案仍保存在 backup/emergency-startup-revert-20261204，其历史 ZIP 不用于本次发布。

固定安装包为 https://raw.githubusercontent.com/Momikk/SuitKing/47b7c9945bbd67a80b11f65fd112cb999eae052c/dist/SuitKing-0.1.2.3.zip 。

<p align="center">
  <img src="images/icon.png" alt="套装之王图标" width="128" />
</p>

<h1 align="center">套装之王 SuitKing</h1>

<p align="center">用于整理 FFXIV 幻化套装、把装备存入收藏柜的 Dalamud 插件。</p>

<p align="center"><strong>当前版本：0.1.2.3</strong></p>

<p align="center">
  <a href="CHANGELOG.md">查看更新记录</a> · <a href="docs/ipc.md">插件联动 IPC</a>
</p>

## 当前功能

- 自动补齐投影台套装装备
- 自动创建投影台套装
- 自动将装备存入收藏柜
- 自动提交大国联军筹备稀有品

输入 `/sking` 或 `/suitking` 可开关窗口。

补齐和创建套装会消耗幻象棱晶。收藏柜需切到「存入」界面，收录数据尚未加载时请先打开一次收藏柜。筹备稀有品需先生成预览，确认提交后会消耗装备。HQ 降为 NQ 后无法恢复。停止后，已经提交的操作仍可能完成。

## 安装方法

1. 输入 `/xlsettings`，进入 **插件 → 第三方插件**。
2. 添加以下库链，勾选启用并保存：

   ```text
   https://raw.githubusercontent.com/Momikk/DalamudPlugins/main/pluginmaster.json
   ```

3. 输入 `/xlplugins`，搜索 **套装之王** 或 **SuitKing**，安装并启用。

## 问题反馈

如果你在使用中遇到问题，欢迎到 [GitHub Issues](https://github.com/Momikk/SuitKing/issues) 提交反馈。

## 项目声明

套装之王是免费、开源的社区第三方插件，与 SQUARE ENIX、盛趣游戏及《最终幻想 XIV》官方无附属关系。

## 开源许可证

Copyright (C) 2026 Momikk。

本项目采用 **GNU Affero General Public License v3.0（AGPL-3.0-only）** 授权，完整条款见 [LICENSE](LICENSE)。

原生 UI 使用 MIT 授权的 KamiToolKit，版权与修改说明见 [第三方声明](THIRD-PARTY-NOTICES.md)。

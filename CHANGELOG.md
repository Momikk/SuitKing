# 更新记录

## 0.1.3.1 — 2026-12-11

· 修复筹备稀有品预览将可提交装备误判为不可提交的问题。

### English

· Fix Expert Delivery previews incorrectly rejecting eligible gear.

## 0.1.3.0 — 2026-12-10

· 更新原生界面组件。<br>
· 改善窗口反复开关和插件热重载时的稳定性。

### English

· Update the native interface components.<br>
· Improve stability when reopening windows or reloading the plugin.

## 0.1.2.3 — 2026-12-04

· 启动时等 Daily Routines 就绪再加载界面

### English

· Wait for Daily Routines to be ready before loading the plugin UI at startup.

## 0.1.2.2 — 2026-12-04

· 修复插件加载时可能卡住游戏的问题

### English

· Fix a potential game freeze during plugin loading.

## 0.1.2.1 — 2026-12-04

· 启动时最多等待 Daily Routines 60 秒再加载界面。

### English

· Wait up to 60 seconds for Daily Routines before loading the interface at startup.

## 0.1.2.0 — 2026-11-17

· 新增插件IPC

### English

· Add plugin IPC.

## 0.1.1.3 — 2026-11-17

· 新增插件IPC

### English

· Add plugin IPC.

## 0.1.1.2 — 2026-10-30

· 修复筹备预览挡住 HQ 奖励窗口的问题。<br>
· 提交时收起预览，结束后自动恢复。<br>
· 可在游戏窗口停止提交。

### English

· Fix the preview blocking the HQ reward window during Expert Delivery.<br>
· Hide the preview during deliveries and restore it afterward.<br>
· Stop deliveries from the game window.

## 0.1.1.1 — 2026-10-30

· 没有可补齐的装备时，将「自动补齐」按钮置灰。<br>
· 确认 HQ 筹备时核对待提交的装备。

### English

· Disable Auto Complete when there is no eligible equipment.<br>
· Verify the selected item when confirming HQ Expert Delivery.

## 0.1.1.0 — 2026-10-30

· 连续筹备稀有品的修复已通过实机验证。

### English

· Verified the consecutive Expert Delivery fix in game.

## 0.1.0.36 — 2026-10-29

· 修复连续筹备时选错装备和卡在奖励窗口的问题。

### English

· Fix incorrect gear selection and stuck reward windows during consecutive Expert Deliveries.

## 0.1.0.35 — 2026-10-29

· 修复筹备时点击「提交」误开物品右键菜单的问题。

### English

· Fix Submit opening the item context menu during Expert Delivery.

## 0.1.0.34 — 2026-10-29

· 修复筹备时因列表未更新而选错装备或中断的问题。<br>
· 减少筹备提交前的滚动和等待。

### English

· Fix incorrect item selection or interrupted deliveries when the list is out of date.<br>
· Reduce scrolling and waiting before submitting items for delivery.

## 0.1.0.33 — 2026-10-29

· 没有品质冲突时禁用「冲突转 NQ」。<br>
· 修复连续筹备时选错装备行的问题。

### English

· Disable HQ-to-NQ conversion when there are no quality conflicts.<br>
· Fix incorrect item selection during consecutive Expert Deliveries.

## 0.1.0.32 — 2026-10-27

· 完善日志系统

### English

· Improve logging.

## 0.1.0.31 — 2026-10-26

· 调整筹备确认操作，补充卡住时的日志。

### English

· Adjust Expert Delivery confirmations and add logs for stalled deliveries.

## 0.1.0.30 — 2026-10-25

· 连续筹备时等待装备列表刷新后再继续。<br>
· 明确奖励页与待提交装备不匹配时的提示。

### English

· Wait for the gear list to refresh between consecutive deliveries.<br>
· Show a clearer message when the reward window does not match the selected item.

## 0.1.0.29 — 2026-10-25

· 修复筹备时找不到待提交装备的问题。

### English

· Fix Expert Delivery failing to find the selected item.

## 0.1.0.28 — 2026-10-25

· 上线自动筹备稀有品功能

### English

· Add automatic gear turn-ins for Expert Delivery.

## 0.1.0.27 — 2026-10-25

· 新增筹备稀有品预览

### English

· Add an Expert Delivery preview.

## 0.1.0.26 — 2026-10-23

· 自动补齐时，同一套的缺件会一起存入

### English

· Store missing pieces from the same outfit together when using Auto Complete.

## 0.1.0.25 — 2026-10-18

· 转 NQ 时自动关闭投影台，降级后重新打开并存回套装。

### English

· Close the glamour dresser for HQ-to-NQ conversion, then reopen it to store the outfit.

## 0.1.0.24 — 2026-10-18

· 修复转 NQ 时卡在降低品质确认的问题。<br>
· 缩小品质处理预览，减少留白。

### English

· Fix HQ-to-NQ conversion getting stuck on the confirmation dialog.<br>
· Make the quality conversion preview smaller.

## 0.1.0.23 — 2026-10-18

· 处理品质冲突时改用游戏窗口取出装备。

### English

· Retrieve gear with quality conflicts through the game’s own windows.

## 0.1.0.22 — 2026-10-17

· 修复再次打开「冲突转 NQ」预览时报错的问题。

### English

· Fix an error when reopening the HQ-to-NQ preview.

## 0.1.0.21 — 2026-10-17

· 调整「冲突转 NQ」取出装备的时机。<br>
· 修正品质转换失败的提示并补充日志。

### English

· Adjust when HQ-to-NQ conversion retrieves gear.<br>
· Correct quality conversion failure messages and add logs.

## 0.1.0.20 — 2026-10-17

· 修复「建立套装」和转 NQ 后无法存入装备的问题。

### English

· Fix gear failing to store when creating an outfit or after HQ-to-NQ conversion.

## 0.1.0.19 — 2026-10-17

· 新增「建立套装」按钮，运行中可停止。

### English

· Add a Create Outfit button with a stop option.

## 0.1.0.18 — 2026-10-17

· 修复 HQ 和 NQ 不一致的装备仍被列为「可补齐」的问题。<br>
· 新增「冲突转 NQ」，确认后降品质并存回套装。

### English

· Fix gear with mismatched quality being marked as completable.<br>
· Add HQ-to-NQ conversion to lower the quality of conflicting gear and store it back after confirmation.

## 0.1.0.17 — 2026-10-17

· 修复收藏柜已打开时仍无法一键存入的问题。

### English

· Fix one-click armoire storage failing when the armoire is already open.

## 0.1.0.16 — 2026-10-17

· 新增「可存收藏柜」状态，提示先处理可收纳装备。<br>
· 打开收藏柜时显示待收纳装备，支持一键存入和中途停止。<br>
· 批量存入跳过正在穿戴或已登记到配装的装备，以及重复副本。<br>
· 收藏柜资料加载前显示「待确认」。

### English

· Add a “Can store in armoire” status to help identify gear to store first.<br>
· Show gear ready to store when the armoire opens, with one-click storage and a stop option.<br>
· Skip equipped gear, gear saved to gearsets, and duplicate copies when storing items in batches.<br>
· Show “Pending” until armoire data loads.

## 0.1.0.15 — 2026-10-14

· 精简 README。<br>
· 修复打开投影台或自动补齐后，被过滤的装备短暂出现的问题。<br>
· 加载装备资料时保留上一份完整列表，自动补齐会等过滤完成。<br>
· 修正首次打开时空列表的提示。

### English

· Simplify the README.<br>
· Fix filtered gear briefly reappearing when opening the glamour dresser or after Auto Complete.<br>
· Keep the last complete list while gear data loads, and let Auto Complete wait for filtering to finish.<br>
· Correct the empty-list message on first opening.

## 0.1.0.14 — 2026-10-14

· 自动补齐会在最终确认时勾选「套装幻影化」并确认。<br>
· 等待当前装备存入套装后再处理下一件。

### English

· Have Auto Complete select Store as Outfit Glamour and accept the final confirmation.<br>
· Wait for the current piece to be stored before processing the next.

## 0.1.0.13 — 2026-10-14

· 修复自动补齐无法识别「并入已有套装」确认窗的问题。<br>
· 分别提示确认窗识别和按钮点击失败，并记录日志。

### English

· Fix Auto Complete failing to recognize the confirmation for merging gear into an existing outfit.<br>
· Report dialog recognition and click failures separately, with details in the log.

## 0.1.0.12 — 2026-10-14

· 修复自动补齐在确认并入已有套装前提前停止的问题。<br>
· 确认只点击一次，等确认窗口关闭后再继续。

### English

· Fix Auto Complete stopping before the prompt to merge into an existing outfit.<br>
· Accept the confirmation once and wait for the window to close before continuing.

## 0.1.0.11 — 2026-10-14

· 新增「自动补齐」，批量存入过滤结果中可补齐的装备。<br>
· 运行中可查看进度并停止后续操作。<br>
· 补齐消耗幻象棱晶，材料不足时停止，跳过需要修理的装备。<br>
· 一件装备可补多套时，由游戏选择目标套装。

### English

· Add Auto Complete to store eligible items from the filtered list in batches.<br>
· Show progress and let players stop further actions while the batch runs.<br>
· Auto Complete uses glamour prisms, stops when they run out, and skips gear that needs repair.<br>
· The game selects the target outfit when a piece belongs to more than one.

## 0.1.0.10 — 2026-10-14

· 修复装备图标过大，越过分隔线并遮挡名称的问题。

### English

· Fix oversized gear icons drawing past row dividers and covering item names.

## 0.1.0.9 — 2026-10-14

· 将主窗口改为游戏原生界面。<br>
· 缩短装备列表行距，鼠标悬停可查看完整名称。<br>
· 将过滤开关移到左侧，名称统一为「隐去套装中的物品」。<br>
· 安装包加入原生界面依赖及 MIT 许可证。

### English

· Switch the main window to the game’s native UI.<br>
· Make gear rows more compact and show full names on hover.<br>
· Move the gearset filter to the left and match its Chinese label to the game.<br>
· Include the native UI dependency and its MIT license in the download.

## 0.1.0.8 — 2026-10-14

· 点击标签切换分类，打开时默认显示「可补齐」。<br>
· 将装备列表分成五列，并按部位分组。<br>
· 精简窗口，移除搜索和手动刷新。<br>
· 在游戏的「幻影化」列表中标红可补齐的装备。

### English

· Switch categories with tabs and open on Completable by default.<br>
· Show gear in five columns and group it by equipment slot.<br>
· Simplify the window and remove search and manual refresh.<br>
· Highlight eligible gear in red in the game’s glamour selection list.

## 0.1.0.7 — 2026-10-14

· 新增「已保存相同套装」「可补齐现有套装」和「尚未建立套装」三种状态。<br>
· 支持按状态筛选并显示分类数量，悬停可查看套装详情。<br>
· 装备资料未加载时显示「待确认」。

### English

· Add three statuses: matching outfit stored, existing outfit completable, and no outfit created.<br>
· Filter gear by status, show category counts, and display outfit details on hover.<br>
· Show “Pending” until gear data loads.

## 0.1.0.6 — 2026-10-14

· 新增「隐藏套装中的物品」，可过滤已登记到职业配装的装备。<br>
· 显示过滤后及隐藏的数量，并保存过滤设置。<br>
· 过滤可与名称搜索一同使用。

### English

· Add a checkbox to hide gear assigned to saved gearsets.<br>
· Show visible and hidden item counts and save the filter setting.<br>
· Use the filter together with name search.

## 0.1.0.5 — 2026-10-14

· 新增套装幻影化装备列表，汇总物品栏和兵装库中的装备。<br>
· 显示装备名称、品质、位置和所属套装，相同副本分开列出。<br>
· 可以按装备或套装名称搜索，支持手动和自动刷新。<br>
· 打开投影台时显示列表，关闭投影台或切换角色时清空。

### English

· Add an outfit glamour gear list that combines your inventory and Armoury Chest.<br>
· Show item names, quality, location, and outfit, with separate entries for duplicate copies.<br>
· Search by gear or outfit name and refresh the list manually or automatically.<br>
· Show the list when the glamour dresser opens and clear it when it closes or you change characters.

## 0.1.0.4 — 2026-10-13

· 将项目名称和插件标识统一为 SuitKing。<br>
· 从旧版 `glamourking` 迁移时，先卸载旧插件，再从原库链安装 SuitKing。

### English

· Rename the project and plugin identifier to SuitKing.<br>
· To upgrade from `glamourking`, uninstall the old plugin and install SuitKing from the same repository.

## 0.1.0.3 — 2026-10-13

· 显示名称改为「套装之王 SuitKing」。<br>
· 打开插件的命令改为 `/suitking` 和 `/sking`。

### English

· Change the display name to “套装之王 SuitKing”.<br>
· Use `/suitking` or `/sking` to open the plugin.

## 0.1.0.2 — 2026-10-13

· 安装器改用中英文显示名称「幻化之王 GlamourKing」。

### English

· Show the bilingual name “幻化之王 GlamourKing” in the plugin installer.

## 0.1.0.1 — 2026-10-13

· 新增斗篷图标。

### English

· Add a cape icon.

## 0.1.0.0 — 2026-10-13

· 发布首个 Dalamud API 15 版本。<br>
· 打开投影台时显示测试窗口，关闭时收起。<br>
· 可以用 `/glamking` 开关窗口。

### English

· Release the first version for Dalamud API 15.<br>
· Show the test window when the glamour dresser opens and hide it when the dresser closes.<br>
· Toggle the window with `/glamking`.

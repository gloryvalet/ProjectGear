# ProjectGear 僵尸主题界面

[战斗定稿](00-battle-approved.png)是本套设计的基准。各 PNG 是独立的竖屏效果图，可用于核对布局和美术方向。英文沿用原工程 UI 的语言。地图关卡、进度、掉落和波次使用代表性状态，商品目录按预制件配置核对。

[界面流程总览](flow-overview.jpg) · [怪物、武器和齿轮图集](Art/README.md) · [战斗美术总览](Art/art-overview.jpg) · [换皮验收记录](换皮验收记录.md)

## 页面

| 界面 | 效果图 | Unity 来源 |
| --- | --- | --- |
| 加载 | [01](01-loading.png) | LoadingScreen |
| 普通关卡地图 | [02](02-map-normal.png) | MainScreen |
| 精英关卡地图 | [03](03-map-elite.png) | MainScreen |
| 商店 | [04](04-store.png) | StoreScreen |
| 齿轮库存 | [05](05-gear-inventory.png) | UpgradeScreen |

## 弹窗

| 界面 | 效果图 | Unity 来源 |
| --- | --- | --- |
| 设置 | [主页](06-settings.png) · [战斗](21-settings-battle.png) | SettingPopup |
| 每日任务 | [07](07-daily-task.png) | DailyTaskPopup |
| 免费宝石 | [08](08-free-gems.png) | FreeGemsPopup |
| 新手礼包 | [购买](09-starter-pack.png) · [每日领取](24-starter-claim.png) | StarterPackPopup |
| 战斗转盘 | [10](10-spin.png) | SpinPopup |
| 解锁齿轮 | [11](11-gear-unlock.png) | UnlockPopup |
| 齿轮升级 | [12](12-gear-upgrade.png) | UpgradePopup |
| 开局增益和难度 | [已解锁](13-boosters.png) · [未解锁](29-boosters-locked.png) | BuyAdsBuffPopup |
| 局内补给和开战 | [14](14-gear-up.png) | AddGearPopup |
| 双倍速礼包 | [15](15-speed-offer.png) | SellSpeedPopup |
| 确认退出战斗 | [16](16-give-up.png) | GiveUpPopup |
| 复活 | [17](17-revive.png) | RevivePopup |
| 战斗结算 | [胜利](18-victory.png) · [失败](19-defeat.png) | GameResultPopup |

## 场景内状态

| 界面 | 效果图 | Unity 来源 |
| --- | --- | --- |
| 开战介绍 | [23](23-level-intro.png) | IntroLevel |
| 首领预警 | [22](22-boss-warning.png) | IntroLevel |
| 首次战斗操作引导 | [20](20-tutorial.png) | GamePlayScene |
| 齿轮库存引导 | [26](26-upgrade-tutorial.png) | UpgradeScreen / TutUpgrade |
| 局内补给引导 | [开局](27-gear-up-tutorial-opening.png) · [支援](28-gear-up-tutorial-support.png) | AddGearPopup |

## 美术和生成基准

使用内置 ImageGen 逐张出图。统一使用定稿的深蓝金属底板、黄色护角、清晰描边和僵尸街机画风。弹窗保持来源页面可辨认，状态色用在选择、奖励、危险和装备分类上。齿轮的制作规格为每枚八齿，采用统一齿形和错相咬合。预览中的数值、图标和背景属于效果图示意，复用界面时以 Unity 数据和控件为准。

## 自审结果

- 覆盖 4 个页面预制件、13 个弹窗预制件及场景内主要引导和过场。普通与精英、主页与战斗设置、增益锁定与解锁、礼包购买与领取、胜利与失败分别有图。
- 逐张检查构图、主标题、操作入口、视觉层级和定稿色彩。核对了宝石商店六档、两档倍速奖励、局内补给四槽、免费宝石四行、转盘六扇区和设置的 HOME 显示条件。
- 返修了普通与精英地图的布局差异、遗漏的商店档位、齿轮库存的额外筛选和详情区、转盘所在场景，以及礼包示例奖励。
- 制作时用 Unity 数据绑定实际文案、价格、进度及可用状态。部分地图背景上残留精英锁图标，低亮度弹窗背景与对应全屏图有轻微生成差异。小图标的齿形仍需按八齿制作规格落地。未在 Unity 或实机中验证这些静态效果图。

<details>
<summary>ImageGen 出图提示和返修记录</summary>

Create one original full-bleed portrait 9:16 mobile game UI concept, one screen only, no phone bezel, no studio presentation. The attached approved ProjectGear zombie battle screenshot is a STYLE reference and a dimmed background only where battle is specified, never copy its entire UI onto other pages. Match precise dark navy powder-coated metal, yellow beveled corner hardware, crisp restrained outlines, white condensed bold labels, clear chrome hierarchy, cel-shaded industrial props, cartridge red, cyan ice, purple gems. Keep colors cohesive, readable clean text, sharp straight edges, balanced margins, and every screen complete. English copy deliberately follows game prefab. No fake brand or filler.

- `01-loading` LoadingScreen. Full-screen illustrated sealed city gate at dusk, a few chibi zombies beyond fence, compact ProjectGear wordmark and single 'LOADING...' progress bar near bottom.
- `02-map-normal` MainScreen Normal. Full screen top energy and gem counters plus settings; central vertical connected map path with level nodes 1 to 5, current 3 clearly selected; daily task, free gems and starter pack shortcuts on side; bottom normal/elite switch with NORMAL active, Shop and Gear shortcuts and large 'PLAY · LEVEL 3'. Map is a simplified illustrated overhead barricaded city district.
- `03-map-elite` MainScreen Elite. Full screen completely matching MainScreen system: top energy and gem counters plus settings; a vertical connected map path with level nodes 1 to 5, selected level 3; daily tasks/free gems/starter pack shortcuts; Shop, Gear, NORMAL/ELITE with ELITE active and one 'PLAY · LEVEL 3' button. Same city district map with red-orange hazard accents for elite mode.
- `04-store` StoreScreen full portrait. Back and STORE at top and the energy/gem currencies. Speed perks 1.5× and 2× in two horizontal rows or paired cards, each displaying bonus gems and price or Owned; below GEMS section with 4 illustrated gem pack purchase tiles. Plain retail game overlay with no added product categories.
- `05-gear-inventory` UpgradeScreen full portrait. Back arrow, title GEAR, energy and gems strip. Scrollable multi-column gear inventory with weapon type, core, and transmission gears; clearly distinguish locked slots, fragment progress, upgrades ready and MAX. All visible gear wheel silhouettes exactly eight chunky teeth. Use blue freeze, red ammo, purple rocket and yellow power classification.
- `07-daily-task` DailyTaskPopup over dimmed main map. Title DAILY TASK, three stacked task rows with zombie or wave icons, count progress and gemstone reward. Example task 'Defeat 50 zombies' 50/50 and CLAIM; two incomplete rows with GO. Close X.
- `08-free-gems` FreeGemsPopup over dimmed level map. Title FREE GEMS, four separate reward rows each with purple gem reward 5 and green FREE button with small play icon; quiet 'NO, THANKS' footer.
- `09-starter-pack` StarterPackPopup over dimmed level map. STARTER PACK, three day reward rows DAY 1, DAY 2, DAY 3 showing artillery modules, gems and coins, 'Remove forced ads', one $0.99 purchase button and NO, THANKS.
- `10-spin` SpinPopup over dimmed level map. Steel-rimmed circular six-section reward wheel with pointer, purple gems and coins and small 10 min speed rewards, prominent SPIN button below, small close X. Full screen capture with centered modal.
- `11-gear-unlock` UnlockPopup over dimmed GEAR inventory. Header UNLOCK GEAR, central 8-tooth gold coin gear, fragment progress 10/20, text COIN GEAR and one UNLOCK action, close X.
- `12-gear-upgrade` UpgradePopup over dimmed GEAR inventory. Header UPGRADE GEAR, central gold 8-tooth coin gear, COIN GEAR, progress and clean stat row 'Shield 10 +3', material cost and one UPGRADE action, dismiss X.
- `13-boosters` BuyAdsBuffPopup over dimmed main map. Header BOOSTER, difficulty selector NORMAL HARD VERY HARD with NORMAL active, 3 boost tiles HP +50%, DMG +50%, SPEED +50%, each ACTIVATE with play icon, prominent START action. Locked difficulty treatments as secondary.
- `14-gear-up` AddGearPopup on top of dimmed reference battle, retain a visibly recognizable board behind. Header GEAR UP, four compact purchase offer slots with original turret or eight-tooth gear, prices 50 each with one showing SOLD, bottom controls REFRESH with 5 coin cost, ad refresh and BATTLE. No extra shop categories.
- `15-speed-offer` SellSpeedPopup over dimmed battle. Header X2 SPEED, large double-arrow speed icon, increases game speed by 2×, 500 bonus gems, one $0.99 CTA and subtle NO, THANKS.
- `16-give-up` GiveUpPopup over dimmed reference battle, title GIVE UP?, current round 3/10 and reward preview 20 coins, gray QUIT and brighter RESUME. No additional buttons.
- `17-revive` RevivePopup over dimmed reference battle. Title REVIVE!, illustrated emergency core recharging, short 'Clear the street and revive!' copy, cost 5 purple gems, primary REVIVE and secondary NO, THANKS.
- `18-victory` GameResultPopup victory over dimmed reference battle. Header VICTORY, ROUND 10/10, coin and gem rewards, prominent CLAIM, small video claim option and NO, THANKS. Warm bright metallic result banner, keep familiar industrial styling.
- `19-defeat` GameResultPopup defeat over dimmed reference battle. Header DEFEAT, ROUND 3/10, modest coin reward 20, prominent CLAIM and video claim option, NO, THANKS. A restrained rust red status accent and damaged barricade crest, same UI construction as victory.
- `20-tutorial` Actual first battle tutorial state, full portrait image based on supplied battle screen. Dim the background slightly, leave the six-column gear area identifiable. Brightly emphasize only the yellow 8-tooth core gear and an empty adjacent placement point, a clean white cartoon hand demonstrating drag, and a compact hint 'Drag the core gear onto the board.' Preserve the approved battle layout, no extra chrome or controls.
- `21-settings-battle` SettingPopup in battle only, use Image 1 exact dimmed battle backdrop. Small clean centered modal SETTINGS; SOUND and MUSIC switches, a HOME button and small close X.
- `22-boss-warning` IntroLevel boss warning overlay. Base full portrait battle is Image 1; preserve street, exact gear layout, HUD visible through dark red dim treatment; one crisp center warning ribbon reading BOSS WARNING, one triangular hazard icon, no buttons or extra text.
- `23-level-intro` IntroLevel starting overlay. Base full portrait battle is Image 1; use dimmed dark blue translucent overlay with a modest central original industrial badge reading LEVEL 3 and NORMAL to introduce the incoming battle. No button, no invented game functions and keep street and gear board readable as context.
- `24-starter-claim` StarterPackPopup already bought and today's reward available. Dimmed map behind, small centered STARTER PACK popup, three DAY 1 to DAY 3 reward rows, Day 2 highlighted with 50 gems and 500 coins, prominent CLAIM action and close X, no price or buy button.
- `06-settings` SettingPopup on main map, no HOME button on this state. Dimmed Image 2 main map. Small centered modal title SETTINGS, two clean SOUND and MUSIC rows each with on or off switch, small X in corner. No other action rows. Keep underlying MainScreen recognizable.
- `26-upgrade-tutorial` Tutorial on UpgradeScreen gear inventory from Image 2. Spotlight first cyan ice gear card, white cartoon guide hand pointing toward the card, surrounding cards dim, compact hint 'Select the ice gear.' No new nav or popups. All cogs are eight teeth.

复审后的主要调整

- `03-map-elite` Use this exact main map mockup as edit target. Keep all existing layout, buildings, button positions, shortcut arrangement, currencies and normal/elite switch unchanged. Show Elite selected instead of Normal, convert selection cyan to warm orange-red, remove Elite lock, leave Normal available but inactive. Keep the same layout and geography and exactly same level nodes positions.
- `04-store` Polish the attached full portrait shop and correct catalog to the actual prefab. Exactly two speed perks, 1.5× with bonus 100 gems and 2× bonus 500 gems. Use BUY rather than an unverified speed price. No background from a combat screen, use subtle navy workshop background. GEMS grid must show exactly six tiles in two columns, three rows, in order: 50 $0.99, 200 $1.99, 500 $2.99, 1200 $3.99, 3000 $9.99, 10000 $29.99. These are the actual prefab default values. Keep app-wide nav and currency header, and tool badge footer. Clear legible numbers, show all six at once in this visual concept.
- `10-spin` Keep image 2's wheel appearance but put it over the dimmed battle screenshot from image 1: real SpinPopup is in battle. Six equal sectors, alternating purple gems values 50, 500, 500 with clearly distinguished HP, DMG, SPEED temporary power icons, no time text because preview data and placeholder conflict. Single SPIN button, no close X because core prefab has only spin.
- `09-starter-pack` Use image 2 exact modal and dimmed map structure but correct actual starter reward preview: Day 1 three temporary boost icons HP, DMG, SPEED; Day 2 50 gems and 500 coins; Day 3 100 gems and 1000 coins. Keep Remove Forced Ads and $0.99 and dismiss treatment. No invented reward quantities.
- `26-upgrade-tutorial` Use image 2 with its exact clean 3-column gear inventory. Add only tutorial treatment: dim outside the first ice gear, clearly illuminate that card, and add one white glove pointer nearby. No other navigation, no details sheet, no filter tabs, no extra text. Preserve the reference card layout.
- `27-gear-up-tutorial-opening` Gear Up tutorial during first battle over the approved battle background. Four offer slots in the Gear Up popup. A white cartoon glove points at the yellow eight-tooth core gear offer, while the remaining offers are dimmed. Keep the Battle button and existing shop layout readable. A compact hint 'Pick the core gear' only.
- `28-gear-up-tutorial-support` Gear Up tutorial at the support gear step, over recognizable approved battle background. Four distinctive offer slots in Gear Up panel. A white cartoon glove highlights one silver eight-tooth support gear, the rest of the other slots dimmed. Keep Refresh and Battle UI, compact hint 'Pick a support gear'. No invented navigation.
- `11-gear-unlock` Rebuild exact dimmed full-screen background from image 1. Put the crisp UNLOCK GEAR modal from image 2 on top. Eight-tooth coin gear, COIN GEAR, progress 10/20, UNLOCK CTA and X. Image 1 inventory must be the sole background, with its precise three-column layout and no added detail footer.
- `12-gear-upgrade` Rebuild exact dimmed full-screen background from image 1. Put UPGRADE GEAR modal from image 2 on top, with 8-tooth coin gear, COIN GEAR, fragment cost 12/20, SHIELD 10 +3, UPGRADE CTA and X. Image 1 inventory must be the sole background, its precise three-column layout with no detail footer.
- `13-boosters` Edit booster modal as approved style. Actual selected level is Level 5 for unlocked example, and current difficulty NORMAL is a small read-only badge, no difficulty tabs or other difficulty buttons. Keep three equal active boost cards HP +50%, DMG +50%, SPEED +50% each with activate video button and START below. Keep existing centered overlay and dimmed map.
- `29-boosters-locked` Booster modal locked state on the same map background. Header BOOSTER, small LEVEL 3 and NORMAL read-only badges. Three boost tiles HP +50%, DMG +50%, and SPEED +50% dimmed without active buttons, one lock and clear 'UNLOCK AT LEVEL 5' notice. START stays active at bottom. No difficulty switch or extra labels.
- `15-speed-offer` Edit this polished double speed popup. Keep exact layout and styling except add a clear secondary 'WATCH AD' control beside or below the $0.99 action, small play icon. Retain 2×, 500 bonus gems, and no thanks. Preserve exact battle HUD and recognizable dimmed playfield.
- `24-starter-claim` Same starter-pack modal as attached with same three days and rewards. This is already owned and Day 2 available, highlight only Day 2 50 gems and 500 coins, Day 1 three boosts checked, Day 3 100 gems and 1000 coins stays locked. Replace price and remove-forced-ads offer with one CLAIM button. Keep close X and exact backdrop.
- `05-gear-inventory` Remove filter tabs and the large detail panel. Use the actual three-column inventory with energy, gems, back, locked, progress, ready and MAX states.

</details>


## Unity 换皮验收

分支 `Gear-vs-Zombie`，原工程对照版本 `d388eb8e3c336a8718ca72eb1841e78089bf5768`。在 Unity 2022.3.62f3 中运行，Android 预览用 arm64、1.1.0 和测试包名 `com.projectgear.game.preview`。

- 对照原版的主页、开局增益、补给和战斗棋盘。保留了下半屏的六列武器槽、棋盘和拖拽路径，街道、僵尸、八齿齿轮和机甲面板换成定稿风格。商店沿用实际运行的三列宝石卡片。首次开战期间仍会按原流程锁定部分控件。
- Editor Play Mode 验证了启动、入场、持续位移、暂停与继续、冰冻与解冻、防线扣血、堡垒召出三只子体、两次分裂和胜利弹窗。[验收日志](../../Logs/Zombie-Unity-PlayMode-Final.log)
- Android 20:9 模拟器实际验证了主页、商店、开局增益、拖放核心与武器、开战和支援拖放。[主页](../../Logs/Zombie-QA-Final-Startup.png) · [商店](../../Logs/Zombie-QA-Final-Store.png) · [原版棋盘](../../Logs/Zombie-QA-Original-Board.png) · [换皮战斗](../../Logs/Zombie-QA-Final-LiveBattle.png)
- 透明角色和武器图已接入运行时。堡垒召唤光环使用换皮素材。2026-12-07，8 种武器原版攻击特效和原版冻结覆盖层经 Android 实战复核定稿，详见[攻击特效定稿](Art/README.md#攻击特效定稿)。四种 Boss 均有造型映射，未在 Android 上逐一打到。设备性能、全部弹窗状态及正式支付广告流程未作为本次通过项。

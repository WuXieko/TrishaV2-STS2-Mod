# TrishaV2 - Slay the Spire 2 Mod

> A fan-made character mod porting Teresa (Trisha) from Chrono Ark into Slay the Spire 2.
>
> 一个将超时空方舟（Chrono Ark）中的特丽莎（Teresa）移植到杀戮尖塔2的同人角色Mod。

---

## Character Overview | 角色概览

**Teresa (Trisha)** is a shadow assassin from the Chrono Ark Investigation Team. Her playstyle revolves around accumulating **Shadow Stacks** through rapid card play, building up **Critical Rate**, and unleashing devastating burst damage.

**特丽莎（Teresa）** 是超时空方舟调查团的暗影刺客。她的玩法围绕高频出牌积累**影子分身**层数、提升**暴击率**、触发免费爆发为核心战斗手段。

### Base Stats | 基础属性

| Attribute | Value | 属性 | 数值 |
|-----------|-------|------|------|
| Starting HP | 66 | 初始生命值 | 66 |
| Starting Gold | 99 | 初始金币 | 99 |
| Energy per Turn | 3 | 每回合能量 | 3 |

---

## Core Mechanic | 核心机制

### Shadow Stacks | 影子分身

- Every card played grants **1 Shadow Stack** (max 5).
- At **5 stacks**, the next card played costs **0 energy**, then stacks reset to 0.
- **Critical Rate** equals Shadow Stack count × 2%. Attacks have a corresponding chance to deal **150% damage**.
- Shadow Stacks **persist between combats**.

- 每打出1张牌获得**1层影子分身**（上限5层）。
- 叠满**5层**时，下一张牌费用变为0，打出后层数清零。
- **暴击率**等于影子分身层数×2%，攻击牌有对应概率造成**150%**伤害。
- 影子分身层数**战斗间保留**。

---

## Relics | 遗物

### Shadow Clone | 影子分身（起始遗物）
*"Silence, focus, then strike. | 沉默，专注，然后出击。"*

The core relic that powers Trisha's entire kit. Tracks Shadow Stacks and grants free card plays at max stacks.

特丽莎核心机制的载体，追踪影子分身层数并在满层时触发免费出牌。

### Endless Sheath | 无尽刀鞘
Critical damage increased by 25% (Crits deal **175%** damage instead of 150%).

暴击伤害提高25%（暴击时造成**175%**伤害）。

### Magic Strawberry | 魔法草莓
Gain 5% Critical Rate at the start of combat.

战斗开始时获得5%暴击率。

### Refrigerator | 冰箱
When you have 0 cards in hand and 0 energy, recover 3 energy and draw 3 cards. Triggers once per combat.

当手牌为0且法力为0时，恢复3点能量并抽3张牌，每场战斗仅触发一次。

---

## Card Pool Highlights | 特色卡牌

### Starter Cards | 起始牌组
- **Shadow Strike / 暗影斩** — Deals damage and permanently increases Crit Rate by 5%. Returns to hand if played first this turn.

### Common Cards | 白卡
- **Phantom Strike / 魅影突击** — Damage + Weak + Crit Rate boost.
- **Probe / 试探** — 0-cost attack that draws a card on Crit.
- **Shadow Blade Sweep / 影刃横扫** — AoE attack boosted by Shadow Stacks.

### Uncommon Cards | 蓝卡
- **Shadow Assault / 影袭** — Guaranteed Crit if it's the only Attack in hand.
- **Killing Intent / 杀意迸发** — Massively boost Crit Rate for one turn.
- **Heartpiercer / 扎心** — Deals damage whenever your Crit Rate changes this turn.
- **Shadow Step / 暗影步** — Permanently gain Crit Rate for this combat.

### Rare Cards | 金卡
- **Shadow Sword Dance / 暗影剑舞** — Multi-hit attack that builds Shadow Stacks with each hit.
- **Extreme Killing Intent / 极限杀意** — Convert excess Crit Rate overflow into Strength.
- **Lethal Echo / 致命回响** — Draw a card every time you Crit.
- **Pyre / 火刑架** — Apply Vulnerable + Weak to all enemies and gain Crit Rate.

---

## Installation | 安装方法

1. Download the latest release from the [Releases](https://github.com/WuXieKo/TrishaV2-STS2-Mod/releases) page.
2. Extract and copy the `TrishaV2` folder into your STS2 mods directory:
   ```
   <SteamLibrary>\steamapps\common\Slay the Spire 2\mods\
   ```
3. Launch the game and enable the mod from the mod menu.

---

1. 从 [Releases](https://github.com/WuXieKo/TrishaV2-STS2-Mod/releases) 页面下载最新版本。
2. 解压后将 `TrishaV2` 文件夹复制到 STS2 的 mods 目录：
   ```
   <Steam库路径>\steamapps\common\Slay the Spire 2\mods\
   ```
3. 启动游戏，在 Mod 菜单中启用。

---

## Requirements | 依赖

- Slay the Spire 2 (Early Access)
- [BaseLib](https://github.com/Alchyr/BaseLib) by Alchyr

---

## Build from Source | 从源码构建

```powershell
git clone https://github.com/WuXieKo/TrishaV2-STS2-Mod.git
cd TrishaV2-STS2-Mod
# 配置 local.props（填写你本地的游戏路径和 Godot 路径）
dotnet publish
```

---

## Credits | 鸣谢

- **Chrono Ark** by Hyung_12 — Original character design of Teresa / 特丽莎角色原型
- **Alchyr** — BaseLib framework for STS2 modding
- **AgentTheSpire** — AI-assisted mod development tool / AI辅助Mod开发工具

---

## License | 许可

This is a fan-made mod for non-commercial purposes. All original Chrono Ark character designs belong to their respective owners.

本项目为非商业同人作品，超时空方舟原版角色设计版权归原作者所有。
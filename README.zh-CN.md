# BackFlash Shooter

[English](README.md) · **简体中文**

**v1.1.0** · Windows x64 · Unity 2022.3 LTS · C# · Sidney Studio

在同一轮训练里练习瞄准和背闪。击中黄色靶球后，它会换个位置。看到红色光球从墙边飞出时，在它爆开前转开视角，再回头寻找下一个目标。画面实时显示得分、射击次数、命中次数、命中率和背闪成功率。

**[观看 v1.1.0 实机演示](docs/videos/backflash-gameplay.mp4?raw=true)** · 26 秒 · 1080p · 60 FPS · 游戏原声

**闪光提示**　视频和游戏中会出现短暂的全屏白光。

[![训练成绩为 2500 分，射击 23 次、命中 21 次，背闪成功率 66.67%](docs/images/training-stats.png)](docs/videos/backflash-gameplay.mp4?raw=true)

## 计分规则

| 操作 | 得分 | 统计方式 |
| --- | ---: | --- |
| 击中黄色靶球 | +100 | 命中率 = 命中次数 ÷ 射击次数 |
| 成功背闪 | +200 | 背闪成功率 = 成功背闪次数 ÷ 已爆开的闪光次数 |

闪光爆开时，视线与光球方向的夹角需**大于 45°** 才算成功背闪。两项百分比初始均为零。按 **R** 可在靶场内清空得分和统计数据。

<details>
<summary>主菜单与训练场</summary>

![主菜单](docs/images/main-menu.png)
![训练开始时的靶场](docs/images/practice-range.png)

</details>

## 开始练习

从 [Releases](https://github.com/SidneyZheng/BackFlash_Shooter/releases) 选择 Windows 版本，完整解压后运行 **BackFlash Shooter.exe**。点击 **Start Game** 进入训练场。

| 输入 | v1.1.0 操作 |
| --- | --- |
| W / A / S / D | 移动 |
| 鼠标 | 转动视角 |
| 鼠标左键 | 射击，弹药无限 |
| R | 重置训练数据 |
| Esc | 返回主菜单，靶场音乐渐弱 |

闪光自动从左侧或右侧掩体后飞出，随机选择高位或低位爆点，共四条路线。每次爆开后，系统等待 **2–5 秒** 再发出下一颗。如果爆开时仍看向光球，画面会短暂变白。

## 训练设置

想先看清轨迹，可以调大 **Flash Speed(Time)**。它表示飞行秒数，数值越大，留给你转身的时间越长。

![设置页中的游戏配置、水平灵敏度、闪光时间和帧率开关](docs/images/settings.png)

| 设置 | 作用 |
| --- | --- |
| Game Profile | 切换 BackFlash Shooter 和 VALORANT 两套灵敏度配置 |
| Horizontal Sensitivity | 调整水平灵敏度，每套配置单独保存 |
| Flash Speed(Time) | 光球从出发到爆开的时间，单位为秒 |
| Flash Duration | 白屏逐渐消退所需的秒数 |
| Show FPS | 显示或隐藏帧率 |

灵敏度和两项闪光时间都支持拖动滑条或直接输入数字。

## 从源码运行

使用 Unity Hub 打开仓库根目录，选择 **Unity 2022.3.58f1c1**。打开 **MainMenu** 场景并点击 Play。构建 Windows 版本时，确保 Build Settings 中依次包含 **MainMenu** 和 **SampleScene**。

项目使用 C#。玩家通过刚体移动，射击采用射线检测，靶球刷新前会检查新位置是否被占用。准星大小可在 Inspector 中调整。项目包含移动速度回归测试。

[TrainingStats](Assets/Scripts/Training/TrainingStats.cs) 记录训练次数并计算得分和百分比。[TrainingHUD](Assets/Scripts/UI/TrainingHUD.cs) 订阅 C# 事件 `OnStatsChanged`，在射击、闪光判定或重置后刷新显示。

## 更新日志

### v1.1.0 · 训练统计

- 新增实时得分、射击次数、命中次数、命中率和背闪成功率。
- 支持按 **R** 原地重置训练数据，并在界面上显示按键提示。
- 按职责整理脚本，使用事件驱动 HUD 刷新。

### v1.0.0 · 自动背闪与训练场更新

- 闪光改为自动触发，调整红色光球和拖尾，两项闪光时间支持数字输入。
- 改用无限弹药，更新右下角状态提示，加入枪口闪光和命中标记。
- 调整水平视角转动，返回主菜单时淡出靶场音乐。
- 更新墙面材质、压顶、标识和天空，加入交通锥和空气墙，限制玩家进入靶球区域。

### v0.0.4 · 背闪练习与音效

- 新增带弧线轨迹、拖尾和白屏淡出的背闪练习。每次触发随机选择左侧或右侧，以及高位或低位爆点。
- 设置页可调整闪光飞行时间和白屏淡出时间。
- 扩建靶场，加入混凝土地面和掩体。
- 新增可开关的 FPS 显示。
- 加入菜单点击音、靶球命中音和靶场配乐。

### v0.0.3 · 游戏配置与设置

- 加入 BackFlash Shooter 和 VALORANT 两种游戏配置。
- 水平灵敏度支持滑条与数字输入，按配置保存。
- 调整设置布局，并在 Unity Game View 的 1920×1080 和 1280×720 分辨率下检查显示。

### v0.0.2 · 射击系统

- 加入射线射击、射速控制、弹药管理和换弹。
- 加入可调准星、弹药数量和换弹状态显示。
- 加入带碰撞检查的随机靶球刷新，并通过已有的移动速度回归测试。

### v0.0.1 · 移动原型

- 实现第一人称视角和刚体移动，加入自动化移动速度测试。
- 完成第一个 Windows 构建。

[下载旧版 v0.0.4](https://github.com/SidneyZheng/BackFlash_Shooter/releases/tag/v0.0.4) · 旧版使用 **F** 手动触发闪光，使用 **R** 换弹。

## 后续计划

- 优化靶球刷新位置和界面交互。
- 补充射击音效和靶球破碎音效。

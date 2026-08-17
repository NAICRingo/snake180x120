# snake180x120

一条 180×120 画布（30×20 网格）的贪吃蛇，同一份游戏逻辑打包成 **5 种可直接运行的格式**。

## 玩法

- **WASD / 方向键**：移动
- **R**：重置
- **SPACE**：暂停
- **T**：倒带（吃蓝色果实充能，最多回溯 40 帧）
- **P**：排行榜（前 5 名，本地持久化）
- **Q / E**：速度 +/−
- **N / M**：亮度 +/−
- **G**：AI 自动玩（哈密顿回路，可自动吃到满盘）
- **/**：帮助面板
- **拖拽窗口**：拖动移动窗口

## 四种格式

| 文件 | 说明 | 运行方式 |
|---|---|---|
| `snake.hta` | 主版本，HTA（IE9 引擎） | 双击即玩，零依赖 |
| `snake.show.hta` | 观赏屏保版，HTA（540×360，AI 追食漫游） | 双击即玩，撞墙/自撞爆粒子后重置 |
| `snake.jpg` | 多语言文件：一张正常 JPEG 图片 + 尾部藏 ZIP | 直接看是图片；把后缀改为 `.zip` 解压得到 snake.hta + readme |
| `snake.ico` | 多语言图标：正常 ICO 图标 + 尾部藏 ZIP | 同上，`.zip` 解压即得 |
| `snake-exe/SnakeGame.exe` | .NET Framework 4.8 WinForms 单文件 EXE | 双击即玩，无需安装运行时（Win10/11 自带 4.8），仅 122KB |

## 技术要点

- 画布 `180×120`，6px 单元格，速度/亮度实时平滑过渡，蛇身颜色随速度由蓝→绿→红渐变
- 倒带系统：帧历史环形上限 40 帧，蓝果充能
- 成绩持久化：HTA 版用 `Scripting.FileSystemObject`，EXE 版用 `window.external` 桥接 WinForms
- EXE 版从 .NET 8 自包含（68MB）瘦身为 .NET Framework 4.8（122KB），游戏 HTML/JS 零改动
- `snake.jpg` / `snake.ico` 复刻 `.kkrieger.jpg` 的拼接技术：图片读取器止步于 JPEG 结束符 / ICO 数据区，ZIP 读取器从尾部 EOCD 找中心目录，通过修正所有本地文件偏移实现二合一

## 目录结构

```
snake.hta                 # HTA 主版本
snake.show.hta            # 观赏屏保版 HTA（540×360）
snake.jpg                 # JPG + ZIP 多语言
snake.ico                 # ICO + ZIP 多语言
snake-exe/
  SnakeGame.exe           # 单文件 EXE
  SnakeGame/              # WinForms 源码（net48）
    Form1.cs              # 窗口宿主 + HTML 串（内嵌全部游戏逻辑）
    snake.ico             # 工程图标（同 ICO+ZIP 多语言文件）
```

> `snake.scores` 为本地成绩文件，不入库。

## 分支结构

同一份游戏逻辑，按分发格式拆成三条分支：

| 分支 | 内容 | 运行方式 |
|---|---|---|
| `hta` | `snake.hta`、`snake.show.hta` | 双击即玩（IE9 HTA） |
| `exe` | `snake-exe/`（源码 + `SnakeGame.exe`）、`snake.ico` | 双击 `SnakeGame.exe`（.NET Framework 4.8，Win10/11 自带） |
| `jpg` | `snake.jpg`、`OK.jpg` | 直接看是图片；改后缀为 `.zip` 解压得 snake.hta |
| `main` | `README.md` | 总览，无分发文件 |

<div align="center">

<img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/icon.png" alt="Material.Design.3 Logo" width="104" height="104" />

# Material.Design.3

**面向 Avalonia UI 的完整 Material Design 3 与 Material 3 Expressive 桌面组件库**

[English](https://github.com/samse1337/Material.Design.3/blob/main/README.md) | **简体中文**

[![NuGet](https://img.shields.io/nuget/v/Material.Design.3?logo=nuget&color=6750A4&label=NuGet)](https://www.nuget.org/packages/Material.Design.3/)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Avalonia](https://img.shields.io/badge/Avalonia-12.1.5-8B44AC)](https://avaloniaui.net/)
[![Controls](https://img.shields.io/badge/Controls-50%2B-0B57D0)](#组件全览与高清预览)
[![Expressive Shapes](https://img.shields.io/badge/Expressive%20Shapes-36-7D5260)](#7-物理动效与-36-种-expressive-几何形态)
[![License: MIT](https://img.shields.io/badge/License-MIT-386A20)](https://github.com/samse1337/Material.Design.3/blob/main/LICENSE)

</div>

---

`Material.Design.3` 将 **Google Material Design 3** 与全新 **Material 3 Expressive** 设计语言原生引入 **Avalonia UI**（`.NET 10` / `Avalonia 12.1.5`），内置与显示器刷新率同步的 **二阶阻尼弹簧物理引擎**、**36 种统一 96 点闭合轮廓可变形几何体**、**OKLCH 感知均匀 Material You 动态取色引擎**，以及 **50+ 个面向桌面体验打磨的高质量组件**。

<table>
  <tr>
    <td align="center" width="50%">
      <strong>深色模式（M3 Baseline · Expressive 弹簧方案）</strong><br/><br/>
      <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/hero-dark.png" alt="Material.Design.3 深色模式预览" width="100%" />
    </td>
    <td align="center" width="50%">
      <strong>浅色模式（Google Blue · Expressive 弹簧方案）</strong><br/><br/>
      <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/hero-light.png" alt="Material.Design.3 浅色模式预览" width="100%" />
    </td>
  </tr>
</table>

---

## 目录

- [核心特性](#核心特性)
- [安装方式](#安装方式)
- [快速上手](#快速上手)
- [OKLCH 动态配色与主题预设](#oklch-动态配色与主题预设)
- [组件全览与高清预览](#组件全览与高清预览)
  - [1. 操作与按钮 (Actions)](#1-操作与按钮-actions)
  - [2. 状态反馈与进度 (Communication & Progress)](#2-状态反馈与进度-communication--progress)
  - [3. 容器与浮层 (Containment & Overlays)](#3-容器与浮层-containment--overlays)
  - [4. 导航体系 (Navigation)](#4-导航体系-navigation)
  - [5. 选择与日期时间选择器 (Selection & Pickers)](#5-选择与日期时间选择器-selection--pickers)
  - [6. 文本输入与搜索 (Text Inputs & Search)](#6-文本输入与搜索-text-inputs--search)
  - [7. 物理动效与 36 种 Expressive 几何形态](#7-物理动效与-36-种-expressive-几何形态)
  - [8. 桌面扩展高级组件 (Desktop & Extended)](#8-桌面扩展高级组件-desktop--extended)
- [源码目录结构](#源码目录结构)
- [本地运行示例与测试](#本地运行示例与测试)
- [开源协议](#开源协议)

---

## 核心特性

- **50+ 原生组件与基础图元**：按 7 大功能模块清晰归类，统一导出在 `MaterialDesign3.Controls` 命名空间下（XAML 命名空间 `https://material.design/avalonia`）。
- **120Hz / 144Hz VSync 弹簧物理引擎（`M3SpringSolver` & `M3VsyncLoop`）**：采用子步进积分的连续二阶阻尼弹簧求解器，中途被打断可保留真实速度平滑折返，并支持一键切换 **Expressive** 与 **Standard** 动效方案。
- **36 种官方 Material 3 Expressive 形态变形（`M3ExpressiveShapes`）**：所有几何体（`Circle`、`Cookie4`–`Cookie12`、`SoftBurst`、`Clover4`、`Heart`、`PixelCircle` 等）均采样为统一 **96 点闭合轮廓**，可在 `M3MorphShape`、`M3Avatar`、`M3ShapeLoadingIndicator` 中任意丝滑变形过渡。
- **Material You OKLCH 动态配色系统（`M3ThemeManager`）**：支持任意 Hex 种子色与 12 套 Google / Pixel 官方预设，实时生成完整深浅色阶、Fixed 固定强调色、5 级 Surface Container 海拔表面，以及 `Standard` / `Medium` / `High` 三档无障碍对比度。
- **专为桌面端重构的细节体验**：
  - `M3TextField` / `M3SearchBar` / `M3SearchView` 内置无边框 `TextBox.m3-bare` 模板，彻底消除 Fluent 双重聚焦边框感。
  - `M3ScrollGuard` 嵌套滚动隔离机制，在表格、日历、菜单、侧边栏、底部表单内滚动到边界时不误触发主页面滑动。
  - 解耦外层投影宿主与内层圆角裁切宿主，彻底杜绝圆角阴影被矩形边界截断。
  - 带悬停桥接通道与防抖关闭机制的 `M3Tooltip` 富文本提示气泡。

---

## 安装方式

### 环境要求

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) 及以上
- Avalonia `12.1.5`（作为传递依赖自动引入）

### 使用 .NET CLI 安装

```bash
dotnet add package Material.Design.3
```

或在 `.csproj` 项目文件中直接引入：

```xml
<ItemGroup>
  <PackageReference Include="Material.Design.3" Version="1.0.0" />
</ItemGroup>
```

---

## 快速上手

### 1. 在 `App.axaml` 中引入主题

声明命名空间 `xmlns:m3="https://material.design/avalonia"`，并在 `Application.Styles` 中挂载 `<m3:MaterialTheme />`：

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:m3="https://material.design/avalonia"
             x:Class="YourApp.App"
             RequestedThemeVariant="Dark">
    <Application.Styles>
        <FluentTheme />
        <m3:MaterialTheme PresetId="m3-baseline"
                          ThemeMode="Dark"
                          MotionScheme="Expressive" />
    </Application.Styles>
</Application>
```

在 `App.axaml.cs` 中初始化主题管理器：

```csharp
using Avalonia;
using Avalonia.Markup.Xaml;
using MaterialDesign3.Theming;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        M3ThemeManager.Instance.Initialize();
    }
}
```

### 2. 在页面中使用组件

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:m3="https://material.design/avalonia"
        x:Class="YourApp.MainWindow"
        Background="{DynamicResource M3Surface}"
        Width="960" Height="640">

    <StackPanel Margin="24" Spacing="16">
        <m3:M3Banner Title="Material 3 已就绪"
                     Message="动态 OKLCH 色彩系统与 120Hz 弹簧物理动效已生效。"
                     Tone="Info"
                     PrimaryActionText="立即体验"
                     IsDismissible="True" />

        <m3:M3Card Variant="Elevated" CardCornerRadius="16">
            <StackPanel Spacing="12">
                <m3:M3TextField Label="项目名称"
                                PlaceholderText="请输入应用名称..."
                                LeadingIcon="Sparkle" />

                <StackPanel Orientation="Horizontal" Spacing="12">
                    <m3:M3Button Variant="Filled" IconKind="Bolt" Text="开始构建" />
                    <m3:M3Button Variant="Tonal" IconKind="Palette" Text="切换主题" />
                    <m3:M3Button Variant="Outlined" Text="查看文档" />
                </StackPanel>
            </StackPanel>
        </m3:M3Card>
    </StackPanel>
</Window>
```

---

## OKLCH 动态配色与主题预设

所有颜色、表面层级、状态层与动效均支持运行时热切换，无需重启或重建窗口：

```csharp
using MaterialDesign3.Theming;

// 切换 深色 / 浅色 / 跟随系统
M3ThemeManager.Instance.SetThemeMode(M3ThemeMode.Light);
M3ThemeManager.Instance.ToggleDarkLight();

// 应用内置官方主题预设
M3ThemeManager.Instance.ApplyPreset("google-blue", M3ThemeMode.Dark);

// 基于任意自定义 Hex 颜色动态计算完整 OKLCH 色板
M3ThemeManager.Instance.SetCustomSeed("#006E4B");

// 运行时调节动效方案、对比度等级与色相生成策略
M3ThemeManager.Instance.SetMotionScheme(M3MotionScheme.Expressive); // 或 Standard
M3ThemeManager.Instance.SetContrastLevel(M3ContrastLevel.High);    // Standard / Medium / High
M3ThemeManager.Instance.SetSchemeVariant(M3SchemeVariant.Vibrant);   // TonalSpot / Expressive / Vibrant / Neutral / Monochrome
```

### 内置 12 套官方配色预设 (`M3ThemeManager.Presets`)

| 预设 ID | 名称 | 种子色 | 预设 ID | 名称 | 种子色 |
| :--- | :--- | :---: | :--- | :--- | :---: |
| `m3-baseline` | M3 Baseline | `#6750A4` | `pixel-sakura` | Sakura | `#D81B60` |
| `google-blue` | Google Blue | `#0B57D0` | `pixel-amber` | Amber | `#C25700` |
| `pixel-sage` | Pixel Sage | `#386A20` | `pixel-emerald` | Emerald | `#006E4B` |
| `pixel-rose` | Pixel Rose | `#984061` | `pixel-indigo` | Indigo | `#3B5BA9` |
| `pixel-sand` | Pixel Sand | `#7D5700` | `pixel-mint` | Mint | `#006B5E` |
| `pixel-lagoon` | Pixel Lagoon | `#006874` | `pixel-slate` | Slate | `#4A6278` |

---

## 组件全览与高清预览

所有控件均位于 **`MaterialDesign3.Controls`** 命名空间（XAML 中使用 `xmlns:m3="https://material.design/avalonia"`）。

### 1. 操作与按钮 (Actions)

| 组件 | 功能与亮点 |
| :--- | :--- |
| `M3Button` | 支持 6 种变体（`Filled`、`Tonal`、`Elevated`、`Outlined`、`Text`、`Danger`）与 5 种尺寸（`ExtraSmall`–`ExtraLarge`），按压弹性圆角变形、图标与加载态 |
| `M3ButtonGroup` | `Standard` 与 `Connected` 联动按钮组，支持单选/多选与邻接按钮弹性挤压动画 |
| `M3Fab` | Expressive 悬浮操作按钮（`Small`、`Medium`、`Large`、`Extended`），支持 `Surface` / `Primary` / `Secondary` / `Tertiary` 配色角色 |
| `M3FabMenu` | 将圆角矩形 FAB 弹性变形为圆形关闭按钮，同时逐级向上弹出 2–6 个胶囊操作项 |
| `M3IconButton` | `Standard`、`Filled`、`Tonal`、`Outlined` 四种图标按钮，支持切换选中态圆角变形 |
| `M3SegmentedButton` | 多段式胶囊单选/多选组，带滑动选中指示与对勾反馈 |
| `M3SplitButton` | 主操作按钮与可旋转下拉菜单触发器组合的 Expressive 拆分按钮 |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/actions.png" alt="Actions 组件高清预览" width="96%" />
</p>

---

### 2. 状态反馈与进度 (Communication & Progress)

| 组件 | 功能与亮点 |
| :--- | :--- |
| `M3Badge` | 小圆点徽标与支持溢出显示（`99+`）的数字胶囊徽标，外挂布局不裁切子元素 |
| `M3Banner` | 页内常驻提示横幅（`Neutral`、`Info`、`Warning`、`Error`、`Success`），支持平滑弹簧展开/收起与双操作按钮 |
| `M3LinearProgressBar` | 确定态与循环不确定态线性进度条，带轨道终点圆点与平滑进度插值 |
| `M3WavyProgressBar` | Expressive 正弦波浪进度条，支持动态相位流动与幅值包络 |
| `M3LoadingIndicator` / `M3CircularProgressIndicator` | 符合 MD3 描边规范的确定态与连续环形加载指示器 |
| `M3ShapeLoadingIndicator` | 官方 7 形态循环变形的 Expressive 加载动画器，可选配圆形背板容器 |
| `M3Snackbar` / `M3SnackbarHost` | 全局消息提示队列宿主，支持单/多行文本、操作回调与关闭按钮 |
| `M3Tooltip` | 普通与富文本多行工具提示气泡，带悬停安全桥通道、操作链接与防闪烁关闭保护 |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/communication.png" alt="Communication 组件高清预览" width="96%" />
</p>

---

### 3. 容器与浮层 (Containment & Overlays)

| 组件 | 功能与亮点 |
| :--- | :--- |
| `M3Card` | `Elevated`、`Filled`、`Outlined`、`Tonal`、`Hero` 五种卡片表面，支持可点击径向波纹与状态层反馈 |
| `M3ExpressiveCarousel` | `MultiBrowse`、`Hero`、`CenterAligned`、`Uncontained` 四种轮播模式，支持点击与滚轮 120Hz 宽幅重分配与视差效果 |
| `M3DialogHost` | 异步模态弹窗宿主（`ShowAsync(M3DialogRequest)`），支持大图标头部、自定义正文与半透明遮罩淡入 |
| `M3BottomSheet` | 模态与非模态可拖拽底部弹出面板，支持手柄下拉阻力与弹簧回弹/关闭 |
| `M3SideSheet` | 左右滑出抽屉式面板（`M3SideSheetPlacement`），内置标题栏、底部按钮槽与 `M3ScrollGuard` 滚轮隔离 |
| `M3ListItem` | 标准 1 行、2 行、3 行列表项，支持前置图标/头像、主副标题与尾部交互组件 |
| `M3Divider` | 全宽、左缩进与居中缩进分割线，支持水平与垂直方向 |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/containment.png" alt="Containment 组件高清预览" width="96%" />
</p>

---

### 4. 导航体系 (Navigation)

| 组件 | 功能与亮点 |
| :--- | :--- |
| `M3TopAppBar` | `Small`、`Medium`、`Large`、`CenterAligned` 顶栏，支持随页面滚动自动抬升色调状态 (`IsScrolled`) |
| `M3BottomAppBar` | 底部操作应用栏，支持左对齐图标列表与内嵌 FAB |
| `M3Toolbar` | Expressive 悬浮与停靠胶囊工具栏（`Vibrant`、`Standard`），采用外层阴影解耦宿主流畅投射高海拔阴影 |
| `M3NavigationBar` | 底部多标签导航栏，支持选中胶囊指示器弹性位移与集成数字徽标 |
| `M3NavigationRail` | 自适应桌面侧边导航栏，可在 `84dp` 收起图标栏与 `220dp` 展开抽屉模式之间 120Hz 平滑插值切换 |
| `M3NavigationDrawer` | 标准与模态桌面端导航抽屉，支持分组标题与右侧计数文本 |
| `M3TabBar` | `Primary` 与 `Secondary` 选项卡栏，支持选中指示条平滑跟随缩放 |
| `M3SegmentedTabs` | 带 120Hz 弹簧滑动胶囊的紧凑型分段标签切换器 |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/navigation.png" alt="Navigation 组件高清预览" width="96%" />
</p>

---

### 5. 选择与日期时间选择器 (Selection & Pickers)

| 组件 | 功能与亮点 |
| :--- | :--- |
| `M3Checkbox` | 支持选中、未选中与半选三态，带弹性路径绘制对勾 |
| `M3Chip` | `Assist`、`Filter`、`Input`、`Suggestion` 四类纸片标签，支持筛选对勾动画与可删除关闭图标 |
| `M3RadioButton` | 单选按钮，外环色调切换与内点弹性缩放 |
| `M3Switch` | 符合 MD3 规范的拇指动态放大开关，按压与开启态支持对勾/叉号图标显隐 |
| `M3Slider` / `M3RangeSlider` | 连续与分档刻度滑块（`ShowTickMarks` 与数值浮动气泡），并内置双滑块区间选择器 |
| `M3Menu` | 层叠弹出菜单，支持图标、快捷键提示文字、分隔线与内部滚轮防泄漏保护 |
| `M3DatePicker` | 交互式日历与年份网格选择器，支持单日/区间范围高亮联动与文本输入校验切换 |
| `M3TimePicker` | 12/24 小时制交互式指针表盘时间选择器，支持拖拽指针与键盘数字输入模式切换 |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/selection.png" alt="Selection 组件高清预览" width="96%" />
</p>

---

### 6. 文本输入与搜索 (Text Inputs & Search)

| 组件 | 功能与亮点 |
| :--- | :--- |
| `M3TextField` | `Outlined`（悬浮标签缺口）与 `Filled`（底部激活条）双风格，支持前后置图标、前后缀文本、密码明暗文切换、错误提示、多行输入与字符计数 |
| `M3SearchBar` | 圆角胶囊常驻搜索框，内嵌纯净 `m3-bare` 输入框、清除按钮与尾部扩展图标 |
| `M3SearchView` | 可展开实时过滤搜索面板（`Docked` / `FullScreen`），带可滚动建议列表与滚轮隔离 |
| 样式类 | 原生定制 `ComboBox`（`m3-combobox`）与 15 级 Roboto 排版体系（`m3-display-l` 至 `m3-label-s`） |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/inputs.png" alt="Text Inputs & Search 组件高清预览" width="96%" />
</p>

---

### 7. 物理动效与 36 种 Expressive 几何形态

| 原语 / API | 功能与亮点 |
| :--- | :--- |
| `M3ExpressiveShapes` | 完整实现官方 36 种几何形态（`Circle`、`Square`、`Slanted`、`Arch`、`Fan`、`Arrow`、`Cookie4`–`Cookie12`、`SoftBurst`、`Clover4`、`Flower`、`Puffy`、`PixelCircle`、`Heart` 等），统一 96 点闭合轮廓采样 |
| `M3MorphShape` | 支持将任意子控件裁剪或填充为指定几何形态，并在悬停、状态变化或持续周期中弹簧变形 |
| `M3TransitionContentControl` | 内置 `SharedAxisX`、`SharedAxisY`、`SharedAxisZ` 与 `FadeThrough` 页面转场动画容器 |
| `M3RollingNumber` | 垂直机械滚动数字计数器，适用于实时计数、仪表盘与动态徽标 |
| `M3HelloSplash` | 流畅矢量描边渐显开屏文字组件 |
| `M3RippleLayer` | 高性能径向指针水波纹点击覆盖层 |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/motion-lab.png" alt="Motion Lab 与 36 种 Expressive 形状高清预览" width="96%" />
</p>

---

### 8. 桌面扩展高级组件 (Desktop & Extended)

| 组件 | 功能与亮点 |
| :--- | :--- |
| `M3DataTable` | 可排序桌面数据表格（升序 / 降序 / 原序循环）、表头三态全选复选框、行选高亮、紧凑模式与内部滚轮隔离 |
| `M3Expander` / `M3Accordion` | 弹簧旋转箭头与平滑展开折叠面板，支持手风琴互斥模式及 Android 16 分组分段圆角 |
| `M3Stepper` | 多步骤向导进度条（水平与垂直双布局），支持 `Pending` / `Active` / `Completed` / `Error` 状态及弹性进度条 |
| `M3Avatar` / `M3AvatarGroup` | 36 形态任意裁剪头像与在线状态角标，以及带自动挖空圆环边距和 `+N` 溢出胶囊的堆叠头像组 |
| `M3Skeleton` | 1.4 秒对角流光骨架屏占位器，内置 `Circle`、`Text`、`Rounded`、`Pill` 预设 |
| `M3PullToRefreshIndicator` | 可拖拽阈值弧线与方向箭头，到达阈值后无缝过渡为 120Hz 旋转刷新圆盘 |

<p align="center">
  <img src="https://raw.githubusercontent.com/samse1337/Material.Design.3/main/docs/images/desktop-extended.png" alt="Desktop Extended 组件高清预览" width="96%" />
</p>

---

## 源码目录结构

```text
Material.Design.3/
├── src/Material.Design.3/
│   ├── Controls/
│   │   ├── Actions/          # 按钮、按钮组、FAB、FAB 菜单、图标按钮、分段按钮、拆分按钮
│   │   ├── Communication/    # 徽标、横幅、线性/波浪/形态进度指示器、下拉刷新、骨架屏、Snackbar、Tooltip
│   │   ├── Containment/      # 头像/头像组、底部面板、卡片、数据表格、弹窗、分割线、折叠面板、轮播图、列表项、侧边面板
│   │   ├── Inputs/           # 搜索栏、搜索视图、文本输入框
│   │   ├── Navigation/       # 顶栏、底栏、导航栏、导航轨、抽屉、选项卡、分段标签、步骤条、浮动工具栏
│   │   ├── Primitives/       # 图标、变形容器、波纹层、滚动数字、滚轮防护、状态层辅助
│   │   └── Selection/        # 复选框、Chip、日期选择器、菜单、单选框、滑块、开关、表盘时间选择器
│   ├── Motion/               # 弹簧物理求解器、VSync 驱动循环、缓动曲线、转场容器
│   ├── Shapes/               # 36 种 Expressive 96 点闭合轮廓及 ShapeScale 圆角令牌
│   ├── Styles/               # 按模块拆分的 AXAML 样式与令牌资源，通过 M3Controls.axaml 统一聚合
│   └── Theming/              # M3ThemeManager、MaterialTheme、OKLCH 调色板生成与动态绑定助手
├── samples/Material.Design.3.Demo/   # 9 大页面交互式展示画廊 + HiDPI 预览图导出工具
├── tests/Material.Design.3.Tests/    # xUnit 自动化单元测试套件
└── docs/images/                      # 高分辨率矢量渲染预览图
```

---

## 本地运行示例与测试

```bash
# 还原并 Release 编译整个解决方案
dotnet build Material.Design.3.sln -c Release

# 运行 xUnit 自动化单元测试
dotnet test tests/Material.Design.3.Tests/Material.Design.3.Tests.csproj -c Release

# 启动 9 页交互式组件展示 Demo
dotnet run --project samples/Material.Design.3.Demo/Material.Design.3.Demo.csproj -c Release

# 打包 NuGet (.nupkg + .snupkg)
dotnet pack src/Material.Design.3/Material.Design.3.csproj -c Release -o artifacts/nupkg

# 使用 Demo 无头模式重新导出全套 2x HiDPI 高清预览图
dotnet run --project samples/Material.Design.3.Demo/Material.Design.3.Demo.csproj -c Release -- --export-previews docs/images
```

---

## 开源协议

`Material.Design.3` 基于 [MIT License](https://github.com/samse1337/Material.Design.3/blob/main/LICENSE) 开源协议发布。

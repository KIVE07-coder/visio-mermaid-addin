[English](README.md) · [简体中文](README.zh-CN.md)

# Visio Mermaid Flow · Visio Mermaid 流程图插件

**粘贴 Mermaid 代码，生成可自由编辑的 Visio 原生流程图。**

**[下载 Windows x64 使用版](https://github.com/KIVE07-coder/visio-mermaid-addin/releases/latest)** · [Issues](https://github.com/KIVE07-coder/visio-mermaid-addin/issues) · [MIT](LICENSE)


![Visio Mermaid Flow — conversion illustration](assets/hero.svg)

## 项目简介

一个离线运行的 Microsoft Visio 桌面加载项，将 Mermaid 流程图代码转换为原生图形和动态连接线。适合需要用文字整理流程、用 Visio 交付可编辑图纸的开发者、技术文档作者和业务分析人员，可用于流程评审、方案设计和文档交付。它是转换工具，自身不提供 AI 生成功能；可以承接 ChatGPT、Copilot 等工具生成的兼容代码，生成后请核对流程。

## 演示与真实效果

![Visio 导出的流程图](examples/preview.png)

这是现有的 Visio 图形导出效果，不是插件界面截图，对应 [子图示例](examples/subgraph.mmd)。静态图片不能证明节点可编辑或连接线跟随；目前没有真实演示 GIF，已准备 [录制清单与分镜](docs/promotion/demo-recording-checklist.md)。顶部横幅是转换原理示意，不是软件截图。

## 核心功能

| 功能 | v1.0.0 的实际行为 |
|---|---|
| Visio 原生可编辑图形 | 生成形状对象，而不是嵌入图片。 |
| 动态连接线 | 端点绑定节点，移动节点时连接线跟随。 |
| 离线与隐私 | 转换无需账号、订阅或在线 API。 |
| 页面源代码保存 | Mermaid 源代码存入页面；保存文档后可通过“编辑本页代码”重新读取。 |

默认在当前文档新增页面，也可选择新建独立文档。Visio 手工修改不会同步回 Mermaid 源码。

## 下载 v1.0.0

**[下载 Windows x64 使用版 →](https://github.com/KIVE07-coder/visio-mermaid-addin/releases/latest)**

在 Assets 中选择 **`VisioMermaid-v1.0.0-win-x64.zip`**。GitHub 自动提供的 “Source code” ZIP 是源码，不含可直接运行的完整使用版。发布页同时提供 SHA256SUMS.txt 校验文件。包内不含 Visio，请自备已授权的 Visio。

## 安装与使用

1. 将 ZIP **完整解压**到长期保存、当前用户可写的目录，不要直接在压缩包内运行。
2. 保存文档并关闭**所有 Visio 窗口**。在包含 `scripts` 和 `outputs` 的解压目录打开 64 位 PowerShell。
3. 执行 `& '.\scripts\Install.ps1'`，为当前 Windows 用户注册插件，无需管理员权限。
4. 打开 Visio 绘图，点击 **Mermaid → Mermaid 生图**，粘贴流程图代码，再点击 **生成到新页面**；勾选“新建独立文档”可单独生成文档。
5. 可移动节点、编辑文字，最后保存 Visio 文档。选中已生成的页面后，点击 **编辑本页代码** 读取源代码；再次生成会新增页面。

安装后请保留整个文件夹；移动后需关闭 Visio，并从新位置重新运行 Install.ps1。卸载时执行 `& '.\scripts\Uninstall.ps1'` 并重启 Visio，图纸不会删除。v1.0.0 界面标签为中文。

## Mermaid 示例

```mermaid
flowchart TD
  A["Start / 开始"] --> B{"Valid? / 校验通过？"}
  B -->|Yes / 是| C["Continue / 继续处理"]
  B -->|No / 否| D["Revise / 修正配置"]
  D --> B
```

`TD`/`TB` 从上到下，`LR` 从左到右，`BT` 从下到上，`RL` 从右到左。只复制代码，不复制首尾代码围栏。另见 [基础示例](examples/sample.mmd) 和 [子图示例](examples/subgraph.mmd)。

## 生成后的 Visio 效果

生成效果见上方演示区的现有导出图。节点、文字需要在生成的 Visio 页面中编辑，导出的 PNG 本身不是可编辑图形。移动节点和读取源码的界面截图或 GIF 尚待真实录制。

## 支持范围与限制

- 仅支持 `flowchart` / `graph`，须显式指定 TD、TB、LR、RL 或 BT；支持中文、分支、循环和子图。
- 基本形状包括矩形、圆角矩形、菱形和圆形，其他形状可能以矩形表示。使用统一样式，不保证还原自定义 CSS、图标、交互、虚线/粗线样式或 Mermaid 的精确布局。
- 子图是背景框；连线必须连接具体节点，不能连接子图边框。
- 不支持时序图、类图、ER 图和甘特图；不支持 YAML 前置配置，请避免初始化指令和点击脚本。
- 大图可能需要手工调整连线路径；生成会新增页面，不覆盖旧图，手动修改形状不会更新 Mermaid 代码。

## 环境要求

需要 Windows x64、64 位桌面 Microsoft Visio、.NET Framework 4.8，以及安装在支持的标准**系统目录**中的 Chrome 或 Edge。使用版附带 Node.js 和 Playwright Core，不含浏览器。此前在 Visio LTSC 专业版 2024（16.0.17932.21140）验证过，其他 Visio 版本尚未验证；不宣称支持 32 位 Visio、Visio 网页版、macOS 或 Linux。

## 常见问题与故障排查

- **找不到 Mermaid 选项卡？** 先打开绘图，确认是 64 位 Visio、解压目录没有移动；保存并关闭所有 Visio 窗口后重跑 Install.ps1。组织策略可能阻止加载，请联系管理员，不要削弱安全设置。
- **PowerShell 阻止脚本？** 安装包未签名，请先检查脚本并遵循本机与组织策略，本项目不关闭安全防护。
- **找不到浏览器？** v1.0.0 只查找标准系统安装路径中的 Chrome/Edge，不查找任意便携版或用户自定义目录。
- **语法错误或超时？** 去掉代码围栏与 YAML，从 `flowchart TD` 开始，先试小示例；复杂流程分图生成。
- **它是 AI 工具吗？** 不是。可让外部大模型生成兼容代码再粘贴，参见 [可选提示词](docs/llm-workflow.md)；不要向未经允许的服务发送敏感资料。
- **日志在哪里？** 相对解压包根目录的 `work/plugin.log` 和 `work/last.mmd`。提交 [Issue](https://github.com/KIVE07-coder/visio-mermaid-addin/issues/new/choose) 前删除敏感内容。

## 从源码构建

安装标准 Windows Node.js（含 npm）及 .NET Framework 4.x x64 编译器，在仓库根目录执行：

```powershell
.\scripts\Build.ps1
# 或指定工具路径：
.\scripts\Build.ps1 -NodeExe 'D:\Tools\node.exe' -NpmCmd 'D:\Tools\npm.cmd'
```

结果位于 `dist/VisioMermaid-v1.0.0-win-x64`。首次构建联网安装固定版本 Playwright Core 1.57.0，Mermaid 11.12.2 已内置。脚本不会自动安装或注册插件；分发自构建包前须补上所用 Node.js 版本的官方许可。Build.ps1 未改动，目前只复制 README.md，不复制 README.zh-CN.md 和 docs/ 到使用包，这些文档链接供 GitHub 页面浏览。

## 隐私、安全与协议

转换在本机运行，渲染器阻止页面网络请求，Mermaid 使用 strict 模式；这不意味着 Windows、Visio 或浏览器自身绝不联网。`work/last.mmd` 保留上次输入，错误日志可能含敏感内容，不要将使用过的运行目录直接公开。可配置临时文件位于 `work/tmp`，应用自身缓存仍可能写入系统目录。

插件未做数字签名，安装前应审阅。安装为当前用户写入 COM/加载项注册项，卸载移除这些注册项；按需要保护源码和诊断文件。项目自有代码采用 [MIT](LICENSE)，第三方许可见 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) 和 [Mermaid 许可](assets/MERMAID-LICENSE.txt)。项目与 Microsoft、Mermaid 官方无隶属关系。[推广草稿](docs/promotion/launch-posts.md) 仅供审阅，未自动发布。

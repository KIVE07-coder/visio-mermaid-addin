# Launch drafts / 推广草稿

未发布。以下采用项目维护者第一人称，发布前由维护者确认与本人经历一致。按各社区当时的版规、语言和自推广要求调整，不批量投放、不虚构指标；Product Hunt 素材待真实演示补齐。

## V2EX

**Title / 标题：分享一个 Visio 插件：把 Mermaid 流程图变成可编辑形状**

平时用文本梳理流程很方便，但交付给使用 Visio 的同事时，图片不能继续改节点，于是做了 Visio Mermaid Flow。它在 Visio 顶部菜单里接收 Mermaid 流程图，生成原生图形和绑定节点的动态连接线，页面还保存源码。下载 Release 的 Windows x64 包，完整解压、关闭 Visio，运行 scripts/Install.ps1，再从 Mermaid 菜单粘贴代码生成。当前只支持 flowchart/graph，其他 Mermaid 类型不支持，样式与布局也有简化；目前只验证过 64 位 Visio LTSC 2024。运行时不需要在线 API，自身不生成 AI 内容。欢迎试用后通过 Issue 反馈语法或安装问题。

Project / 项目：https://github.com/KIVE07-coder/visio-mermaid-addin
Download / 下载：https://github.com/KIVE07-coder/visio-mermaid-addin/releases/latest

## 掘金

**Title / 标题：从 Mermaid 代码到可编辑 Visio：一个桌面加载项的使用流程**

为什么做：Mermaid 图片便于预览，但无法满足后续在 Visio 里拖动节点、调整文字的交付需求。Visio Mermaid Flow 通过 Mermaid 在本机布局，再利用 Visio 对象生成原生形状和动态连接线；源码保存在页面中。使用方法：下载 Windows x64 使用版 → 完整解压 → 关闭 Visio → 运行 scripts/Install.ps1 → Mermaid 菜单粘贴 flowchart 代码。它不是 AI 生成器，也不提供源码与手动编辑双向同步。v1.0.0 只支持流程图，基本形状与统一样式，复杂连线可能需要手动整理。已验证环境为 64 位 Visio LTSC 2024。欢迎在 Issue 附上脱敏的最小示例，讨论支持范围与改进。

Project / 项目：https://github.com/KIVE07-coder/visio-mermaid-addin
Download / 下载：https://github.com/KIVE07-coder/visio-mermaid-addin/releases/latest

## Product Hunt

**Title / 标题：Visio Mermaid Flow — Paste Mermaid. Get Editable Visio Diagrams.**

A desktop add-in for people who draft flows as Mermaid but need editable Visio deliverables. I built it to avoid handing teammates a flat image they cannot revise. Paste flowchart code in the Visio ribbon and generate native shapes with dynamic connectors. Mermaid source stays in the page. Download the Windows x64 release, extract everything, close Visio and run scripts/Install.ps1. Conversion runs locally without an online API; the add-in itself does not generate AI content. v1.0.0 supports flowchart/graph only, with simplified styling. Verified on 64-bit Visio LTSC Professional 2024; other versions are unverified. Feedback and minimal reproducible examples are welcome via GitHub Issues.

Project / 项目：https://github.com/KIVE07-coder/visio-mermaid-addin
Download / 下载：https://github.com/KIVE07-coder/visio-mermaid-addin/releases/latest

## Hacker News

**Title / 标题：Show HN: Visio Mermaid Flow – Mermaid flowcharts as editable Visio shapes**

I built this for a workflow where Mermaid is convenient for drafting, but the final handover needs to remain editable in Microsoft Visio. It creates native shapes and connectors rather than embedding an image, and stores source in the page. It is an offline Windows x64 desktop add-in, not an AI generator. Install by extracting the release and running scripts/Install.ps1 with all Visio windows closed. v1.0.0 is limited to flowchart/graph and basic shapes; styling is approximate, and manual Visio edits do not update Mermaid source. Tested previously on Visio LTSC Professional 2024 x64 only. I would appreciate reproducible examples and installation feedback through Issues.

Project / 项目：https://github.com/KIVE07-coder/visio-mermaid-addin
Download / 下载：https://github.com/KIVE07-coder/visio-mermaid-addin/releases/latest

## Reddit

**Title / 标题：I made a Visio add-in that converts Mermaid flowcharts into editable shapes**

Sharing a project I built for handing off diagrams to people who use Visio. PNG/SVG exports are useful for viewing, but I wanted native nodes I could move and edit. Visio Mermaid Flow turns flowchart/graph input into native Visio shapes and dynamic connectors, and keeps source in the page. It runs locally, without an online API; there is no AI generation inside the add-in. Download the Windows x64 package, extract it, close Visio, run scripts/Install.ps1, then paste code in the Mermaid ribbon. Current limits: basic shapes, approximate styling, no sequence/class/ER support, and no two-way sync with manual edits. Verified on Visio LTSC Professional 2024 x64; other versions are unverified. If this fits your workflow, feedback and redacted examples in GitHub Issues would help.

Project / 项目：https://github.com/KIVE07-coder/visio-mermaid-addin
Download / 下载：https://github.com/KIVE07-coder/visio-mermaid-addin/releases/latest

## 建议顺序

先补真实录屏并请少量用户验证安装 → V2EX/掘金收集具体反馈 → 相关 Reddit 社区按版规分享 → Show HN → 素材和 FAQ 稳定后 Product Hunt。先观察问题并改进说明，再拓展渠道；不保证曝光量。

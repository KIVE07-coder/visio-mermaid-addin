# Visio自动生图内置插件

**把执行思路发给大模型，让它生成 Mermaid 代码，再粘贴到 Visio，一键生成可编辑流程图。**

## 三步上手：思路 → Mermaid → Visio

### 第一步：安装插件（只需一次）

从 [下载页](https://github.com/KIVE07-coder/visio-mermaid-addin/releases/latest) 下载 `VisioMermaid-v1.0.0-win-x64.zip`，完整解压到长期保存目录。保存文档并关闭 Visio，用 PowerShell 运行 `scripts/Install.ps1`；重新打开 Visio 绘图，顶部会出现 **Mermaid** 选项卡。

### 第二步：把执行思路发给大模型

可以使用 ChatGPT、DeepSeek、豆包等。复制下面的提示词，把最后一段替换成自己的执行步骤、判断条件和失败处理方式：

```text
请把我的执行思路整理成 Mermaid 流程图代码，用于 Visio 自动生图内置插件。
要求：
1. 使用 flowchart TD，从上到下竖向布局，只生成流程图。
2. 使用英文节点 ID 和简短中文标签；标签用双引号包住。
3. 普通步骤用矩形，判断用菱形，分支连线标明条件（如“是/否”）。
4. 保留原有步骤、分支、循环和异常处理，不擅自增加业务步骤。
5. 关键信息不清楚时先问我；信息足够时只输出代码，不要解释，也不要加 Markdown 代码围栏。
6. 不使用 YAML 前置配置、初始化指令、自定义样式、图标或点击脚本。
7. 如果使用子图，连线连接子图内的具体节点，不连接子图边框。

我的执行思路：
【在这里填写你的执行步骤、判断条件、失败处理方式和结束条件】
```

例子：`接收文件 → 检查格式；格式正确就解析并入库，格式错误则提示重新上传。`

### 第三步：粘贴到 Visio 并生成

1. 复制大模型返回的代码，从 `flowchart TD` 开始。如果回复带有首尾三个反引号，不要复制它们。
2. 点击 Visio 顶部 **Mermaid → Mermaid 生图**，粘贴代码。
3. 点击 **生成到新页面**。检查流程是否符合原意，按需拖动节点、修改文字，最后保存文档。

想改流程：把现有代码和修改要求一起发给大模型，再把新代码粘贴到插件生成新页面。Visio 中的手工修改不会自动同步回代码。

### 遇到问题怎么办？

- **横图改竖图**：第一行改为 `flowchart TD`；横向使用 `flowchart LR`。
- **语法报错**：把原代码和报错一起发给大模型，让它按上面要求修复。
- **图类型不支持**：要求大模型使用 `flowchart`，不要生成时序图、类图或 ER 图。
- **图太复杂**：按业务阶段拆成几张流程图，分别生成。

## 插件说明

离线的 Microsoft Visio 桌面加载项：在顶部 **Mermaid** 选项卡粘贴流程图代码，生成可编辑节点和动态连接线。

![子图示例](examples/preview.png)

## 功能

- 支持 `flowchart` / `graph`，中文、竖向与横向、分支、循环、子图。
- 生成原生 Visio 形状与连接线，移动节点时连接线跟随。
- 默认在当前文档新增页面，也可生成独立文档。
- Mermaid 源代码保存在页面中，可通过“编辑本页代码”重新读取。
- 无需账号、订阅或在线 API。布局时禁止浏览器网络请求。

## 安装（普通使用者）

1. 从本仓库 Releases 下载 `VisioMermaid-v1.0.0-win-x64.zip`，完整解压到自己选择的长期保存目录。
2. 保存文档，关闭全部 Visio 窗口。
3. 用 PowerShell 运行解压目录中的 `scripts/Install.ps1`（当前用户注册，无需管理员权限）。
4. 打开 Visio 绘图，点击 **Mermaid → Mermaid 生图**。

请保留完整目录。安装后移动目录，需要关闭 Visio 并重新运行安装脚本。卸载时运行 `scripts/Uninstall.ps1`，重新打开 Visio 生效；不删除图纸。
安装包未做数字签名；如果 Windows 或组织策略阻止脚本/加载项，请遵循本机管理要求处理。本项目不会更改系统安全设置。

## 环境

- Windows x64、64 位 Visio 桌面版、.NET Framework 4.8。
- 本机安装 Chrome 或 Edge（标准系统安装目录）。运行包已附 Node.js 与 Playwright Core，不额外下载浏览器。
- 已在 Visio LTSC 专业版 2024（16.0.17932.21140）验证；其他 Visio 版本尚未验证。Visio 软件本身仍需要用户自己的授权。

## 示例

```mermaid
flowchart TD
  A[开始] --> B{校验通过？}
  B -->|是| C[生成消息]
  B -->|否| D[修正配置]
  D --> B
```

`TD` / `TB` 从上到下，`LR` 从左到右，`BT` 从下到上，`RL` 从右到左。

## 范围与限制

- 暂不支持时序图、类图、ER 图、甘特图和 YAML 前置配置块。
- 基本形状为矩形、圆角矩形、菱形和圆形，其他形状暂用矩形表示；使用统一样式，不保证还原 Mermaid 自定义样式、虚线、图标或交互。
- 子图为背景框，暂不支持把子图边框作为连线端点。
- Visio 手动调整与 Mermaid 代码不会双向同步；重新生成根据源代码新增页面。
- 大图由 Visio 自动布线，可能需要手工调整。
- `work/last.mmd` 会保留上次代码，错误日志也写入 `work/`。不要把使用后的整个运行目录重新公开上传。
- 临时文件使用运行目录下的 `work/tmp`；Windows、Visio 与浏览器自身缓存仍由系统管理。

## 从源码构建

安装标准 Windows Node.js（包含 npm）、.NET Framework 4.8，然后在 PowerShell 执行：

```powershell
.\scripts\Build.ps1
# 或指定工具路径：
.\scripts\Build.ps1 -NodeExe 'D:\Tools\node.exe' -NpmCmd 'D:\Tools\npm.cmd'
```

构建结果在 `dist/VisioMermaid-v1.0.0-win-x64`。首次构建需要联网安装固定版本 Playwright Core 1.57.0，Mermaid 11.12.2 已包含在源码中。
构建脚本不会自动安装或注册加载项。分发自己构建的运行包前，请补上所用 Node.js 版本的官方 LICENSE。

## 许可证

本项目自有代码采用 MIT。Mermaid、Node.js、Playwright 的许可分别保留，详见 `THIRD-PARTY-NOTICES.md`。
这是独立社区项目，与 Microsoft、Mermaid 官方无隶属关系。

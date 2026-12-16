# Optional external-model workflow / 外部大模型工作流

The add-in does not provide AI generation. Ask an external model for a flowchart, review it, and paste code only. Preserve steps and failure paths; use explicit flowchart TD, quoted labels and node endpoints. Share only data approved for that service.

以下保留原有中文提示词与操作说明，属于可选外部工具用法。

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

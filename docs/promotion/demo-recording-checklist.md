# 真实演示录制清单 / Real demo recording

状态：待用户真实录制。不要制作或上传伪造 demo.gif，不要把 hero.svg 当软件截图。

录制环境：已安装 v1.0.0 的 64 位 Visio；空白测试文档，使用 examples/sample.mmd。关闭通知、隐藏账号和无关文档；不要录入业务资料。建议 1920×1080、16:9、30 fps，鼠标可见、字体清晰，保持窗口与缩放不变。界面是中文，英文字幕解释按钮。

| 时间 | 真实动作 | 字幕 EN / 中文 |
|---|---|---|
| 0–3 s | 打开准备好的空白 Visio 绘图 | Microsoft Visio + Mermaid add-in / Visio 内置加载项 |
| 3–6 s | 点 Mermaid → Mermaid 生图 | Paste your flowchart code / 粘贴流程图代码 |
| 6–10 s | 粘贴 sample.mmd，保持代码可读 | Mermaid flowchart → native shapes / 从代码到原生图形 |
| 10–16 s | 点“生成到新页面”，保留真实等待 | Generate in Visio / 在 Visio 中生成 |
| 16–19 s | 展示整图，选中一个矩形 | Editable shapes, not an image / 可编辑形状，不是图片 |
| 19–24 s | 拖动该节点，展示连接线跟随 | Connections follow the node / 连线跟随节点 |
| 24–27 s | 保存测试文档，关闭编辑器 | Save the drawing / 保存图纸 |
| 27–32 s | 点“编辑本页代码”，展示原始代码 | Read source back from the page / 从页面读取源码 |

若真实生成耗时较长，可延长成 40–45 秒；剪掉等待时明确标注“等待已缩短 / waiting shortened”，不可加速后声称性能。

待补截图：① Mermaid 选项卡和输入框；② 新页面与形状选择手柄；③ 节点移动前后连线；④ 源码回读。截图须来自实际软件，记录插件、Windows、Visio 版本，不覆盖真实 UI 标签。

交付 MP4 母版（1080p、H.264）及无字幕版。GIF 建议宽 960–1200 px、12–15 fps、循环、调色板优化，目标小于约 10 MB（必要时拆成两段），字幕停留至少 2 秒。保留母版，检查中文和英文字幕、光标、无敏感信息，再导出 assets/demo.gif。README 引用 GIF 后仍保留静态图和文字操作步骤，视频中不得用示意动画替代真实动作。

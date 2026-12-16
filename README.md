[English](README.md) · [简体中文](README.zh-CN.md)

# Visio Mermaid Flow

**Paste Mermaid. Get Editable Visio Diagrams.**

**[Download for Windows x64](https://github.com/KIVE07-coder/visio-mermaid-addin/releases/latest)** · [Issues](https://github.com/KIVE07-coder/visio-mermaid-addin/issues) · [MIT](LICENSE)


![Visio Mermaid Flow — conversion illustration](assets/hero.svg)

## What it does

An offline Microsoft Visio desktop add-in that turns Mermaid flowchart code into native shapes and dynamic connectors. For developers, technical writers and analysts who draft flows in text but deliver editable Visio drawings: process reviews, design documents and handovers. This is a converter, not an AI generator. It can accept compatible Mermaid code produced by ChatGPT or Copilot; you review the flow before sharing it.

## Demo and evidence

![Visio-exported flowchart](examples/preview.png)

Existing example exported from Visio; this is a drawing output, not a screenshot of the add-in UI. It illustrates the subgraph example in [examples/subgraph.mmd](examples/subgraph.mmd). A static image cannot demonstrate editability or connector following. No demo GIF is available yet: see the [real recording checklist](docs/promotion/demo-recording-checklist.md). The banner above is an explanatory illustration, not a software screenshot.

## Core features

| Feature | What v1.0.0 does |
|---|---|
| Native Editable Shapes | Produces Visio shape objects, rather than embedding a rendered image. |
| Dynamic Connectors | Connector endpoints are glued to nodes, so connections follow when nodes move. |
| Offline & Private | Conversion needs no account, subscription or online API. |
| Mermaid Source Preservation | Stores Mermaid source in the page; save the document and use “编辑本页代码” to read it again. |

Generate on a new page in the current document, or choose a separate document. Manual Visio edits do not synchronize back to the source.

## Download v1.0.0

**[Download the Windows x64 package →](https://github.com/KIVE07-coder/visio-mermaid-addin/releases/latest)**

Choose **`VisioMermaid-v1.0.0-win-x64.zip`** under Assets. GitHub’s automatic “Source code” ZIP is for developers and does not include the ready-to-run bundle. SHA256SUMS.txt is provided on the release page. Visio is not included; use your own licensed installation.

## Install and use

1. Extract the **entire** ZIP to a permanent, writable folder. Do not run from inside the ZIP.
2. Save documents and close **all** Visio windows. Open 64-bit PowerShell in the extracted folder that contains `scripts` and `outputs`.
3. Run `& '.\scripts\Install.ps1'`. It registers this add-in for the current Windows user, without administrator privileges.
4. Open a Visio drawing. Choose **Mermaid → Mermaid 生图**, paste flowchart code, then click **生成到新页面**. “新建独立文档” creates a separate document.
5. Move a node or edit its text, then save the Visio document. **编辑本页代码** reopens the stored source for the selected generated page; generating again adds a new page.

Keep the whole folder after installation. Moving it requires closing Visio and running Install.ps1 from the new location. To uninstall, run `& '.\scripts\Uninstall.ps1'` and restart Visio; drawings are retained. UI labels in v1.0.0 are Chinese; this English guide does not imply an English UI.

## Mermaid example

```mermaid
flowchart TD
  A["Start / 开始"] --> B{"Valid? / 校验通过？"}
  B -->|Yes / 是| C["Continue / 继续处理"]
  B -->|No / 否| D["Revise / 修正配置"]
  D --> B
```

Use `TD`/`TB` for top-to-bottom, `LR` for left-to-right, `BT` for bottom-to-top or `RL` for right-to-left. Copy the code only, without Markdown fences. More inputs: [sample](examples/sample.mmd) and [subgraph](examples/subgraph.mmd).

## Generated Visio result

See the exported drawing in the demo section above. Open the generated page in Visio to edit its nodes and labels; an exported PNG itself is not editable. The screenshot/GIF proof of moving a node and reloading source is still pending real recording.

## Supported syntax and limits

- `flowchart` / `graph` only, with an explicit TD, TB, LR, RL or BT direction; Chinese labels, branches, loops and subgraphs.
- Basic rectangles, rounded rectangles, diamonds and circles; other shapes may fall back to rectangles. A unified style is used. Custom CSS, icons, interactive behavior, dashed/thick styling and exact Mermaid layout fidelity are not guaranteed.
- Subgraphs are background boxes; connect edges to individual nodes, not subgraph borders.
- No sequence, class, ER or Gantt diagrams; no YAML front matter. Avoid initialization directives and click scripts.
- Large drawings may need manual connector routing. Generated pages do not overwrite the old drawing, and manual shape edits do not update Mermaid code.

## Requirements

Windows x64, 64-bit desktop Microsoft Visio, .NET Framework 4.8, and Chrome or Edge in a supported standard **system** installation directory. The release includes Node.js and Playwright Core, but not a browser. Verified previously on Visio LTSC Professional 2024, build 16.0.17932.21140; other Visio versions have not been verified. No support claim for 32-bit Visio, Visio web, macOS or Linux.

## FAQ and troubleshooting

- **No Mermaid tab?** Open a drawing, check that Visio is 64-bit, and ensure the extracted folder has not moved. Save and close all Visio windows before rerunning Install.ps1. Organization policies may prevent loading; ask your administrator rather than weakening security settings.
- **PowerShell blocks the script?** The package is unsigned. Review scripts and follow Windows/organization policy; this project does not disable protections.
- **Browser not found?** v1.0.0 searches system-installed Chrome/Edge paths, not arbitrary portable or per-user locations.
- **Syntax error or timeout?** Remove Markdown fences/YAML, start with `flowchart TD`, and try a small example. Split large flows.
- **Is it an AI tool?** No. You can ask an external model for compatible flowchart code, then paste it here. See the [optional prompt](docs/llm-workflow.md). Do not send confidential material to an unapproved service.
- **Where are logs?** `work/plugin.log` and `work/last.mmd` live relative to the extracted bundle root. Remove sensitive data before [filing an issue](https://github.com/KIVE07-coder/visio-mermaid-addin/issues/new/choose).

## Build from source

Install standard Windows Node.js (including npm) and the .NET Framework 4.x x64 compiler, then run in the repository root:

```powershell
.\scripts\Build.ps1
# Or specify the tools:
.\scripts\Build.ps1 -NodeExe 'D:\Tools\node.exe' -NpmCmd 'D:\Tools\npm.cmd'
```

Output: `dist/VisioMermaid-v1.0.0-win-x64`. The first build needs internet for pinned Playwright Core 1.57.0; Mermaid 11.12.2 is bundled. The script neither installs nor registers the add-in. Before distributing your own build, add the official license matching the Node.js binary used. Build.ps1 is unchanged: it copies README.md but does not currently copy README.zh-CN.md or docs/ into a runtime bundle; documentation links there are intended for GitHub browsing.

## Privacy, security and licenses

Conversion runs locally; the renderer blocks page network requests and uses Mermaid strict mode. This is not a claim that Windows, Visio or the browser never performs its own networking. `work/last.mmd` retains the last input; error logs may contain sensitive data. Do not publish a used runtime directory. Configurable temporary files use `work/tmp`; application-managed caches may still use system directories.

The add-in is unsigned. Review it before installation. Installation writes current-user COM/add-in registry entries; uninstallation removes those entries. Keep source/diagnostic files private as appropriate. Project code: [MIT](LICENSE). Third-party licenses: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) and [Mermaid license](assets/MERMAID-LICENSE.txt). This independent project is not affiliated with Microsoft or Mermaid. Promotional drafts are in [docs/promotion](docs/promotion/launch-posts.md); nothing has been posted automatically.

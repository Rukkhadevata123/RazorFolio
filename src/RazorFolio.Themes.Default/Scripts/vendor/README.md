# 内置浏览器依赖（Vendored Libraries）

RazorFolio 将所有前端第三方库直接嵌入默认主题程序集，并在构建站点时复制到输出目录的 `assets/` 下。站点构建与读者浏览均不依赖 npm、外链 CDN 或后端渲染服务。

## 依赖总览

| 库 | 版本 | 许可证 | 加载方式 |
| --- | --- | --- | --- |
| **highlight.js** | `11.11.1` | BSD 3-Clause（`highlight-LICENSE.txt`） | 仅含代码块的页面按需加载 |
| **@mermaid-js/tiny** | `12.3.0` | MIT（`mermaid-LICENSE.txt`） | 仅含 `mermaid` 围栏的页面按需加载 |
| **KaTeX** | `0.19.1` | MIT（`katex/LICENSE.txt`） | 仅含数学公式节点的页面按需加载 |

---

## highlight.js

- **版本**：`11.11.1`（BSD 3-Clause，上游许可证：<https://raw.githubusercontent.com/highlightjs/highlight.js/11.11.1/LICENSE>）
- **合并顺序**（文件间以单个 LF 换行拼接为 `highlight.min.js`）：
  1. <https://raw.githubusercontent.com/highlightjs/cdn-release/11.11.1/build/highlight.min.js>
  2. <https://raw.githubusercontent.com/highlightjs/cdn-release/11.11.1/build/languages/cmake.min.js>
  3. <https://raw.githubusercontent.com/highlightjs/cdn-release/11.11.1/build/languages/dockerfile.min.js>
  4. <https://raw.githubusercontent.com/highlightjs/cdn-release/11.11.1/build/languages/powershell.min.js>
- **拼接产物 SHA-256（LF）**：`8ef1e46c2ad0a6ca3afea954f4c83529f3b9ca36d0f7bfd229fdde887acda42a`
- **集成说明**：使用上游常用语言集 + CMake/Dockerfile/PowerShell；关闭自动语言猜测，未标注或未识别的语言保持纯文本；语法配色统一定义于 `Styles/code.css`。

## Mermaid Tiny

- **版本**：`@mermaid-js/tiny 12.3.0`（MIT，上游：<https://github.com/mermaid-js/mermaid>）
- **来源包**：<https://registry.npmjs.org/@mermaid-js/tiny/-/tiny-12.3.0.tgz>
- **文件映射**：`mermaid.tiny.js` 取自原包 `package/dist/mermaid.tiny.js`（2,852,578 字节，未修改），`mermaid-LICENSE.txt` 取自 `package/LICENSE`
- **归档 SHA-512（base64）**：`90BO2kQvmQWj9YjBX2IsLHCw61rN69dPTn5wFfDu+b9aT7qtzfzTA3wpKWeaRAKK85refSo9How5EOeY39DWfA==`
- **脚本 SHA-256**：`c41f5236091b83f524c4940f97a16b2b14a76f21ff84aea4fd6b66421d8a2a9a`
- **集成说明**：Tiny 构建支持流程图、时序图等常用图表，不包含 mindmap、architecture、图内 KaTeX 与 ELK 布局。由 `Scripts/mermaid.js` 在存在 Mermaid 代码块时动态加载。

## KaTeX

- **版本**：`0.19.1`（MIT，上游：<https://github.com/KaTeX/KaTeX>）
- **来源包**：<https://registry.npmjs.org/katex/-/katex-0.19.1.tgz>
- **文件映射**：`katex/katex.min.js`、`katex/katex.min.css` 与 `katex/fonts/` 下全部 60 个字体文件均原样取自 `package/dist/`，`katex/LICENSE.txt` 取自 `package/LICENSE`
- **归档 SHA-512（base64）**：`jG8uKntjSEcm2EpQOh0XturpPuuC9r3Sq5HLHdsFdWZT27E672SF19QEi+of0/YeOy15lDgRhKvr5614uRrEfA==`
- **脚本 SHA-256**：`fa140498b8cfc8302cbe5e7cb1bdbc1f952bc38b3fa258ede09e73edbf9a74bc`
- **样式 SHA-256**：`00e0b094171b07f58422075f469b4feac2b2f7bce1aeec943c08da4d697f4dcf`
- **集成说明**：保持 `assets/katex/` 相对字体路径结构不变；由 `Scripts/math.js` 仅针对 Markdig 解析出的公式节点渲染 HTML + MathML（禁用 `trust`，每个公式隔离宏作用域，失败时保留原始 TeX 源码）。

## 升级核查清单

- `.gitattributes` 已禁止对这些二进制/压缩脚本执行换行转换，更新时请保持上游字节原样。
- 每次升级须同步更新本文件的版本号、上游链接、校验和与对应 `LICENSE` 文件，并验证实际文章中的代码、图表、公式渲染及打印输出。

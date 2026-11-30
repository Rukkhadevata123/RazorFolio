# RazorFolio

RazorFolio 是使用 C# 与 .NET 11 编写的静态博客生成器。单文件命令行工具 `rf` 将 Markdown 内容和构建期预编译的 Razor 模板生成纯静态 HTML 站点，Windows 与 Linux 原生版解压即用，无需安装 .NET 或 Node.js。

## 核心特性

- **零运行时依赖**：原生 AOT 分发，无外部 CDN 与前端打包链路，离线即可构建与浏览。
- **Material 3 Expressive 默认主题**：基于 `oklch()` 的动态主题色、三态明暗切换（跟随系统 / 浅色 / 深色）、悬浮毛玻璃顶栏、自适应文章卡片密度、阅读进度条与纯净打印样式。
- **开箱即用的写作能力**：分类、标签、年份归档、精选文章、相关文章推荐、目录跟随、`Ctrl + K` 站内全文搜索、图片预览，以及内置代码高亮、Mermaid 流程图与 KaTeX 数学公式。
- **构建期质量检查**：支持本地链接、静态资源、大小写与标题锚点校验（`--strict-links`），静态资源自动内容哈希并清理过期产物。

## 快速开始

从 [Releases](https://github.com/Rukkhadevata123/RazorFolio/releases) 下载对应平台的原生包并解压，在解压目录下运行（Windows 请将 `./rf` 替换为 `.\rf.exe`）：

```bash
./rf new ../my-blog
./rf dev --site ../my-blog
```

打开 `http://127.0.0.1:8080/`，编辑 `my-blog/content/hello.md` 即可实时刷新预览。

### 站点目录结构

```text
my-blog/
├── content/          # Markdown 文章与普通页面
├── static/           # 图片、附件、favicon.svg 与 custom.css
├── razorfolio.json   # 站点与主题配置（可省略）
├── public/           # 正式构建产物（部署时上传整个目录）
└── .razorfolio/      # 开发预览缓存与构建产物清单
```

## 常用命令

按 `Ctrl+C` 停止 `dev` 或 `preview`。

| 命令 | 说明 |
| --- | --- |
| `rf new <dir>` | 在不存在或为空的目录初始化站点 |
| `rf dev --site <dir> [--port 8080]` | 启动开发预览（含草稿与文件监听自动刷新） |
| `rf build --site <dir> [--url <url>] [--strict-links]` | 生成正式站点（排除草稿），可选覆盖部署 URL 或启用严格链接检查 |
| `rf preview --site <dir> [--directory public] [--port 8080]` | 本地预览已生成的静态产物，默认目录为 `public/` |
| `rf --help` / `rf --version` | 查看帮助或版本信息 |

## 文档导航

| 主题 | 文档 |
| --- | --- |
| 原生包下载、校验与升级 | [使用原生包](docs/native-package.md) |
| 站点信息、主题定制、子路径与分享预览 | [配置站点和主题](docs/configuration.md) |
| Front Matter、Markdown 扩展、公式图表与链接检查 | [写文章](docs/writing.md) |
| 通过 GitHub Actions 自动部署 | [部署到 GitHub Pages](docs/github-pages.md) |
| 打包原生版与发布 Release | [构建与发布](docs/releasing.md) |

## 从源码开发

安装 [global.json](global.json) 指定的 .NET SDK 后，在仓库根目录运行（命令参数与 `rf` 一致）：

```bash
dotnet run --project src/RazorFolio.Cli -- new ../my-blog
dotnet run --project src/RazorFolio.Cli -- dev --site ../my-blog
```

修改 C#、Razor 模板或内置前端资源后，重启命令即可重新编译并预览。CI 与本地回归检查命令如下（测试站点生成于 `artifacts/regression/`）：

```bash
dotnet build -c Release --artifacts-path artifacts/build
dotnet run --project tests/RazorFolio.RegressionTests -c Release --no-build --artifacts-path artifacts/build
```

### 仓库结构

| 项目 | 职责 |
| --- | --- |
| [src/RazorFolio.Cli](src/RazorFolio.Cli) | 命令行入口、本地预览服务器与文件监听 |
| [src/RazorFolio.Core](src/RazorFolio.Core) | 配置解析、Markdown 处理、链接检查与站点构建 |
| [src/RazorFolio.Themes.Default](src/RazorFolio.Themes.Default) | 默认 Razor 模板、MD3 样式与前端脚本 |
| [src/RazorFolio.TemplateCompiler](src/RazorFolio.TemplateCompiler/README.md) | 构建期将 `.cshtml` 模板预编译为 C# |

本项目亦使用自身构建在线文档站，本地运行方式见 [文档站说明](docs-site/README.md)。

## 许可证

代码采用 [MIT](LICENSE) 许可证。原生包依赖许可见 [licenses](licenses/README.md)，内置浏览器库许可与校验信息见 [vendor](src/RazorFolio.Themes.Default/Scripts/vendor/README.md)。

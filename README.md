# RazorFolio

RazorFolio 是用 C# 和 .NET 11 编写的静态博客生成器。用 Markdown 写文章，运行 `rf build` 即可生成能部署到静态托管服务的博客。Windows x64 和 Linux x64 原生包无需安装 .NET 或 Node.js。Linux 系统需提供 glibc 和 ICU。

| 桌面首页 · 浅色 | 手机阅读 · 深色 |
| --- | --- |
| ![溪谷手记的首页、精选文章和作者卡片](docs/screenshots/home.png) | ![手机上的文章标题、目录和正文](docs/screenshots/article.png) |

## 核心特性

- **离线建站**无需前端打包工具或外部 CDN。Razor 模板在构建时预编译，代码高亮、Mermaid 和 KaTeX 随程序分发。
- **Material 3 Expressive 默认主题**提供四套配色，可跟随系统或手动切换明暗。文章支持目录跟随、图片预览、代码复制和浅色打印。
- 读者可按分类、标签或年份浏览，查看精选文章和相关文章，或用 `Ctrl + K` **搜索全文**。
- 发布前加上 **`--strict-links`**，检查 Markdown 中的本地页面、资源、路径大小写和锚点。链接检查失败时会保留上一版输出。

## 快速开始

从 [Releases](https://github.com/Rukkhadevata123/RazorFolio/releases) 下载对应平台的原生包及同名 `.sha256` 文件。[校验并解压](docs/native-package.md#校验下载文件)后，在解压目录下运行以下命令。Windows PowerShell 用户将 `./rf` 换成 `.\rf.exe`。

```bash
./rf new ../my-blog
./rf dev --site ../my-blog
```

打开 `http://127.0.0.1:8080/`，编辑 `my-blog/content/hello.md` 即可实时刷新预览。

按 `Ctrl+C` 停止开发预览，再构建并检查正式站点。

```bash
./rf build --site ../my-blog --strict-links
./rf preview --site ../my-blog
```

确认效果后，将 `my-blog/public/` 里的文件部署到网站根目录。部署在子路径时，先在[站点配置](docs/configuration.md#部署路径404-与订阅)中填写含子路径的 `url`，再重新构建。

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
| 原生包下载、校验与安装 | [使用原生包](docs/native-package.md) |
| 站点信息、主题定制、子路径与分享预览 | [配置站点和主题](docs/configuration.md) |
| Front Matter、Markdown 扩展、公式图表与链接检查 | [写文章](docs/writing.md) |
| 通过 GitHub Actions 自动部署 | [部署到 GitHub Pages](docs/github-pages.md) |
| 打包原生版与发布 Release | [构建与发布](docs/releasing.md) |

## 从源码开发

安装 [global.json](global.json) 指定的 .NET 11 SDK（`11.0.100` 或同一功能带的稳定补丁版本），在仓库根目录运行以下命令。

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

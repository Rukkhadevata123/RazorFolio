# 文档站说明

RazorFolio 使用自身将仓库根目录的 [README.md](../README.md) 与 `docs/*.md` 构建为在线文档站。

## 准备脚本的职责

[prepare-docs.cs](../build/prepare-docs.cs) 会将文档整理到临时站点目录，完成以下处理：

1. 为各篇指南写入标题、摘要、分类、标签和精选标记。快速入门采用 2.0.0 发布日期，在首页排在首位，并保留 README 原有的 `#razorfolio` 锚点。
2. 为章节标题补齐与 GitHub 一致的显式锚点（`{#id}`），确保 `--strict-links` 校验通过。
3. 将指向源码文件的相对链接重写为对应提交的 GitHub 链接。
4. 复制 `docs/workflows/*.yml` 为 `static/docs/workflows/*.yml.txt` 供直接浏览与下载（保存到博客仓库时去掉末尾 `.txt`）。
5. 将 `docs/screenshots/*.png` 复制到站点的同名静态路径，让 README 中的截图可以从本地和部署子路径加载。
6. 复制 [static](static/) 目录下的图标、首页插图和自定义样式。它们只用于本站，配合 [razorfolio.json](razorfolio.json) 中的导航、首页和项目卡片配置生效。

## 本地构建与预览

使用 [global.json](../global.json) 指定的 .NET SDK，在仓库根目录依次执行：

```bash
dotnet run --file build/prepare-docs.cs --artifacts-path artifacts/docs-tools -- --output artifacts/docs-site
dotnet run --project src/RazorFolio.Cli -- build --site artifacts/docs-site --strict-links
dotnet run --project src/RazorFolio.Cli -- preview --site artifacts/docs-site
```

- 准备脚本要求 `--output` 指向尚不存在或为空的目录；重复准备前请清理旧目录或换用新路径。
- 如果仅修改了生成器或默认主题，直接重新执行 `build` 即可。

## 自动部署

[Documentation](../.github/workflows/docs-pages.yml) 工作流会在 PR 中使用子路径执行 `--strict-links` 校验；合并到 `main` 后自动部署至本仓库 GitHub Pages（需在仓库 **Settings → Pages** 中将 Source 设为 **GitHub Actions**）。

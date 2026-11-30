# 部署到 GitHub Pages

博客仓库根目录放置 `content/`，以及可选的 `static/` 和 `razorfolio.json`。按部署方式选用一份工作流模板复制到博客仓库的 `.github/workflows/pages.yml` 并提交到默认分支即可。

## 选择工作流模板

| 场景 | 适用说明 | 模板文件 |
| --- | --- | --- |
| **Actions 直接部署**（推荐） | 直接部署到当前仓库的 GitHub Pages，无需额外 PAT | [github-pages.yml](workflows/github-pages.yml) |
| **Git 分支发布** | 将生成的 `public/` 推送到当前仓库的产物分支，或独立 Pages 仓库（如 `<user>.github.io`） | [github-pages-branch.yml](workflows/github-pages-branch.yml) |

两份模板均会从 [Releases](https://github.com/Rukkhadevata123/RazorFolio/releases) 下载 Linux 原生包、校验 SHA-256 后执行构建。复制模板后请将 `RAZORFOLIO_DEFAULT_VERSION` 改为目标已发布版本号（不带 `v` 前缀）；手动触发工作流时也可通过 `razorfolio_version` 临时覆盖。

## 方式一：Actions 直接部署

1. 在博客仓库打开 **Settings → Pages**，将 Source 设为 **GitHub Actions**（自定义域名同样在此配置）。
2. 在 **Actions → Deploy blog to GitHub Pages → Run workflow** 选择源码分支并运行。
3. 等待完成，从 `github-pages` 环境链接访问站点。

此模式直接从 Pages 配置读取部署 URL 并通过内置 `GITHUB_TOKEN` 发布，无需管理部署密钥。

## 方式二：Git 分支发布

1. 确定目标仓库与产物分支（若推送到当前仓库，产物分支必须与源码分支及默认分支分开）。
2. 在源码仓库 **Settings → Secrets and variables → Actions** 中添加 `PAGES_DEPLOY_TOKEN`（使用 Fine-grained Token 时，选中目标仓库并授予 **Contents: Read and write** 权限）。
3. 在 **Actions → Publish blog to a Git branch → Run workflow** 填写以下参数运行：

| 输入参数 | 说明 | 示例 |
| --- | --- | --- |
| `target_repository` | 目标 `owner/repo`，留空则使用当前仓库 | `alice/alice.github.io` |
| `publish_branch` | 存放静态产物的分支，默认 `gh-pages` | `gh-pages` |
| `site_url` | 访客访问的完整 URL（含子路径或自定义域名） | `https://example.com/` |

4. 在目标仓库 **Settings → Pages** 中将 Source 设为 **Deploy from a branch**，选择对应产物分支与 **/(root)** 目录。

::: tip 自定义域名
当 `site_url` 为自定义域名时，工作流会自动在产物根目录生成 `CNAME`；仍需在目标仓库 Pages 设置与 DNS 服务商处完成域名绑定。详见 [GitHub Pages 发布源文档](https://docs.github.com/en/pages/getting-started-with-github-pages/configuring-a-publishing-source-for-your-github-pages-site)。
:::

## 严格检查与发布后验证

- 模板默认通过 `rf build --url` 注入线上地址；若希望存在断链或错误锚点时自动中止发布，在构建命令中追加 `--strict-links`（规则见[构建检查](writing.md#构建检查)）。
- 如需每次推送自动部署，可在模板的 `on:` 下加入 `push: { branches: [main] }`。
- 上线后建议抽查首页、搜索框、静态图片以及一个不存在的深层路径（验证 `404.html`）。若页面未及时更新，请检查 CDN 的 HTML 缓存（见[资源与缓存](configuration.md#资源与缓存)）。

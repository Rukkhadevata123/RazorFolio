# 使用原生包

RazorFolio 在 [Releases](https://github.com/Rukkhadevata123/RazorFolio/releases) 提供 Windows x64（`.zip`）与 Linux x64（`.tar.gz`）原生包。下载后解压到独立目录即可运行，无需安装 .NET 运行时。

::: tip 平台要求
Linux 原生包使用系统 glibc，构建基线记录在压缩包内的 `build-info.txt` 中。
:::

## 校验下载文件

建议在首次使用前用对应的 `.sha256` 文件核对压缩包完整性：

```bash
# Linux
sha256sum --check razorfolio-<version>-linux-x64.tar.gz.sha256
```

```powershell
# Windows (PowerShell)
Get-FileHash razorfolio-<version>-win-x64.zip -Algorithm SHA256
```

## 创建、预览与构建

在解压目录下运行以下命令（Windows 请将 `./rf` 替换为 `.\rf.exe`）：

```bash
# 1. 创建新站点（目标目录须不存在或为空）
./rf new ../my-blog

# 2. 启动开发预览（含草稿与热重载，默认端口 8080）
./rf dev --site ../my-blog
```

打开 `http://127.0.0.1:8080/`，编辑 `my-blog/content/hello.md` 即可看到实时更新。按 `Ctrl+C` 停止预览。

生成正式静态站点并本地验证：

```bash
# 正式构建（排除草稿，产物输出至 public/）
./rf build --site ../my-blog

# 预览正式产物（地址见终端输出）
./rf preview --site ../my-blog
```

- `dev` 与 `preview` 均支持 `--port <端口号>`。
- 部署时上传整个 `public/` 目录即可。

## 查看版本与升级

```bash
./rf --version
```

升级时将新版压缩包解压到新目录，直接用新版 `rf` 重新构建现有站点即可，无需迁移站点内容。

## 下一步

- [配置站点和主题](configuration.md) — 自定义标题、导航、Hero 首屏、作者卡片与自定义样式
- [写文章](writing.md) — Front Matter、图片附件、代码高亮、Mermaid 与数学公式
- [部署到 GitHub Pages](github-pages.md) — 用 GitHub Actions 自动构建并上线

本项目采用 MIT 许可证，随原生包分发的依赖许可证位于包内的 `licenses/` 目录。

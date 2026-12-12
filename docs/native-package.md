# 使用原生包

在 [Releases](https://github.com/Rukkhadevata123/RazorFolio/releases) 选择一个版本，下载对应平台的压缩包和同名 `.sha256` 文件，放在同一目录。Windows x64 使用 `.zip`，Linux x64 使用 `.tar.gz`。这两个包都包含 `rf`，无需另装 .NET 运行时。

Linux 原生包依赖系统的 glibc 和 ICU。使用精简镜像时，即使 `rf --version` 能正常输出，构建站点时仍可能提示找不到 ICU。以 Ubuntu 24.04 为例，安装 `libicu74` 后重新运行 `rf build` 即可。构建基线记录在压缩包内的 `build-info.txt` 中。

## 校验下载文件

在下载目录运行以下命令。将第一行的版本号改为压缩包文件名中的版本号，校验通过后再解压到新目录。

### Windows PowerShell

```powershell
$version = '2.0.0'
$archive = "razorfolio-$version-win-x64.zip"
$expected = ((Get-Content -Raw -LiteralPath "$archive.sha256").Trim() -split '\s+')[0]
if ((Get-FileHash -Algorithm SHA256 -LiteralPath $archive).Hash -ne $expected) {
    throw 'SHA-256 mismatch'
}
Expand-Archive -LiteralPath $archive -DestinationPath "razorfolio-$version"
Set-Location "razorfolio-$version"
.\rf.exe --version
```

### Linux

```bash
version=2.0.0
archive="razorfolio-$version-linux-x64.tar.gz"
sha256sum --check "$archive.sha256" &&
  mkdir "razorfolio-$version" &&
  tar -xzf "$archive" -C "razorfolio-$version" &&
  cd "razorfolio-$version" &&
  ./rf --version
```

## 创建、预览与构建

在解压目录下运行以下命令。Windows PowerShell 用户将 `./rf` 换成 `.\rf.exe`。

```bash
# 1. 创建新站点（目标目录须不存在或为空）
./rf new ../my-blog

# 2. 启动开发预览（含草稿与热重载，默认端口 8080）
./rf dev --site ../my-blog
```

打开 `http://127.0.0.1:8080/`，编辑 `my-blog/content/hello.md` 即可看到实时更新。按 `Ctrl+C` 停止预览。

生成正式静态站点后再启动本地预览。若构建失败，请先修复问题再运行 `preview`，以免把上一次的输出当成本次结果。

```bash
# 正式构建（排除草稿，产物输出至 public/）
./rf build --site ../my-blog --strict-links

# 预览正式产物（地址见终端输出）
./rf preview --site ../my-blog
```

- `dev` 与 `preview` 均支持 `--port <端口号>`。
- 设置了站点 `url` 时，`preview` 也会挂载该地址中的子路径。构建参数 `--url` 只影响当次构建。
- 部署时上传 `public/` 中的所有文件，保留目录结构。

## 构建检查与错误处理

- 严格模式发现本地坏链时退出码为 1，已有的 `public/` 和输出清单保持不变，初次失败也不会生成半成品。普通构建和 `dev` 仍会发出警告并更新页面。
- 检查范围包括首页、分页、归档、标签、分类和 404 页上的锚点。遇到 `RF1005` 时，请核对链接中的锚点与目标页面的元素 ID 是否一致。
- 严格模式会暂存渲染出的 HTML。站点越大，检查期间需要的内存越多。磁盘写入等其他错误仍按文件处理，无法保证整站回滚。
- RSS 内容中存在 XML 不允许的字符时，构建会指出 `feed.xml` 并返回 1。请检查站点与文章的标题和描述。

## 下一步

- [配置站点和主题](https://github.com/Rukkhadevata123/RazorFolio/blob/main/docs/configuration.md)
- [写文章](https://github.com/Rukkhadevata123/RazorFolio/blob/main/docs/writing.md)
- [部署到 GitHub Pages](https://github.com/Rukkhadevata123/RazorFolio/blob/main/docs/github-pages.md)

本项目采用 MIT 许可证，随原生包分发的依赖许可证位于包内的 `licenses/` 目录。

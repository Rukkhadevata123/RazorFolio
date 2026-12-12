# RazorFolio

RazorFolio 将 Markdown 文章和预编译的 Razor 模板生成静态博客。此 .NET 工具需要 .NET 11 和 ASP.NET Core 11 运行时。也可从 [GitHub Releases](https://github.com/Rukkhadevata123/RazorFolio/releases) 下载 Windows x64 或 Linux x64 原生包。

将工具目录加入 PATH 后，运行以下命令创建站点并启动开发预览。

```bash
rf new my-blog
rf dev --site my-blog
```

编辑 `my-blog/content/hello.md`，在浏览器打开 `http://127.0.0.1:8080/`。按 `Ctrl+C` 停止预览，再运行 `rf build --site my-blog --strict-links`。构建成功后，将 `my-blog/public/` 的内容上传到静态托管服务。

更多用法见 [RazorFolio 文档](https://github.com/Rukkhadevata123/RazorFolio#文档导航)。

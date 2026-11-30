# 原生包第三方许可证

本目录保存随 RazorFolio 原生包一并分发的 .NET 依赖许可证原文。升级依赖版本时请同步核对版本号与许可证内容。

| 文件 | 依赖与版本 | 许可证 |
| --- | --- | --- |
| [Markdig.txt](Markdig.txt) | [Markdig 1.6.0](https://github.com/xoofx/markdig/blob/1.6.0/license.txt) | BSD-2-Clause |
| [YamlDotNet.txt](YamlDotNet.txt) | [YamlDotNet 18.1.0](https://github.com/aaubry/YamlDotNet/blob/v18.1.0/LICENSE.txt) | MIT |

## 其余依赖说明

- **.NET 与 ASP.NET Core**：打包时直接从实际解析的运行时包复制许可证与第三方声明，确保与目标运行时版本一致。
- **内置浏览器库**：复用 [vendor](../src/RazorFolio.Themes.Default/Scripts/vendor/README.md) 目录中已有的许可证文件。
- **构建期工具**：源码生成器与 Razor 模板编译器仅参与编译，不进入原生分发包。

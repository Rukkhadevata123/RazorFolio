# 构建与发布

本页说明如何打包与发布 RazorFolio 程序本身。部署个人博客见[部署到 GitHub Pages](github-pages.md)，下载使用已发布程序见[使用原生包](native-package.md)。

## 通过 GitHub Actions 发布 Release（推荐）

完整工作流定义见 [native-packages.yml](../.github/workflows/native-packages.yml)。

1. 将准备发布的源码提交推送到 GitHub。
2. 打开 **Actions → Native packages → Run workflow**，选择已验收的分支，填写版本号（例如 `2.0.0`，**不要加 `v` 前缀**）。工作流会直接创建公开 Release，试打包请使用下方的本地命令。
3. 等待 Windows x64 与 Linux x64 打包验证以及 `release` 任务全部完成。
4. 在 **Releases** 核对标签（如 `v2.0.0`）的提交、自动生成的发行说明、两个平台的原生包及对应的 `.sha256` 文件。

::: tip 版本标签与预发布
工作流自动创建 `v<version>` 标签，使用 GitHub 生成的发行说明。带 `-` 后缀的版本号（如 `2.0.0-preview.1`）会自动标记为 Pre-release。
:::

## 本地生成 NativeAOT 原生包

### 前置工具链

安装 [global.json](../global.json) 指定的 .NET SDK 及对应平台的原生链接工具链（详见 [.NET NativeAOT 前置条件](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#prerequisites)）：

- **Windows x64**：Visual Studio Build Tools「使用 C++ 的桌面开发」（MSVC 生成工具 + Windows SDK）
- **Linux x64**：`clang`、`zlib1g-dev` 与 GNU `tar`（正式包在 Ubuntu 24.04 构建）

### 打包命令

在仓库根目录执行（Linux 将两处 `win-x64` 替换为 `linux-x64`）：

```bash
dotnet publish src/RazorFolio.Cli -c Release -r win-x64 \
  -p:PublishProfile=NativeAot -p:CreateNativePackage=true \
  -p:Version=2.0.0 -o artifacts/publish/win-x64
```

### 产物与自动验证

- 压缩包与 `.sha256` 校验文件输出到 `artifacts/releases/`，调试符号保留在 `artifacts/publish/`。
- 包内自动附带可执行程序、使用说明、第三方许可证与记录源码提交/SDK/构建基线的 `build-info.txt`。
- 打包目标（见 [NativePackage.targets](../build/NativePackage.targets)）会在生成校验和前自动解压并试跑 `--version`、`new` 与 `build` 进行端到端验证。
- 常用附加属性：`-p:NativePackageRoot=<空目录绝对路径>`、`-p:NativeBuildBaseline=<环境标识>`、`-p:SourceRevisionId=<提交号>`。

## .NET 全局/本地工具包

工具版需要 .NET 11 与 ASP.NET Core 11。以下命令在本地打包并将工具安装到项目的 `artifacts/tools` 目录。

```bash
dotnet pack src/RazorFolio.Cli -c Release -p:Version=2.0.0 -o artifacts/packages
dotnet tool install RazorFolio --version 2.0.0 --source ./artifacts/packages --tool-path ./artifacts/tools
./artifacts/tools/rf --version
```

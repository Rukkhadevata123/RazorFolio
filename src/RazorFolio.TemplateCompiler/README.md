# Razor 模板编译器

`RazorFolio.TemplateCompiler` 是构建期工具，负责将 [RazorFolio.Themes.Default](../RazorFolio.Themes.Default) 中的 `Views/**/*.cshtml` 预编译为强类型 C# 代码，使最终程序无需运行时 Razor 编译、兼容 NativeAOT 发布，也不依赖 `Microsoft.AspNetCore.App`。

## 工作原理

1. `RazorFolio.Themes.Default.csproj` 在 `CoreCompile` 前调用本工具。
2. 编译器借助当前 .NET SDK 内置的官方 Razor/Roslyn 组件，将模板生成到中间输出目录的 `Razor/RazorFolioTemplate_*.g.cs`（使用 `--artifacts-path artifacts/build` 时位于 `artifacts/build/obj/RazorFolio.Themes.Default/`）。
3. 每次构建同步核对模板清单：只覆盖内容变化的生成文件，并清理已删除模板对应的 `.g.cs`。
4. 项目引用显式隔离了 RID、自包含与 NativeAOT 属性，保证本工具仅运行于构建期，不进入最终发布产物。

## 模板编写约定

- **基类声明**：页面继承 `PageTemplate<TModel>`，局部模板继承 `RazorTemplate<TModel>`，通过 `@inherits` 显式指定。
- **强类型模型**：页面通过 `Metadata.Title`、`Description`、`CssClass` 等属性向布局传递元数据，不使用 `_ViewStart`、`ViewData`、Tag Helpers 或其他 MVC 服务。
- **局部模板调用**：使用 `@await PartialAsync(new Shared__Sidebar { Model = Model.Context })`。生成类名由相对于 `Views/` 的路径去扩展名并将目录分隔符替换为 `_` 得到（例如 `Shared/_Sidebar.cshtml` → `Shared__Sidebar`）；路径仅允许 ASCII 标识符字符。
- **编码安全**：普通表达式与属性默认自动 HTML 编码；`Raw(string)` 仅用于可信作者 HTML，内部通过 `HtmlContent` 避免重复编码。
- **并发渲染**：布局由 `RazorPageRenderer` 显式调用并传入 `LayoutModel`；每次渲染创建独立模板实例，支持并发并传递取消令牌。

## 修改与验证

- 模板中的 Razor 语法错误或 C# 类型错误会保留 `.cshtml` 源位置并直接阻断构建。
- 升级 [global.json](../../global.json) 中的 SDK 功能带或修改本编译器时，请重点验证：生成文件 diff、源位置诊断、增删模板后的增量重建，以及 NativeAOT 发布（见[构建与发布](../../docs/releasing.md)）。

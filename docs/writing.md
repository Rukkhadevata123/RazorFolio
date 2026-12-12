# 写文章

将 Markdown 文件放入站点的 `content/` 目录即可发布。输出路径默认保持目录结构，例如 `content/notes/hello.md` 会生成 `public/notes/hello.html`。

## 快速示例

```markdown
---
title: 第一篇文章
description: 列表与分享卡片中的简短摘要。
date: 2026-11-13
updated: 2026-11-14
category: [开发记录]
tags: [C#, 工具]
---

正文从这里开始。

## 安装 {#installation}

这一节可通过页面地址后的 `#installation` 定位。
```

## Front Matter 字段速查

未知 YAML 字段会被忽略。

| 字段 | 类型 / 格式 | 说明 |
| --- | --- | --- |
| `title` | 字符串 | 文章标题，省略时默认使用文件名 |
| `description` | 字符串 | 摘要；填写时卡片完整展示摘要，省略时首页自动采用紧凑卡片 |
| `date` | `yyyy-MM-dd` | 发布日期；文章按 `date` 倒序排列，同日按路径排序，无日期排在末尾 |
| `updated` | `yyyy-MM-dd` | 更新日期，适用于文章和普通页；若同时填写 `date` 则不得早于 `date` |
| `category` | 字符串列表 | 分类列表；多分类文章会在对应分组中分别出现 |
| `tags` | 字符串列表 | 标签列表，生成标签索引页并用于相关文章匹配 |
| `star` | 布尔值 | 设为 `true` 时标记为精选文章，在首页高亮并进入精选列表 |
| `draft` | 布尔值 | 设为 `true` 时仅在 `rf dev` 中生成，正式构建自动排除 |
| `article` | 布尔值 | 设为 `false` 表示普通页面（如关于页），不进入文章列表、归档与 RSS |
| `url` | 站内路径 | 自定义输出地址，须以 `.html` 结尾（如 `/posts/hello.html`） |
| `aliases` | 路径列表 | 在旧路径生成静态跳转页（如 `[/old.html]`） |
| `shareImage` | 路径或 URL | 单篇独立 Open Graph 分享图 |
| `license` | 对象 | 覆盖或隐藏单篇文章许可 |

::: tip 未来日期行为
带未来 `date` 的文章仍会在正式构建中发布；若暂不公开，请显式标记 `draft: true`。
:::

## 分类与相关文章

- **侧栏分组**：阅读页左侧栏按分类折叠分组，无分类文章归入末尾的「未分类」；当前文章所在分类自动展开，精选文章（`star: true`）同时置顶展示在「精选文章」区块。
- **相关文章推荐**：文章末尾最多推荐 3 篇同次构建中的文章。排序优先级为：**共同标签数（多者靠前）→ 同分类优先 → 文章原有顺序**；仅有相同分类亦可入选，无匹配时自动隐藏区块。

## 标题锚点与站内链接

- 正文开头的单个 `H1` 会被提取至文章头部并保留格式与锚点；其余章节使用 `H2`–`H6`，自动生成右侧跟随目录。
- 可用 `{#id}` 为标题指定固定锚点（例如 `## 安装 {#installation}`），修改标题文字后旧链接依然有效。
- 站内相对链接支持同页 `[安装](#installation)` 与跨页 `[另一篇说明](other.md#installation)`；相对 `.md` 路径从当前源文件所在目录解析，构建时自动改写为目标最终 URL（兼容自定义 `url`）。

## 图片与附件

将图片和附件放进 `static/`，在 Markdown 中引用时省略 `static/` 前缀，并按当前 Markdown 文件到站点根目录的层级写相对路径。例如引用 `static/images/hello/screenshot.png`：

| Markdown 文件位置 | 引用写法 |
| --- | --- |
| `content/hello.md` | `images/hello/screenshot.png` |
| `content/posts/hello.md` | `../images/hello/screenshot.png` |
| `content/posts/Linux/hello.md` | `../../images/hello/screenshot.png` |

```markdown
![运行截图](../images/hello/screenshot.png)
[下载示例](../files/example.zip)
```

- 相对路径会自动适配域名根目录与子路径部署，以及自定义 `url`；以 `/` 开头的路径按域名根目录解析。
- 填写了替代文本（`alt`）且原始宽或高不小于 `160px` 的图片自动支持点击灯箱预览；若需关闭单张图片预览，可在手写 `<img>` 上添加 `data-no-preview`。

## 分享预览

在 Front Matter 中指定 `shareImage` 即可覆盖全站默认分享图（站点级配置见[分享预览配置](configuration.md#分享预览)）：

```yaml
shareImage: images/article-share.png
```

上例对应 `static/images/article-share.png`，省略或留空时继承站点默认图。

## 文章许可

继承优先级为：**单篇 `license` > 站点默认 `license` > 不显示**（普通页仅在自身显式配置时显示）。

```yaml
# 覆盖为指定许可
license:
  name: CC BY-SA 4.0
  url: https://creativecommons.org/licenses/by-sa/4.0/deed.zh-hans
```

若要单独隐藏某篇文章的许可，写入 `license: { enabled: false }`；省略或写 `license: null` 则继承站点默认值。许可显示在正文末尾且在打印时保留。

## Markdown 扩展、代码与图表

内置支持 GFM 表格、任务列表、脚注、`[TOC]`，以及 `tip`、`warning`、`details` 自定义容器。代码围栏标明语言后会启用语法高亮与一键复制，未标注或未识别语言保留纯文本。

容器标题可以用反引号标记文件名或命令，例如 `` ::: tip 修改 `static/custom.css` ``。嵌套容器时，外层围栏用更多的冒号，例如外层四个、内层三个。

````markdown
::: tip 提示
这里是补充说明。
:::

```csharp
Console.WriteLine("Hello, RazorFolio!");
```

```mermaid
flowchart LR
    A[编写文章] --> B[构建网站] --> C[发布]
```
````

在文档站中的实际渲染效果如下：

::: tip 提示
这里是补充说明。
:::

```csharp
Console.WriteLine("Hello, RazorFolio!");
```

```mermaid
flowchart LR
    A[编写文章] --> B[构建网站] --> C[发布]
```

::: warning Mermaid Tiny 边界
Mermaid 使用内置的 Tiny 运行时按需加载，支持流程图、时序图等常见图表，不支持 `mindmap`、`architecture`、图内 KaTeX 与 ELK 布局。
:::

## 数学公式

内置 KaTeX 按需渲染行内公式（`$...$`）与块公式（独占一行的 `$$`），支持中文 `\text{}`、`aligned` 多行对齐与表格内公式。正文中的字面美元符号写作 `\$`；渲染失败或关闭 JavaScript 时保留原始源码。

```markdown
能量与质量的关系为 $E = mc^2$。

$$
\sum_{i=1}^{n} i = \frac{n(n+1)}{2}
$$
```

渲染效果：能量与质量的关系为 $E = mc^2$。

$$
\sum_{i=1}^{n} i = \frac{n(n+1)}{2}
$$

## 阅读体验与快捷键

- **站内全文搜索（`Ctrl + K`）**：覆盖标题、标签与正文，空格分隔多词同时匹配；支持 `↑↓` 选择、`Enter` 打开、`Esc` 关闭（正式构建自动排除草稿）。
- 默认主题提供四套配色，支持跟随系统、浅色和深色模式。在配色按钮上按 `Enter` 打开菜单，用上下方向键选择，`Enter` 确认，`Esc` 取消。
- **阅读辅助**：自动估算阅读时间（东亚文字 300 字/分，英文与代码 200 词/分，向上取整且至少 1 分钟）、顶部阅读进度条、目录实时跟随、图片灯箱缩放与一键浅色打印。

## 构建检查

`rf build` 与 `rf dev` 自动检查 Markdown 中的本地链接、图片、附件与锚点。默认情况下，构建会报告警告并写出页面。建议在发布前运行严格检查。

```bash
rf build --site ./blog --strict-links
```

严格模式会在写入前检查所有本地链接。若发现错误，`rf` 会报告源文件、行列号和原始链接，返回退出码 `1`，并保留已有的站点输出和清单。检查锚点时使用本次渲染得到的页面，包括首页和归档等列表页。别名按跳转目标的锚点检查。

### 诊断代码说明

| 代码 | 含义 |
| --- | --- |
| `RF1001` | 本地目标未被本次构建生成（文件缺失、拼写错误或指向未发布的草稿） |
| `RF1002` | 路径大小写与实际生成目标不一致（在区分大小写的 Linux 托管环境会 404） |
| `RF1003` | 本地链接超出了站点配置的部署子路径 |
| `RF1004` | 本地 URL 非法或包含反斜杠 `\`（请统一使用正斜杠 `/`） |
| `RF1005` | 目标页面中未找到对应的标题锚点或元素 ID（区分大小写） |

手写 HTML 中的链接、配置链接与外部网址不在本地 Markdown 链接检查范围内。同一输出目录应串行构建，正文 HTML 按可信作者内容处理。

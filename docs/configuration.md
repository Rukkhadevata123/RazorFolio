# 配置站点和主题

在站点根目录创建 `razorfolio.json`，仅填写需要自定义的字段即可。未知 JSON 字段会在构建时报错，避免拼写错误被静默忽略。

## 最小配置示例

```json
{
  "title": "我的博客",
  "description": "记录开发与日常。",
  "url": "https://example.com/blog/",
  "navigation": [
    { "text": "首页", "link": "index.html" },
    { "text": "关于", "link": "about.md" }
  ]
}
```

## 站点级字段

完整定义见 [SiteConfiguration.cs](../src/RazorFolio.Core/Configuration/SiteConfiguration.cs)。

| 字段 | 默认值 | 说明 |
| --- | --- | --- |
| `title` | `"RazorFolio"` | 站点名称，用于页面标题与 RSS |
| `description` | 无 | 站点简介，用于页面描述与 Open Graph 摘要 |
| `language` | `"zh-CN"` | HTML `lang` 属性 |
| `pageSize` | `20` | 首页每页文章数，须为正整数 |
| `url` | 无 | 正式站点的完整 URL（含部署子路径），用于生成 canonical、RSS 与 sitemap |
| `navigation` | `[]` | 顶栏导航链接列表，支持相对 `.md` 路径与外部 URL |
| `license` | 无 | 全站默认文章许可（`name`、可选 `url`、默认 `true` 的 `enabled`） |
| `shareImage` | 无 | 全站默认分享预览图（相对站点根目录或完整 HTTP/HTTPS 地址） |

::: tip 链接解析规则
配置中的相对链接和图片均从**站点根目录**解析。指向 `.md` 的导航链接会自动解析为该页面的最终输出地址。
:::

### 全站默认许可示例

```json
{
  "license": {
    "name": "CC BY 4.0",
    "url": "https://creativecommons.org/licenses/by/4.0/deed.zh-hans"
  }
}
```

单篇文章覆盖或关闭许可的方法见[文章许可](writing.md#文章许可)。

## 默认主题配置

默认主题采用 **Material 3 Expressive** 视觉风格，内置动态 OKLCH 主题色切换、三态明暗模式（跟随系统 / 浅色 / 深色）、悬浮毛玻璃顶栏与自适应文章卡片密度。通过 `theme` 对象可定制站点展示内容，完整定义见 [ThemeOptions.cs](../src/RazorFolio.Core/Configuration/ThemeOptions.cs)。

```json
{
  "theme": {
    "brand": { "text": "我的博客", "image": "images/logo.png" },
    "hero": {
      "title": "欢迎来访",
      "description": "首页介绍。",
      "image": "images/hero.png",
      "fullScreen": true,
      "background": { "mode": "bing", "image": "images/background.jpg" }
    },
    "profile": {
      "name": "作者名",
      "avatar": "images/avatar.png",
      "description": "一句话签名",
      "bio": "简短的自我介绍。",
      "links": [{ "text": "关于", "link": "about.md" }]
    },
    "sidebar": [{ "text": "关于", "link": "about.md" }],
    "footer": "页脚文字"
  }
}
```

| 字段 | 说明 |
| --- | --- |
| `brand` | 左上角站点标识文字与图标；省略 `text` 时沿用站点 `title` |
| `hero` | 首页大圆角首屏卡片；`fullScreen` 控制首屏高度比例；`background.mode` 支持 `none`（MD3 极简色调报头）、`image`（静态图片）或 `bing`（在线壁纸，加载失败时自动回退至指定图片或动态流光背景） |
| `profile` | 首页右侧作者名片，`name` 为必填；省略整个对象即可隐藏名片 |
| `sidebar` | 阅读页左侧分类列表下方的快捷链接；分类与精选由[文章信息](writing.md#分类与相关文章)自动生成 |
| `footer` | 页脚自定义文字 |

### 静态图标与自定义样式

- **站点图标**：放置 `static/favicon.svg`。
- **自定义样式**：放置 `static/custom.css`，样式内相对路径从站点根目录解析。默认主题通过 `--seed-h` / `--seed-c` 与 `--md-*` CSS 变量派生全站色阶，在 `custom.css` 中覆盖少量变量即可统一定制配色。
- 代码和日期等使用 `--font-mono`。浏览器依次查找本地 Google Sans Code、GoogleSansCode NFM、Cascadia Code、JetBrains Mono、`ui-monospace`、Consolas 和 `monospace`，无需联网下载字体。若要优先使用自己的字体，可在 `static/custom.css` 中写入 `:root { --font-mono: "My Mono", monospace; }`。
- **静态图片映射**：例如配置中的 `images/logo.png` 对应文件 `static/images/logo.png`。

## 部署路径、404 与订阅

- **根目录部署**：设置 `"url": "https://example.com/"`。
- **子路径部署**：设置完整子路径，例如 `"url": "https://example.com/blog/"`。
- **临时覆盖 URL**：正式构建时可通过命令行覆盖配置，不修改 `razorfolio.json`：

```bash
rf build --site ./blog --url https://example.com/blog/
```

URL 须为不含凭据、查询参数与片段的完整 HTTP(S) 地址。`rf preview` 会按配置中的 `url` 挂载子路径前缀，方便本地验证子路径部署效果。

配置了站点 URL 后，正式构建会额外生成：

| 产物 | 说明 |
| --- | --- |
| `canonical` 与 Open Graph | 写入页面 `<head>`，草稿与 404 不输出 |
| `feed.xml` | 收录最新 20 篇文章及摘要，发布时间取 `date` 的 UTC 零点（`dev` 不生成） |
| `sitemap.xml` | 更新时间优先取 `updated`，其次取 `date`；汇总页省略更新时间（`dev` 不生成） |
| `404.html` | 保留错误页，自动按站点入口定位资源；`dev` 与 `preview` 访问缺失路径返回 HTTP 404 |

## 分享预览

配置了站点 URL 后，页面自动输出 Open Graph 元数据：

- **标题与摘要**：默认取文章标题与 `description`（缺省回退站点 `description`）。
- **默认分享图**：将图片放到 `static/images/share.png`，在顶层配置 `"shareImage": "images/share.png"`（也支持完整 HTTP/HTTPS URL）。
- **路径规则**：相对路径始终从站点根目录解析（开头 `/` 同效），禁止包含 `..`、凭据或片段。

单篇文章可单独覆盖分享图，见[文章分享预览](writing.md#分享预览)。

## 资源与缓存

主题 CSS、JavaScript、KaTeX 字体、`custom.css` 与搜索索引在正式构建时均采用**内容哈希文件名**；内容变化后 HTML 引用会自动更新，旧哈希文件由构建清单自动清理。作者自备的图片与附件保留原始路径。

::: warning 缓存排查
如果重新部署后浏览器仍显示旧样式或旧内容，请优先检查托管平台或 CDN 对 HTML 文件的缓存策略。
:::

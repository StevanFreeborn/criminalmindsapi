namespace CriminalMinds.Api.Common;

internal static class ScalarBranding
{
  public const string Css = """
    .light-mode,
    .scalar-app.light-mode {
      --scalar-color-accent: #912718;
      --scalar-color-1: #241f1d;
      --scalar-color-2: #5c514d;
      --scalar-color-3: #837570;
      --scalar-background-1: #ffffff;
      --scalar-background-2: #fbf7f6;
      --scalar-background-3: #f4e8e6;
      --scalar-background-accent: #91271814;
      --scalar-border-color: #e7d5d2;
      --scalar-color-ghost-hover: #f6e9e7;
      --scalar-sidebar-color-active: #912718;
      --scalar-sidebar-item-hover-background: #f6e9e7;
      --scalar-sidebar-border-color: #e7d5d2;
      --scalar-button-1: #912718;
      --scalar-button-1-color: #ffffff;
      --scalar-button-1-hover: #7a2014;
      --scalar-font: system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", "Noto Sans", "Liberation Sans", Arial, sans-serif;
      color-scheme: light;
    }

    .dark-mode,
    .scalar-app.dark-mode {
      --scalar-color-accent: #e0705c;
      --scalar-color-1: #f3ece9;
      --scalar-color-2: #c4b6b0;
      --scalar-color-3: #95847e;
      --scalar-background-1: #171312;
      --scalar-background-2: #1f1a18;
      --scalar-background-3: #2a2320;
      --scalar-background-accent: #e0705c24;
      --scalar-border-color: #3a302c;
      --scalar-color-ghost-hover: #2b2320;
      --scalar-sidebar-color-active: #e0705c;
      --scalar-sidebar-item-hover-background: #2b2320;
      --scalar-sidebar-border-color: #3a302c;
      --scalar-button-1: #b33a28;
      --scalar-button-1-color: #ffffff;
      --scalar-button-1-hover: #c94a35;
      --scalar-scrollbar-color: #ffffff2e;
      --scalar-scrollbar-color-active: #ffffff5c;
      --scalar-font: system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", "Noto Sans", "Liberation Sans", Arial, sans-serif;
      color-scheme: dark;
    }

    .cm-docs-header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: .75rem;
      padding: .75rem 1.25rem;
      border-bottom: 1px solid var(--scalar-border-color);
      font-family: system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", "Noto Sans", "Liberation Sans", Arial, sans-serif;
    }

    .cm-docs-logo {
      display: flex;
      align-items: center;
      color: inherit;
      text-decoration: none;
    }

    .cm-docs-logo img {
      display: block;
      width: 60px;
      height: auto;
    }

    .cm-docs-links {
      display: flex;
      gap: 1rem;
      font-size: 1rem;
    }

    .cm-docs-links a {
      color: var(--scalar-color-accent);
      text-decoration: none;
    }
    """;

  public const string Header = """
    <div class="cm-docs-header">
      <a class="cm-docs-logo" href="/" aria-label="criminalmindsapi home">
        <img src="/favicon.svg" alt="logo" width="60" height="100%" />
      </a>
      <div class="cm-docs-links">
        <a href="/">Home</a>
        <a href="https://github.com/StevanFreeborn/criminalmindsapi" target="_blank" rel="noreferrer">GitHub</a>
      </div>
    </div>
    """;
}

# NanoPopupManager

A small, dependency-free **priority-queued popup manager** for Unity uGUI.

- One active popup at a time — no overlapping; the rest wait in a queue
- Priority + FIFO ordering, with a per-popup duplicate policy (`Unique`)
- Pluggable animation module and a scriptable popup catalog
- Unity-independent queue core with EditMode tests

## Install

Unity Package Manager → **Add package from git URL…**:

```
https://github.com/LuchunPen/NanoPopupManager.git?path=Packages/com.luchunpen.nanopopupmanager
```

Pin a version by tag: append `#1.0.0`. Requires Unity **2021.3+**.

## Docs

Full usage, setup and API: [`Packages/com.luchunpen.nanopopupmanager/README.md`](Packages/com.luchunpen.nanopopupmanager/README.md).
A ready-to-import **Basic Popups** sample ships with the package (Package Manager → Samples).

## License

MIT — see [LICENSE.md](Packages/com.luchunpen.nanopopupmanager/LICENSE.md).

# NanoPopupManager

A small, dependency-free popup manager for Unity uGUI.

- **One active popup at a time** — never overlaps unrelated popups; the rest wait in a queue.
- **Priority + FIFO** — more important popups jump the queue; equal priorities keep arrival order.
- **Per-popup duplicate policy** — mark a popup `Unique` so spam calls can't flood the queue.
- **Pluggable animation** — show/hide transitions are delegated to an external `PopupAnimator`; no animation code baked in.
- **Scriptable catalog** — a single asset is the source of truth for which popups exist.
- **Testable core** — the queue/priority logic is a plain C# class with EditMode tests.

## Installation

Unity Package Manager → **Add package from git URL…**:

```
https://github.com/LuchunPen/NanoPopupManager.git?path=Packages/com.luchunpen.nanopopupmanager
```

If you publish the package folder as the repository root, drop the `?path=` suffix.

Requires Unity **2021.3+**.

## Setup

1. **Add ids.** Add an entry for each popup to the `PopupId` enum.
2. **Create the catalog.** *Create → Nano3/UI/Popup Catalog*, then add a row per popup: its `PopupId`, prefab, default priority, and duplicate policy.
3. **Add the service.** Put a `PopupService` on a root `Canvas` (set that canvas's `sortingOrder` above your game UI). Assign the catalog and the transform that hosts popups (`_root`).
4. **Build a popup prefab.** Root has its own `Canvas` (+ `GraphicRaycaster`) and a component deriving from `PopupView`. Optionally assign a `PopupAnimator` on the prefab; leave it empty for instant show/hide.

## Usage

```csharp
[SerializeField] private PopupService _popups;

// simplest
_popups.Show(PopupId.RateUs);

// with data + callbacks + priority override
_popups.Show(
    PopupId.LevelComplete,
    payload: stars,
    onShowed: () => Analytics.Log("popup_shown"),
    onClosed: () => ContinueFlow());

// inspect state
if (_popups.IsAnyPopupActive) { /* something is showing or queued */ }
Debug.Log($"showing={_popups.Current?.Id}, queued={_popups.QueuedCount}");

// control
_popups.CloseCurrent(); // dismiss the active popup from code
_popups.ClearQueue();   // drop pending popups (e.g. on scene change)
```

A concrete popup subscribes its buttons in `OnPresent`, unsubscribes in `OnDismiss`, and calls `Close()` to dismiss:

```csharp
public class RateUsPopupView : PopupView
{
    [SerializeField] private Button _rateButton;
    [SerializeField] private Button _laterButton;

    protected override void OnPresent()
    {
        _rateButton.onClick.AddListener(Close);
        _laterButton.onClick.AddListener(Close);
    }

    protected override void OnDismiss()
    {
        _rateButton.onClick.RemoveListener(Close);
        _laterButton.onClick.RemoveListener(Close);
    }
}
```

## How it works

`Show()` never opens a popup synchronously — it enqueues a `PopupRequest` (sorted by priority),
and a single dispatcher in `LateUpdate` opens the head of the queue once nothing is showing.
Deferring to `LateUpdate` lets every `Show()` of the frame land in the queue first, so priority
is honored even for a burst of calls in the same frame.

Animation is delegated to the `PopupAnimator` assigned to a popup; `OnShowed` fires after the
show transition completes. With no animator, show/hide are instant.

## Animation module

Implement a `PopupAnimator` and assign it on the popup prefab:

```csharp
public class MyPopupAnimator : PopupAnimator
{
    public override void PlayShow(Action onComplete) { /* tween in, then */ onComplete?.Invoke(); }
    public override void PlayHide(Action onComplete) { /* tween out, then */ onComplete?.Invoke(); }
}
```

`InstantPopupAnimator` ships as a no-op placeholder.

## Sample

A **Basic Popups** sample ships with the package: a scene, a popup controller, a catalog,
and example popups. Import it from the Package Manager → select the package → **Samples → Import**.
It copies into `Assets/Samples/NanoPopupManager/<version>/Basic Popups`.

## Tests

EditMode tests for the queue core live in `Tests/Editor`. Run them via **Window → General → Test Runner → EditMode**.

## License

MIT — see [LICENSE.md](LICENSE.md).

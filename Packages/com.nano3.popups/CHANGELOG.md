# Changelog

All notable changes to this package are documented here.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-07-21

### Added
- `PopupService` — priority-queued popup dispatcher, one active popup at a time.
- `PopupQueue` — Unity-independent priority + FIFO queue core, covered by EditMode tests.
- `PopupView` — base popup component with pluggable `PopupAnimator` and lifecycle hooks.
- `PopupCatalog` — ScriptableObject registry of popups (id, prefab, default priority, duplicate policy) with editor-time validation.
- `PopupRequest`, `PopupId`, `PopupPriority`, `PopupDuplicatePolicy` — request and configuration types.
- `PopupAnimator` / `InstantPopupAnimator` — animation module contract and a no-op placeholder.
- Public state: `Current`, `IsShowing`, `QueuedCount`, `QueuedRequests`, `IsAnyPopupActive`.
- Control API: `CloseCurrent()`, `ClearQueue()`.
- **Basic Popups** sample (scene, controller, catalog, example popups).

# SDV Minigame Framework

In order to write Stardrop Pool, I wrote my own little framework for managing rendering objects and scenes.

## Entity

Simular to web development in HTML, entities (or elements) are defined in relation to one other through a parent-child relationship. This allows for easy management of objects in a scene.

A child of an element drawn within it's bounds, and subsequent entities are drawn below.

Entities can be defined as rows, which will display elements horizontally, or columns, which will display elements vertically.

### Coordinates

Entities are positioned in minigame units on a 400 by 224 screen. The pipeline converts to screen pixels once, just before `DrawSelf`, so entity code never deals with zoom or window size.

### Options

Every entity takes an `EntityOptions` object for its shared settings: key, anchor, position, layer depth, transitions, margin, padding, gap and size. Unset values fall back to defaults, and a subclass can supply its own defaults with `EntityOptions.Merge`.

### Positioning

- `Position.Relative` (default): the parent places the entity in its row or column flow, after its margins and the parent's padding.
- `Position.Absolute`: the entity stays at its own anchor and is skipped by the flow. Composites such as `Text` and `BallButton` position their children this way.
- `Position.Fixed`: the entity sits at the start of the parent's content area without taking up space in the flow, which suits popups and overlays.

Entities at the root of a scene are drawn at their own anchor. A negative width or height means the size follows the content.

### Filters and transitions

Children receive the color, offset, scale and layer depth already run through their parent's filters, then apply their own, so a parent's entering transition carries its children along.

## Scene

A scene owns a set of root entities, keyed by `GetKey()`. `SceneManager` constructs nothing itself: it calls `Initialize()` on a new scene to build its entities, then `Start()`, and keeps the previous scene drawing until its exit transitions finish. Scenes request a change by setting `_newScene`. When the minigame closes, the current scene gets `HandleQuit()` first, so a game in progress can record a forfeit.


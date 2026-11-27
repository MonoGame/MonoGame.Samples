# Getting Started with MonoGame

This repository contains the complete source code and examples for the "[Getting Started with MonoGame](https://docs.monogame.net/articles/tutorials/getting_started/index.html)" guide. This is the ultimate "get to know" MonoGame guide that walks through setting up your machine, installing an editor and the required tools, and finally walk through a very simple game, all using the latest and greatest from MonoGame.

The game has also been enhanced with the `StorageContainer` implementation introduced in `3.8.6` as a working example.

The completed game is a snake-like experience with a dungeon theme, featuring:

- Animated sprites with smooth movement.
- Tile-based level design.
- Sound effects and background music.
- Custom UI with menus and gameplay information.
- Visual effects using shaders.
- Complete gameplay loop with scoring and game states.

| ![Bat and Ball, the getting started project](https://docs.monogame.net/articles/tutorials/getting_started/06_a_basic_game/images/bat-and-ball-game.png) |
| :-------------------------------------------------------------: |
|                Bat and Ball, the getting started project                |

## Getting Started

Check out the [Getting Started with MonoGame](https://docs.monogame.net/articles/tutorials/getting_started/index.html) on the Learn site.

The source project contained here includes the finished project, plus the "[Storage Container](https://docs.monogame.net/articles/tutorials/getting_started/index.html)" for reference as well.

## Native vs Non-Native targets

The solution intentionally contains the following targets:

- DesktopGL    - Non-Native OpenGL.
- DesktopGL4   - Native OpenGL (new).
- DesktopVK    - Native Vulkan for Mac, Linux, Windows.
- WindowsDX12  - Native DX12 for Windows.

As the `StorageContainer` is only available to `Native` targets, an additional Compiler Constant was added to the Native platform `csproj` files so that the additional feature is only available for the newer platforms.

`<DefineConstants>$(DefineConstants);NATIVE</DefineConstants>`

Then in the shared code, a `#if` was used to limit the native feature only to the native targets.

```csharp
#if NATIVE
using Microsoft.Xna.Framework.Storage;
#endif
```

This ensures the common code compiles correctly whether a platform has a native MonoGame backend or not.

## Resources

For additional help and information:

- [MonoGame Documentation](https://docs.monogame.net/)
- [MonoGame Community Discord](https://discord.gg/monogame)
- [MonoGame GitHub Repository](https://github.com/MonoGame/MonoGame)

<a href="https://0rwx.com/">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/logos/AI-X-dark.svg">
    <img src="docs/logos/AI-X-light.svg" alt="AI:X, made by AI" title="AI:X, made by AI" width="96">
  </picture>
</a>

# Seventy-Three Hulls

> **This is an AI test project.** The project was made to see how well AI can create a short point & click adventure game by itself. Don't expect a polished game. In fact, it's a pretty bad game.

![Teo beside Tiller, a brain in a tank, while a blue lamp burns](docs/screenshots/tiller.png)

*Seventy-Three Hulls* is a short, dark, 90s-style pixel art adventure. Teo Marsh is an engineer sent to condemn the *Long Accord*, a silent station near Titan made of seventy-three ships fused together. Four minutes after she steps aboard, its engines start firing. Someone, or something, is still following orders.

## How did it turn out?

It works, but it's a bad game. It runs from start to finish, with six rooms, an inventory, a talkative computer, automatic saves, music and two endings. The writing is hard to follow, though, and the puzzles don't make much sense to a human player.

That gap is the most interesting result. AI agents also playtested the game, in the roles of a novice, an adventure veteran, a critic and a tester. They caught plenty of real faults, but the critic scored it 8.5 out of 10. The first human to play it to the end disagreed.

The game is left as it is, as a record of the test.

## How it was made

A person gave the direction and feedback. The rest was done by AI:

- **Design, story, code and small sprites:** Claude, in Claude Code
- **Room and character concepts, music and most sounds:** OpenAI models, through Codex. Scripts in `tools/` then reduce the pictures to 320×180 and a fixed palette, and trim and level the sounds.
- **Testing:** automatic checks that play the game without a window, plus the agent playtesters

The [design document](docs/GDD.md) and the [critiques](docs/critiques.md) of it are included. Both spoil everything.

## Playing it

You need 64-bit Windows and the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0), version 9.0.318 or a later 9.0.3xx. The engine is included, so the build downloads nothing else.

Run `play.cmd` to build and start the game. A playthrough takes roughly 15 to 20 minutes.

| Control | What it does |
|---|---|
| Left-click | Walk, pick up, use, talk |
| Right-click | Look, or put an item away |
| Space (hold) | Outline everything you can click |
| Escape | Skip a scene, or pause |
| F11 | Fullscreen |

Saves are kept in `%LOCALAPPDATA%\SeventyThreeHulls`.

## Finding your way around

| Folder | Contents |
|---|---|
| `src/Story` | Reads the story files, runs their rules and checks for dead ends |
| `src/Hulls` | The game itself: drawing, input, sound, menus and checks |
| `assets/story` | Every room, puzzle and line of dialogue, as plain text |
| `tools` | Python scripts that prepare the art and sound |
| `engine` | MoonWorks and the Windows libraries it needs |

To run all the checks without opening a window, build the game and then run this. The results end up in `check-results\log.txt`, next to pictures of the game.

```
src\Hulls\bin\Release\net9.0\SeventyThreeHulls.exe --headless check-results
```

## Credits and licence

The setting is adapted from two pages on the [SCP Wiki](https://scpwiki.com), both licensed [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/):

- ["SCP-2117"](https://scpwiki.com/scp-2117) by Von Pincier, rewritten by Anonymous
- ["Document 2117-Ω-2A Recovered Materials"](https://scpwiki.com/2117-recovered-materials) by Anonymous

The plot, characters and dialogue are new, apart from four short carvings quoted from those pages. [Section 11 of the design document](docs/GDD.md#11-credits-and-borrowed-material) lists everything borrowed.

- **Code** (`src`, `tools` and `play.cmd`): [MIT](LICENSE)
- **Story, text, art and sound** (`assets`, `art` and `docs`): CC BY-SA 3.0, the same licence as the SCP pages

The AI:X logo is from [0rwx](https://0rwx.com/) by Namtao Productions, released into the public domain (CC0).

The engine is [MoonWorks](https://github.com/MoonsideGames/MoonWorks) by Evan Hemsley and contributors. It and its libraries keep their own licences, found in `engine/MoonWorks/licenses` and `engine/MoonWorks/lib`.

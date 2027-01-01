# QEPollo

This is my own custom branch of an existing open-source project called [Apollo](https://github.com/ApolloBSS/Apollo).

The original project is a highly advanced BSS overlay programmed in C#, designed to help endgame players of any hive boost more easily. You can find the original documentation in `ORIGINAL_README.md` or in the repository linked above.

QEPollo introduces a few modifications and additional features while keeping the original project's architecture mostly intact.

Some of the features I've added include:

1. **DVD Mode** - Whenever a boost runs out, a funny DVD-style overlay appears on your screen.
2. **Custom Voice Cues** - You can replace the default voice cues with any `.wav` audio files of your choice.
3. **Small Redesign** - A few visual changes and UI improvements.

## W.I.P.

I'm currently working on expanding some of the existing features with additional customization options. I might also introduce other quality-of-life improvements and changes along the way.

## How to use it

The `.exe` is available in the `build` folder and is ready to use out of the box. No separate .NET installation or other external tools are required.

You also have full access to the source code and assets, just like with the original Apollo v3 release.

## Extra stuff

I want to make this absolutely clear: the original project is not mine, and I do not claim ownership or authorship of its original code. All credit for the original work belongs to its respective creator.

QEPollo does not inject anything into the game or modify its memory, just like Apollo. It simply reads monitor output using Windows' built-in window capture functionality. It is not a cheat, but rather a utility made for enthusiasts.

**Original Repository:** [Apollo](https://github.com/ApolloBSS/Apollo)

**License:** GNU General Public License v3.0

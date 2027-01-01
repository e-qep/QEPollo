# Apollo

A free overlay for Bee Swarm Simulator on Windows. It reads the game's picture and shows buff timers, honey per second, pollen per second, zoom windows for Field Boost, Super Smoothie and Purple Potion, wax and macro counters, and dispenser timers. It works with red, blue and white hives.

## What it does and does not do

- It takes pictures of the Roblox window and reads the numbers and icons in them.
- On Windows 11 it can read the Roblox window even when something lies on top, for example another overlay over your honey. It uses Windows' own window capture, the same kind that recording programs use. The code is in [WindowGrab.cs](src/WindowGrab.cs). On Windows 10 the places Apollo reads must be free.
- It does not inject anything, and it does not read or change Roblox's memory or files.
- It does not farm or walk for you.
- **It can press keys, in two features only.** Both are off until you set them up.
  - "45 degree turn": one press from you gives one press of `,` or `.` in the game. The code is in [CameraTurn.cs](src/CameraTurn.cs).
  - "Hotbar macro": a small macro. When you start it, it presses the one slot key you picked (1-7), every 1 to 120 seconds as you choose, and only while Roblox is in front. It is always off when Apollo opens. The code is in [StingerMacro.cs](src/StingerMacro.cs).
- The dispenser timers read the box at the top of the game and the messages on the right. While a dispenser's box is on screen, Apollo also checks if you press E or click the box, so it knows you took it. It does not watch any other keys for this, and nothing is saved except the timers. The code is in [PromptBox.cs](src/PromptBox.cs).
- The price window opens bssmvalues.com inside Apollo. Nothing else in Apollo's own code uses the internet.

Apollo is not made or approved by Roblox or Onett. Nobody can promise how they will treat any tool, so use it at your own risk.

## Download

Get `Apollo.exe` from **Releases** on this page. You do not need to install .NET.

Apollo is new and not signed, so Windows may show a blue warning. If you are not sure about the file, scan it yourself or build it from the code below.

## Build it yourself

You need the .NET 10 SDK.

```
dotnet publish src -c Release -r win-x64 --self-contained true -p:EnableCompressionInSingleFile=true -o build
```

## Check that the download matches this code

Version 3.0 was built from this code with .NET SDK 10.0.302. Building it again on the same PC gave exactly the same file:

    SHA256 53142B7CDD81FE6A90741F2672469BDABE38A6EDE1881F4C717A76B11E12950E

Other SDK versions can give a different file.

## Voice

Apollo can speak when things happen: a hive star is coming or starting, a coconut is dropping, a wind or flame burst is ending, and more. You choose which events speak in the Voice page of the menu.

You can also use your own sound instead of the built-in voice clip. Open **Menu → Voice → More options → Custom sounds**, pick a `.wav` file for any event with **Choose…**, and press **Play** to preview it. If a chosen file goes missing or is not a valid WAV, Apollo falls back to the built-in clip. **Reset** puts one event back to built-in, and **Reset all to built-in** clears every choice.

## Pictures, fonts and other parts

Pictures from Bee Swarm Simulator belong to their owners and are not covered by the licence of this code. The fonts use the licence in [OFL.txt](src/fonts/OFL.txt). WebView2 uses the licence in [webview2-license.txt](src/model/webview2-license.txt).

The comments in the code are in Danish.

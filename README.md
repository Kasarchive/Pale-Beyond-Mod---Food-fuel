# The Pale Beyond - Food & Fuel Resource Editor

A lightweight **BepInEx 5** mod for *The Pale Beyond* that adds an in-game overlay to view and edit your **Food** and **Fuel** supplies in real time.

## Features
- Press **`F8`** in-game to toggle a draggable Food & Fuel Editor window.
- Set exact values for **Food** and **Fuel**, or quickly adjust them with **`+10`** and **`-10`** buttons.
- Updates both the underlying Ink story variables (`RESOURCE_FOOD`, `RESOURCE_FUEL`) and the in-game UI immediately.

> **Note:** The game clamps Food and Fuel to your current storage cap (`FoodMax` / `FuelMax`).

## Installation (For Players)
1. Download and install **[BepInEx 5 (x64)](https://github.com/BepInEx/BepInEx/releases)** into your *The Pale Beyond* game folder (next to `The Pale Beyond.exe`).
2. Launch the game once and close it so BepInEx generates the `BepInEx/plugins` folder.
3. Download `PaleBeyondMod.dll` from the **Releases** page and place it into:
   ```
   <The Pale Beyond>/BepInEx/plugins/
   ```
4. Launch the game, load a save, and press **`F8`**.

## Building from Source (For Developers)
1. Install the [.NET SDK](https://dotnet.microsoft.com/download).
2. Make sure **BepInEx 5 (x64)** is installed in your *The Pale Beyond* folder.
3. Build the project, passing your game directory path:
   ```bash
   dotnet build -c Release -p:GameDir="C:\Path\To\The Pale Beyond"
   ```
4. Copy `bin/Release/net472/PaleBeyondMod.dll` into `<The Pale Beyond>/BepInEx/plugins/`.

## License
This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

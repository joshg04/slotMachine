# Unity Slot Machine

A simple slot machine game built in Unity with C#.

## Features

- 3-reel slot machine with symbol matching
- Multiplier betting system
- Win line detection (17 different win patterns)
- Bonus wheel system
- Credit management

## Scripts

- `SlotMachineManager.cs` - Main game logic and win detection
- `ReelAnimator.cs` - Handles reel symbol display
- `LeverClickHandler.cs` - Processes lever clicks to start spins
- `Reel.cs` - Manages individual reel symbols and random generation
- `Symbol.cs` - Defines symbol properties (sprite, payout, bonus status)

## Setup

1. Open project in Unity 2021.3 or later
2. Assign script components to appropriate GameObjects
3. Configure reel symbols and payouts in the inspector
4. Set up UI elements (credits display, bet buttons, etc.)

## How to Play

1. Set your bet multiplier (1x, 2x, 3x, etc.)
2. Click the lever to spin
3. Symbols instantly change to show results
4. Wins are calculated and credits updated automatically
5. Collect bonus rewards when 3+ bonus symbols appear

# BaseWars-Randomizer

A randomizer tool for the classic NES game **Base Wars** that generates random team compositions, player rosters, and game schedules for a fresh and unpredictable gaming experience.

## Overview

The NES Base Wars Randomizer creates randomized seasons with varying numbers of teams, games, and player configurations. Each generated season includes unique robot types, player names, and playing positions for every team.

## Features

- **Random Team Selection**: Selects 2-6 teams from the 12 available Base Wars teams
- **Random Season Length**: Generates 3-10 games per team matchup
- **Random Team Composition**: Each team gets:
  - 9 randomly assigned robot types (Cyborg, FlyBot, M Cycle, Tank)
  - Unique player names (max 7 characters, matching NES limitations)
  - Random position assignments (P, C, 1B, 2B, 3B, SS, LF, CF, RF)
  - A randomly selected manager name
  - A suggested first shop category (Weapon, Catch, Shoot, Unit, Engine, Shoulder)
- **Automatic Schedule Generation**: Creates a complete shuffled game schedule
- **Output Files**: Generates two files in your Documents folder:
  - `New Season Log.txt` - Complete team rosters and season details
  - `Schedule.txt` - Full game schedule with home/away assignments

## Available Teams

- San Francisco
- New York
- Toronto
- Texas
- Minnesota
- Detroit
- California
- San Diego
- Boston
- Houston
- St. Louis
- Chicago

## Requirements

- .NET Framework 4.8.1
- Windows operating system
- Visual Studio 2022 or later (for building from source)

## Installation

### Option 1: Download Release (Recommended)
1. Go to the [Releases](https://github.com/HiTechCharles/BaseWars-Randomizer/releases) page
2. Download the latest version
3. Extract and run `BaseWarsRandomizer.exe`

### Option 2: Build from Source
1. Clone the repository:
   ```
   git clone https://github.com/HiTechCharles/BaseWars-Randomizer.git
   ```
2. Open `BaseWarsRandomizer.sln` in Visual Studio
3. Build the solution (F6)
4. Run the executable from `bin\Debug` or `bin\Release`

## Usage

1. Run `BaseWarsRandomizer.exe`
2. The program will automatically generate a random season
3. Review the output in the console window
4. Output files are saved to:
   ```
   Documents\Base Wars Randomizer\
   ```

### Output Files Location

The program creates a folder in your Documents directory:
- **Windows**: `C:\Users\[YourUsername]\Documents\Base Wars Randomizer\`

Files generated:
- `New Season Log.txt` - Team rosters, manager names, and season information
- `Schedule.txt` - Complete game schedule
- `PlayerNames.txt` - Player name database (automatically created if not present)

## Customization

### Custom Player Names

You can customize the player name pool by editing:
```
Documents\Base Wars Randomizer\PlayerNames.txt
```

**Requirements:**
- One name per line
- Maximum 7 characters per name (NES limitation)
- Names longer than 7 characters will be automatically skipped

The program includes an embedded default player name list, but will use your custom list if provided.

## Version History

**Version 2.8** (Current)
- Embedded resource support for PlayerNames.txt
- Improved error handling
- Enhanced console output formatting
- Automatic directory creation

## About Base Wars

Base Wars is a unique NES baseball game where teams consist of robots instead of humans. Players can customize their robots with various upgrades and engage in combat when disputes arise on the field.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is open source. Feel free to use and modify as needed.

## Author

Created by **HiTechCharles**

## Acknowledgments

- Thanks to Konami for creating the original Base Wars game
- Inspired by the randomizer community

## Support

If you encounter any issues or have suggestions, please open an issue on the [GitHub Issues](https://github.com/HiTechCharles/BaseWars-Randomizer/issues) page.

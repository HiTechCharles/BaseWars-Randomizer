using ShadowFlame;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace BaseWars_Randomizer
{
    internal class Program
    {
        #region Constants
        private const int MinTeams = 2;
        private const int MaxTeams = 6;
        private const int MinGames = 3;
        private const int MaxGames = 10;
        private const int PlayersPerTeam = 9;
        private const string AppFolderName = "Base Wars Randomizer";
        private const string LogFileName = "New Season Log.txt";
        private const string ScheduleFileName = "Schedule.txt";
        private const string AppTitle = "NES Base Wars Randomizer";
        private const string AppVersion = "2.8";

        private static readonly string[] AvailableTeams = new string[]
        {
            "San Francisco",
            "New York",
            "Toronto",
            "Texas",
            "Minnesota",
            "Detroit",
            "California",
            "San Diego",
            "Boston",
            "Houston",
            "St. Louis",
            "Chicago"
        };
        #endregion

        #region Fields
        private static ConsoleTTS tts = new ConsoleTTS(); //text to speech object
        private static readonly Random rng = new Random();
        private static readonly List<string> chosenTeams = new List<string>();
        private static readonly List<string> outputLines = new List<string>();
        private static readonly List<string> AllPlayerNames = new List<string>();  //max 7 characters

        private static int totalTeams;
        private static int totalGames;

        private static readonly string appDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            AppFolderName);
        private static readonly string logFilePath = Path.Combine(appDirectory, LogFileName);
        private static readonly string scheduleFilePath = Path.Combine(appDirectory, ScheduleFileName);
        public static string PlayerNamesFilePath => Path.Combine(appDirectory, "PlayerNames.txt");
        #endregion

        #region Main Program
        static void Main()
        {
            Task.WaitAll(tts?.InitializeAsync() ?? Task.CompletedTask);  //
            
            try
            {
                InitializeApplication();
                LoadPlayerNames();
                RunRandomizer();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                tts.SpeakAndDisplay ($"\nAn error occurred: {ex.Message}");
                Console.ResetColor();
                tts.SpeakAndDisplay ("\nPress any key to exit...");
                Console.ReadKey();
            }
        }

        private static void InitializeApplication()
        {
            Console.Title = AppTitle;
            Console.ForegroundColor = ConsoleColor.White;

            if (!Directory.Exists(appDirectory))
            {
                Directory.CreateDirectory(appDirectory);
            }
        }

        private static void RunRandomizer()
        {
            DisplayHeader();
            GenerateSeasonData();
            DisplayTeamInformation();
            WriteOutputToFileAndConsole();
            CreateSchedule();
        }
        #endregion

        #region Header and User Interaction
        private static void DisplayHeader()
        {
            AddOutput($"           {AppTitle} by HiTechCharles");
            AddOutput($"           Version {AppVersion}, Ran on {DateTime.Now.ToLongDateString()}");
            AddOutput();
        }

        private static char AskYesNoQuestion(string prompt)
        {
            tts.SpeakAndDisplay ($"{prompt} (Y/N)");
            while (true)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.Y)
                {
                    return 'Y';
                }
                else if (key == ConsoleKey.N)
                {
                    return 'N';
                }
                tts.SpeakAndDisplay ("Invalid input. Please press 'Y' or 'N'.");
            }
        }
        #endregion

        #region Random Generation
        private static int GenerateRandomTeamCount()
        {
            return rng.Next(MinTeams, MaxTeams);
        }

        private static int GenerateRandomGameCount()
        {
            return rng.Next(MinGames, MaxGames);
        }

        private static void AddOutput(string message = "")
        {
            outputLines.Add(message);
        }

        private static void GenerateSeasonData()
        {
            totalTeams = GenerateRandomTeamCount();
            totalGames = GenerateRandomGameCount();
            SelectRandomTeams();

            AddOutput($"In this new season, there will be {totalTeams} teams, " +
                     $"which play each other {totalGames} times.");
            AddOutput();
            AddOutput("Additional randomized factors include robot types, names, and first category to shop for.");
            AddOutput();
        }

        static void DisplayTeamInformation()
        {
            for (int i = 0; i < chosenTeams.Count; i++)
            {
                GenerateRandomTeam(chosenTeams[i]);
                AddOutput();
            }
        }
        #endregion

        #region Team Selection
        private static void SelectRandomTeams()
        {
            List<string> availableTeamsCopy = new List<string>(AvailableTeams);

            for (int i = 0; i < totalTeams; i++)
            {
                int teamIndex = rng.Next(0, availableTeamsCopy.Count);
                chosenTeams.Add(availableTeamsCopy[teamIndex]);
                availableTeamsCopy.RemoveAt(teamIndex);
            }

            chosenTeams.Sort();
        }
        #endregion

        #region Player name generation
        static void LoadPlayerNames()
        {
            try
            {
                var assembly = Assembly.GetExecutingAssembly();

                // Look for any embedded resource that ends with PlayerNames.txt (namespace may vary)
                var resourceName = assembly.GetManifestResourceNames()
                                           .FirstOrDefault(r => r.EndsWith("PlayerNames.txt", StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrEmpty(resourceName))
                {
                    using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                    {
                        if (stream != null)
                        {
                            using (StreamReader reader = new StreamReader(stream))
                            {
                                string line;
                                while ((line = reader.ReadLine()) != null)
                                {
                                    if (!string.IsNullOrWhiteSpace(line) && line.Length <= 7)
                                    {
                                        AllPlayerNames.Add(line.Trim());
                                    }
                                    else if (line.Length > 7)
                                    {
                                        tts.SpeakAndDisplay ($"Warning: Name '{line}' exceeds 7 characters and will be skipped.");
                                    }
                                }
                            }
                            tts.SpeakAndDisplay ($"Loaded {AllPlayerNames.Count} player names from embedded resource '{resourceName}'.\n");
                            return;
                        }
                    }
                }

                // Fallback: check common file locations (output directory, current dir, and the app data directory)
                var possiblePaths = new[]
                {
                    Path.Combine(AppContext.BaseDirectory, "PlayerNames.txt"),
                    Path.Combine(Directory.GetCurrentDirectory(), "PlayerNames.txt"),
                    PlayerNamesFilePath
                };

                foreach (var path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        string[] names = File.ReadAllLines(path);
                        foreach (string name in names)
                        {
                            if (!string.IsNullOrWhiteSpace(name) && name.Length <= 7)
                            {
                                AllPlayerNames.Add(name.Trim());
                            }
                            else if (name.Length > 7)
                            {
                                tts.SpeakAndDisplay ($"Warning: Name '{name}' exceeds 7 characters and will be skipped.");
                            }
                        }
                        tts.SpeakAndDisplay ($"Loaded {AllPlayerNames.Count} player names from file '{path}'.\n");
                        return;
                    }
                }

                tts.SpeakAndDisplay ($"Warning: PlayerNames.txt not found as embedded resource or at any of the expected paths: {string.Join(", ", possiblePaths)}.");
                tts.SpeakAndDisplay ("No player names loaded.\n");
            }
            catch (IOException ex)
            {
                tts.SpeakAndDisplay ($"Error loading player names: {ex.Message}");
            }
        }
        #endregion

        #region Output
        private static void WriteOutputToFileAndConsole()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(logFilePath))
                {
                    foreach (string line in outputLines)
                    {
                        tts.SpeakAndDisplay (line);
                        writer.WriteLine(line);
                    }
                }
            }
            catch (IOException ex)
            {
                tts.SpeakAndDisplay ($"\nWarning: Could not write to log file: {ex.Message}");
            }
        }
        #endregion

        #region Schedule Generation
        private static void CreateSchedule()
        {
            List<string> scheduleLines = GenerateAllMatchups();
            ShuffleSchedule(scheduleLines);
            WriteScheduleToFile(scheduleLines);
            tts.SpeakAndDisplay (scheduleLines.Count + " game schedule generated.");
        }

        private static List<string> GenerateAllMatchups()
        {
            List<string> scheduleLines = new List<string>();

            for (int i = 0; i < chosenTeams.Count; i++)
            {
                for (int j = i + 1; j < chosenTeams.Count; j++)
                {
                    for (int game = 0; game < totalGames; game++)
                    {
                        string matchup = DetermineMatchup(i, j, game);
                        scheduleLines.Add(matchup);
                    }
                }
            }

            return scheduleLines;
        }

        private static string DetermineMatchup(int teamIndexA, int teamIndexB, int gameNumber)
        {
            if (gameNumber == totalGames - 1 && totalGames % 2 == 1)
            {
                return rng.Next(0, 2) == 0
                    ? $"{chosenTeams[teamIndexA]} at {chosenTeams[teamIndexB]}"
                    : $"{chosenTeams[teamIndexB]} at {chosenTeams[teamIndexA]}";
            }

            return gameNumber % 2 == 0
                ? $"{chosenTeams[teamIndexA]} at {chosenTeams[teamIndexB]}"
                : $"{chosenTeams[teamIndexB]} at {chosenTeams[teamIndexA]}";
        }

        private static void ShuffleSchedule(List<string> scheduleLines)
        {
            for (int i = scheduleLines.Count - 1; i > 0; i--)
            {
                int j = rng.Next(0, i + 1);
                string temp = scheduleLines[i];
                scheduleLines[i] = scheduleLines[j];
                scheduleLines[j] = temp;
            }
        }

        private static void WriteScheduleToFile(List<string> scheduleLines)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(scheduleFilePath))
                {
                    writer.WriteLine("Base Wars Season Schedule");
                    writer.WriteLine($"Generated on {DateTime.Now.ToLongDateString()}");
                    writer.WriteLine();

                    int numberWidth = scheduleLines.Count.ToString().Length;

                    for (int i = 0; i < scheduleLines.Count; i++)
                    {
                        string gameNumber = (i + 1).ToString().PadLeft(numberWidth);
                        string gameLine = $"Game {gameNumber}: {scheduleLines[i]}";
                        writer.WriteLine(gameLine);
                    }
                }
            }
            catch (IOException ex)
            {
                tts.SpeakAndDisplay ($"\nWarning: Could not write schedule file: {ex.Message}");
            }
        }
        #endregion

        static void GenerateRandomTeam(String TeamName)
        {
            //<number> <Robot Type> <Player name> <position>

            string[] RobotTypes = new string[]
            {
                "Cyborg",
                "FlyBot",
                "M Cycle",
                "Tank"
             };
            string[] Positions = new string[]
             {
                 "P",
                 "C",
                 "1B",
                 "2B",
                 "3B",
                 "SS",
                 "LF",
                 "CF",
                 "RF"
             };

            List<string> RandomRobotTypes = new List<string>();
            for (int i = 0; i < PlayersPerTeam; i++)
            {
                RandomRobotTypes.Add(RobotTypes[rng.Next(RobotTypes.Length)]);
            }


            List<string> RandomPositions = Positions.OrderBy(x => rng.Next()).ToList();

            List<string> RandomPlayerNames = new List<string>();

            List<string> teamPlayerNames = AllPlayerNames.OrderBy(x => rng.Next()).Take(PlayersPerTeam + 1).ToList();
            RandomPlayerNames.AddRange(teamPlayerNames);
            AllPlayerNames.RemoveAll(name => teamPlayerNames.Contains(name)); // Remove selected names to avoid duplicates across teams

            string ManagerName = RandomPlayerNames[0];
            RandomPlayerNames.RemoveAt(0); // Remove manager name from player list


            string[] ShopCategories = new string[]
 {
                 "Weapon",
                 "Catch",
                 "Shoot",
                 "Unit",
                 "Engine",
                 "Shoulder"
 };
            string firstShopCategory = ShopCategories[rng.Next(ShopCategories.Length)];

            AddOutput($"             Team:  {TeamName}");
            AddOutput($"          Manager:  {ManagerName}");
            AddOutput($"1st shop category:  {firstShopCategory}");
            AddOutput();


            for (int i = 0; i < PlayersPerTeam; i++)
            {
                //line up data into columns for better readability, using padding

                string playerInfo = $"     {(i + 1).ToString().PadLeft(1)} {RandomRobotTypes[i % RandomRobotTypes.Count].PadRight(7)} {RandomPlayerNames[i].PadRight(7)} {RandomPositions[i % RandomPositions.Count].PadLeft(2)}";
                AddOutput(playerInfo);
            }
        }
    }
}
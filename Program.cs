using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Collections.Generic;
using System.Windows.Forms;
public class Program
{
    static int x = 1;
    static int y = 1;
    static int time = 0;
    static int width = 60;
    static int height = 15;
    static int easyRecordTime = 9999;
    static int hardRecordTime = 9999;
    static bool isEasy = false;
    static int changeX;
    static bool reachedEnd = false;
    public static Thread timerThread = new Thread(Timer);



    static string[] HardMaze =
    {
            "###################################################################################################",
            "#S                                                                                                #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "#                                                                                                 #",
            "###################################################################################################"
};

    static string[] EasyMaze =
    {
    "#################################################",
    "#S                                              #",
    "#                                               #",
    "#                                               #",
    "#                                               #",
    "#                                               #",
    "#                                               #",
    "#                                               #",
    "#                                               #",
    "#                                               #",
    "#                                               #",
    "#                                               #",
    "#################################################"
};
    static string[] Maze = HardMaze;

    public static void Main()
    {
        if (File.Exists("EasyRecord.txt"))
            int.TryParse(File.ReadAllText("EasyRecord.txt"), out easyRecordTime);

        if (File.Exists("HardRecord.txt"))
            int.TryParse(File.ReadAllText("HardRecord.txt"), out hardRecordTime);

        //LoadingScreen();
        Console.CursorVisible = false;
        Menu();
    }

    public static void Menu()
    {
        string easySavedRecord = RecordReader("EasyRecord.txt");
        string hardSavedRecord = RecordReader("HardRecord.txt");

        Console.SetCursorPosition(15, 0);
        Console.WriteLine("=============================");
        Console.SetCursorPosition(15, 1);
        Console.WriteLine("========= LABYRINTH =========");
        Console.SetCursorPosition(15, 2);
        Console.WriteLine("=============================");

        Console.SetCursorPosition(15, 4);
        Console.WriteLine("1. Easy");
        Console.SetCursorPosition(15, 5);
        Console.WriteLine("2. Hard");
        Console.SetCursorPosition(15, 6);
        Console.WriteLine("3. Exit");
        Console.SetCursorPosition(15, 8);
        Console.WriteLine("Easy Record: " + easySavedRecord + " seconds");
        Console.SetCursorPosition(15, 9);
        Console.WriteLine("Hard Record: " + hardSavedRecord + " seconds");


        Console.SetCursorPosition(0, 7);


        string input = Console.ReadLine();

        if (input == "1")
        {
            isEasy = true;
            Maze = (string[])EasyMaze.Clone();
            Console.Clear();
            CreatePath();
        }
        else if (input == "2")
        {
            isEasy = false;
            Maze = (string[])HardMaze.Clone();
            Console.Clear();
            CreatePath();
        }
        else if (input == "3")
        {
            Console.Clear();
            return;
        }
    }
    static void LoadingScreen()
    {
        Console.SetCursorPosition(60, 13);
        Console.WriteLine("Labyrinth");
        Console.SetCursorPosition(40, 15);
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.White;
        string loadingBar = ("lllllllllllllllllllllllllllllllllllllllllllllllllll");
        foreach (char buchstabe in loadingBar)
        {
            Console.Write(buchstabe);
            Thread.Sleep(50);

        }
        Console.SetCursorPosition(0, 0);

        Console.ResetColor();
        Console.Clear();
    }
    public static string RecordReader(string fileName)
    {
        if (!File.Exists(fileName))
            return "No record yet!";

        return File.ReadAllText(fileName).Trim();
    }

    public static void Timer()
    {
        while (!reachedEnd)
        {
            Thread.Sleep(1000);
            time++;
        }
    }

    public static void Movement()
    {
        time = 0;
        reachedEnd = false;
        timerThread = new Thread(Timer);
        timerThread.Start();
        while (!reachedEnd)
        {
            Console.SetCursorPosition(0, 26);
            Console.Write("Time: " + time + " seconds");

            Console.SetCursorPosition(x, y);
            Console.Write("X");

            if ((x, y) == (Maze[0].Length - 2, Maze.Length - 2))
            {
                reachedEnd = true;

                if (isEasy && time < easyRecordTime)
                {
                    easyRecordTime = time;
                    File.WriteAllText("EasyRecord.txt", easyRecordTime.ToString());

                    Console.SetCursorPosition(0, 27);
                    Console.WriteLine("NEW EASY RECORD!");
                }
                else if (!isEasy && time < hardRecordTime)
                {
                    hardRecordTime = time;
                    File.WriteAllText("HardRecord.txt", hardRecordTime.ToString());

                    Console.SetCursorPosition(0, 27);
                    Console.WriteLine("NEW HARD RECORD!");
                }
            }

            if (Console.KeyAvailable)
            {
                Console.SetCursorPosition(x, y);
                Console.Write(" ");
                ConsoleKeyInfo UserInput = Console.ReadKey(true);
                if (UserInput.Key == ConsoleKey.UpArrow || UserInput.Key == ConsoleKey.W)
                {
                    y--;
                }
                else if (UserInput.Key == ConsoleKey.DownArrow || UserInput.Key == ConsoleKey.S)
                {
                    y++;
                }
                else if (UserInput.Key == ConsoleKey.RightArrow || UserInput.Key == ConsoleKey.D)
                {
                    x++;
                }
                else if (UserInput.Key == ConsoleKey.LeftArrow || UserInput.Key == ConsoleKey.A)
                {
                    x--;
                }

                if (y < 0 || y >= Maze.Length ||
                    x < 0 || x >= Maze[0].Length)
                {
                    if (UserInput.Key == ConsoleKey.UpArrow || UserInput.Key == ConsoleKey.W)
                    {
                        y++;
                    }
                    else if (UserInput.Key == ConsoleKey.DownArrow || UserInput.Key == ConsoleKey.S)
                    {
                        y--;
                    }
                    else if (UserInput.Key == ConsoleKey.RightArrow || UserInput.Key == ConsoleKey.D)
                    {
                        x--;
                    }
                    else if (UserInput.Key == ConsoleKey.LeftArrow || UserInput.Key == ConsoleKey.A)
                    {
                        x++;
                    }
                }
                else if (Maze[y][x] == '#' || Maze[y][x] == '─' || Maze[y][x] == '│' || Maze[y][x] == '┌' || Maze[y][x] == '┐' || Maze[y][x] == '└' || Maze[y][x] == '┘' || Maze[y][x] == '├' || Maze[y][x] == '┤' || Maze[y][x] == '┬' || Maze[y][x] == '┴' || Maze[y][x] == '┼')
                {
                    if (UserInput.Key == ConsoleKey.UpArrow || UserInput.Key == ConsoleKey.W)
                    {
                        y++;
                    }
                    else if (UserInput.Key == ConsoleKey.DownArrow || UserInput.Key == ConsoleKey.S)
                    {
                        y--;
                    }
                    else if (UserInput.Key == ConsoleKey.RightArrow || UserInput.Key == ConsoleKey.D)
                    {
                        x--;
                    }
                    else if (UserInput.Key == ConsoleKey.LeftArrow || UserInput.Key == ConsoleKey.A)
                    {
                        x++;
                    }
                }

            }


        }
        Console.Clear();

        Console.SetCursorPosition(15, 5);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("=============================");

        Console.SetCursorPosition(15, 6);
        Console.WriteLine("       YOU WON!");

        Console.SetCursorPosition(15, 7);
        Console.WriteLine("=============================");

        Console.SetCursorPosition(15, 9);
        Console.ResetColor();
        Console.WriteLine("Your time: " + time + " seconds");

        Console.SetCursorPosition(15, 11);
        Console.WriteLine("Press any key to return to menu...");

        Console.ReadKey(true);

        Console.Clear();
        x = 1;
        y = 1;
        Menu();
    }

    public static void CreatePath()
    {
        int pathX = 1;
        int pathY = 1;
        bool foundWay = false;
        Random coordinates = new Random();
        List<int> availableDirections = new List<int>();
        bool[,] visited = new bool[Maze.Length, Maze[0].Length];
        List<(int x, int y)> locations = new List<(int x, int y)>();
        locations.Add((pathX, pathY));

        int changeX = coordinates.Next(4);
        int lastDirection = -1;
        int sameDirectionCount = 0;
        Console.SetCursorPosition(pathX, pathY);

        while (!foundWay)
        {
            availableDirections.Clear();

            while (!foundWay)
            {

                if (pathY + 2 < Maze.Length && Maze[pathY + 2][pathX] == ' ')
                    availableDirections.Add(0);

                if (pathX + 2 < Maze[pathY].Length && Maze[pathY][pathX + 2] == ' ')
                    availableDirections.Add(1);

                if (pathY - 2 >= 0 && Maze[pathY - 2][pathX] == ' ')
                    availableDirections.Add(2);

                if (pathX - 2 >= 0 && Maze[pathY][pathX - 2] == ' ')
                    availableDirections.Add(3);

                if (availableDirections.Count == 0)
                {
                    lastDirection = -1;
                    sameDirectionCount = 0;

                    for (int i = 0; i < 2; i++)
                    {
                        Maze[pathY] = Maze[pathY].Remove(pathX, 1).Insert(pathX, "o");
                        Console.SetCursorPosition(pathX, pathY);
                        Console.Write("o");
                        locations.RemoveAt(locations.Count - 1);
                        (pathX, pathY) = locations[locations.Count - 1];
                    }
                    break;
                }

                if (lastDirection != -1 && sameDirectionCount >= 4)
                {
                    List<int> otherDirections = new List<int>();

                    foreach (int direction in availableDirections)
                    {
                        if (direction != lastDirection)
                            otherDirections.Add(direction);
                    }

                    if (otherDirections.Count > 0)
                        changeX = otherDirections[coordinates.Next(otherDirections.Count)];
                    else
                        changeX = availableDirections[coordinates.Next(availableDirections.Count)];
                }
                else if (lastDirection != -1 && availableDirections.Contains(lastDirection) && coordinates.Next(100) < 60)
                {
                    changeX = lastDirection;
                }
                else
                {
                    changeX = availableDirections[coordinates.Next(availableDirections.Count)];
                }

                if (changeX == lastDirection)
                    sameDirectionCount++;
                else
                    sameDirectionCount = 1;

                lastDirection = changeX;

                for (int c = 0; c <= 1; c++)
                {
                    if (changeX == 0)
                        pathY += 1;
                    else if (changeX == 1)
                        pathX += 1;
                    else if (changeX == 2)
                        pathY -= 1;
                    else if (changeX == 3)
                        pathX -= 1;
                    locations.Add((pathX, pathY));
                    Console.SetCursorPosition(pathX, pathY);
                    Maze[pathY] = Maze[pathY].Remove(pathX, 1).Insert(pathX, "+");
                    Console.Write("+");
                }

                break;
            }

            if ((pathX, pathY) == (Maze[0].Length - 2, Maze.Length - 2))
            {
                Console.Clear();
                CreateWalls();
                foundWay = true;
            }
        }
    }

    public static void CreateWalls()
    {
        for (int fillingX = 1; fillingX < Maze[0].Length - 1; fillingX++)
        {
            for (int fillingY = 1; fillingY < Maze.Length - 1; fillingY++)
            {
                if (Maze[fillingY][fillingX] == ' ')
                    Maze[fillingY] = Maze[fillingY].Remove(fillingX, 1).Insert(fillingX, "#");
                else
                    Maze[fillingY] = Maze[fillingY].Remove(fillingX, 1).Insert(fillingX, " ");
            }
        }
        string[] fakeMaze = (string[])Maze.Clone();

        for (int y = 1; y < Maze.Length - 1; y++)
        {
            for (int x = 1; x < Maze[0].Length - 1; x++)
            {
                if (fakeMaze[y][x] != '#')
                    continue;

                bool up = fakeMaze[y - 1][x] == '#';
                bool down = fakeMaze[y + 1][x] == '#';
                bool left = fakeMaze[y][x - 1] == '#';
                bool right = fakeMaze[y][x + 1] == '#';

                char result = '#';
                //ASCII box-drawing characters
                if (left && right && !up && !down)
                    result = '─';
                else if (up && down && !left && !right)
                    result = '│';
                else if (right && down && !left && !up)
                    result = '┌';
                else if (left && down && !right && !up)
                    result = '┐';
                else if (right && up && !left && !down)
                    result = '└';
                else if (left && up && !right && !down)
                    result = '┘';
                else if (up && down && right && !left)
                    result = '├';
                else if (up && down && left && !right)
                    result = '┤';
                else if (left && right && down && !up)
                    result = '┬';
                else if (left && right && up && !down)
                    result = '┴';
                else if (up && down && left && right)
                    result = '┼';
                else if (left || right)
                    result = '─';
                else if (up || down)
                    result = '│';

                Maze[y] = Maze[y].Remove(x, 1).Insert(x, result.ToString());
            }
        }

        var random = new Random();

        int openedWalls = 0;
        int attempts = 0;
        int wallsToOpen = 3;

        if (isEasy == false)
        {
            wallsToOpen = 14;
        }

        List<(int x, int y)> openedPositions = new List<(int x, int y)>();

        while (openedWalls < wallsToOpen && attempts < 200)
        {
            attempts++;

            int coordinatesX = random.Next(1, Maze[0].Length - 1);
            int coordinatesY = random.Next(1, Maze.Length - 1);

            bool farEnough = true;

            foreach (var position in openedPositions)
            {
                if (Math.Abs(position.x - coordinatesX) < 4 &&
                    Math.Abs(position.y - coordinatesY) < 4)
                {
                    farEnough = false;
                    break;
                }
            }

            if (Maze[coordinatesY][coordinatesX] == '│' && farEnough)
            {
                bool left = Maze[coordinatesY][coordinatesX - 1] == ' ';
                bool right = Maze[coordinatesY][coordinatesX + 1] == ' ';

                if (left && right)
                {
                    Maze[coordinatesY] = Maze[coordinatesY].Remove(coordinatesX, 1).Insert(coordinatesX, " ");
                    openedWalls++;
                    openedPositions.Add((coordinatesX, coordinatesY));
                }
            }
        }

        openedWalls = 0;
        attempts = 0;

        openedPositions = new List<(int x, int y)>();

        while (openedWalls < wallsToOpen && attempts < 200)
        {
            attempts++;

            int coordinatesX = random.Next(1, Maze[0].Length - 1);
            int coordinatesY = random.Next(1, Maze.Length - 1);

            bool farEnough = true;

            foreach (var position in openedPositions)
            {
                if (Math.Abs(position.x - coordinatesX) < 4 &&
                    Math.Abs(position.y - coordinatesY) < 4)
                {
                    farEnough = false;
                    break;
                }
            }

            if (Maze[coordinatesY][coordinatesX] == '─' && farEnough)
            {
                bool down = Maze[coordinatesY - 1][coordinatesX] == ' ';
                bool up = Maze[coordinatesY + 1][coordinatesX] == ' ';

                if (down && up)
                {
                    Maze[coordinatesY] = Maze[coordinatesY].Remove(coordinatesX, 1).Insert(coordinatesX, " ");
                    openedWalls++;
                    openedPositions.Add((coordinatesX, coordinatesY));
                }
            }
        }


        Maze[Maze.Length - 2] = Maze[Maze.Length - 2].Remove(Maze[0].Length - 2, 1).Insert(Maze[0].Length - 2, "E");
        Console.SetCursorPosition(0, 0);

        foreach (string level in Maze)
        {
            foreach (char c in level)
            {
                if (c == '#' || c == '─' || c == '│' || c == '┌' || c == '┐' || c == '└' || c == '┘' || c == '├' || c == '┤' || c == '┬' || c == '┴' || c == '┼')
                    Console.ForegroundColor = ConsoleColor.Cyan;
                else
                    Console.ForegroundColor = ConsoleColor.Gray;

                Console.Write(c);
            }

            Console.WriteLine();
        }

        Console.ResetColor();

        Movement();

    }
}

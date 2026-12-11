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
    static int recordTime = 9999;
    static int changeX;
    static bool reachedEnd = false;
    public static Thread timerThread = new Thread(Timer);



    static string[] Maze =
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



    public static void Main()
    {
        if (File.Exists("Record.txt"))
            int.TryParse(File.ReadAllText("Record.txt"), out recordTime);

        //LoadingScreen();
        Console.CursorVisible = false;
        Menu();
    }

    public static void Menu()
    {
        string savedRecord = "No record yet!";
        savedRecord = RecordReader();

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
        Console.WriteLine("Record: " + savedRecord + " seconds");


        Console.SetCursorPosition(0, 7);


        string input = Console.ReadLine();

        if (input == "1")
        {
            Console.Clear();
            CreatePath();
        }
        else if (input == "2")
        {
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
    public static string RecordReader()
    {
        if (!File.Exists("Record.txt"))
            return "No record yet!";

        return File.ReadAllText("Record.txt").Trim();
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

            if ((x, y) == (97, 23))
            {
                reachedEnd = true;

                if (time < recordTime)
                {
                    recordTime = time;

                    File.WriteAllText("Record.txt", recordTime.ToString());

                    Console.SetCursorPosition(0, 27);
                    Console.WriteLine("NEW RECORD!");
                }
            }

            if (Console.KeyAvailable)
            {
                Console.SetCursorPosition(x, y);
                Console.Write(" ");
                ConsoleKeyInfo UserInput = Console.ReadKey(true);
                if (UserInput.Key == ConsoleKey.UpArrow)
                {
                    y--;
                }
                else if (UserInput.Key == ConsoleKey.DownArrow)
                {
                    y++;
                }
                else if (UserInput.Key == ConsoleKey.RightArrow)
                {
                    x++;
                }
                else if (UserInput.Key == ConsoleKey.LeftArrow)
                {
                    x--;
                }

                if (y < 0 || y >= Maze.Length ||
                    x < 0 || x >= Maze[0].Length)
                {
                    if (UserInput.Key == ConsoleKey.UpArrow)
                    {
                        y++;
                    }
                    else if (UserInput.Key == ConsoleKey.DownArrow)
                    {
                        y--;
                    }
                    else if (UserInput.Key == ConsoleKey.RightArrow)
                    {
                        x--;
                    }
                    else if (UserInput.Key == ConsoleKey.LeftArrow)
                    {
                        x++;
                    }
                }
                else if (Maze[y][x] == '#' || Maze[y][x] == '─' || Maze[y][x] == '│' || Maze[y][x] == '┌' || Maze[y][x] == '┐' || Maze[y][x] == '└' || Maze[y][x] == '┘' || Maze[y][x] == '├' || Maze[y][x] == '┤' || Maze[y][x] == '┬' || Maze[y][x] == '┴' || Maze[y][x] == '┼')
                {
                    if (UserInput.Key == ConsoleKey.UpArrow)
                    {
                        y++;
                    }
                    else if (UserInput.Key == ConsoleKey.DownArrow)
                    {
                        y--;
                    }
                    else if (UserInput.Key == ConsoleKey.RightArrow)
                    {
                        x--;
                    }
                    else if (UserInput.Key == ConsoleKey.LeftArrow)
                    {
                        x++;
                    }
                }

            }


        }

    }

    public static void CreatePath()
    {
        int pathX = 1;
        int pathY = 1;
        bool foundWay = false;
        Random coordinates = new Random();
        List<int> availableDirections = new List<int>();
        bool[,] visited = new bool[Maze.Length, 13];
        List<(int x, int y)> locations = new List<(int x, int y)>();
        locations.Add((pathX, pathY));

        //timerThread.Start();

        int changeX = coordinates.Next(4);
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

                changeX = availableDirections[coordinates.Next(availableDirections.Count)];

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

            if ((pathX, pathY) == (97, 23))
            {
                Console.Clear();
                CreateWalls();
                foundWay = true;
            }
        }
    }

    public static void CreateWalls()
    {
        for (int fillingX = 1; fillingX < 98; fillingX++)
        {
            for (int fillingY = 1; fillingY < 24; fillingY++)
            {
                if (Maze[fillingY][fillingX] == ' ')
                    Maze[fillingY] = Maze[fillingY].Remove(fillingX, 1).Insert(fillingX, "#");
                else
                    Maze[fillingY] = Maze[fillingY].Remove(fillingX, 1).Insert(fillingX, " ");
            }
        }
        string[] fakeMaze = (string[])Maze.Clone();

        for (int y = 1; y < 24; y++)
        {
            for (int x = 1; x < 98; x++)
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

        while (openedWalls < 10 && attempts < 100)
        {
            attempts++;

            int coordinatesX = random.Next(1, 98);
            int coordinatesY = random.Next(1, 24);

            if (Maze[coordinatesY][coordinatesX] == '│')
            {
                bool left = Maze[coordinatesY][coordinatesX - 1] == ' ';
                bool right = Maze[coordinatesY][coordinatesX + 1] == ' ';

                if (left && right)
                {
                    Maze[coordinatesY] = Maze[coordinatesY].Remove(coordinatesX, 1).Insert(coordinatesX, " ");
                    openedWalls++;
                }
            }
        }

        openedWalls = 0;
        attempts = 0;

        while (openedWalls < 10 && attempts < 100)
        {
            attempts++;

            int coordinatesX = random.Next(1, 98);
            int coordinatesY = random.Next(1, 24);

            if (Maze[coordinatesY][coordinatesX] == '─')
            {
                bool down = Maze[coordinatesY - 1][coordinatesX] == ' ';
                bool up = Maze[coordinatesY + 1][coordinatesX] == ' ';

                if (down && up)
                {
                    Maze[coordinatesY] = Maze[coordinatesY].Remove(coordinatesX, 1).Insert(coordinatesX, " ");
                    openedWalls++;
                }
            }
        }


        Maze[23] = Maze[23].Remove(97, 1).Insert(97, "E");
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

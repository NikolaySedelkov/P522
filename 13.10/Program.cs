using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml.Serialization;

namespace _13._10
{

    public class Point
    {
        public int x, y;

        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public Point() { }

        public int X { get => x; }
        public int Y { get => y; }
    }

    internal class Program
    {
        const string DIRECTORY_POLIGON = "files\\xml\\poligons";

        static void Main(string[] args)
        {
            DirectoryInfo directoryPoligons = Directory.Exists(DIRECTORY_POLIGON) ? 
                new DirectoryInfo(DIRECTORY_POLIGON) : Directory.CreateDirectory(DIRECTORY_POLIGON);

            while(true)
            {
                Console.Clear();
                Console.WriteLine("Рисовалка:\n===========================\n\n");

                FileInfo[] fileInfo = directoryPoligons.GetFiles();

                if(fileInfo.Length != 0)
                {
                    for (int i = 0; i < fileInfo.Length; ++i)
                    {
                        Console.WriteLine($"{i + 1}.\t{fileInfo[i].Name}");
                    }

                    Console.Write("------------------\nВыбирете: ");
                    uint changePoligonIndex = uint.Parse(Console.ReadLine());

                    Console.WriteLine("1.\tПросмотр");
                    Console.WriteLine("2.\tРедактирование");
                    Console.WriteLine("3.\tДобавить");

                    uint сhangeMenu = uint.Parse(Console.ReadLine());

                    if (сhangeMenu == 1)
                    {
                        PrintPoligon(fileInfo[changePoligonIndex - 1].Name);
                        Console.ReadLine();
                    }
                } 
                else
                {
                    Console.WriteLine("1.\tСоздать первый!");

                    Console.Write("------------------\nВыбирете: ");
                    uint сhangeMenu = uint.Parse(Console.ReadLine());

                    if(сhangeMenu == 1)
                    {
                        AddPoligon();
                    }
                }

                Console.ReadLine();
            }            
        }

        enum Controll
        {
            LEFT, UP, RIGHT, DOWN, EXIT, CHANGE
        }

        static void AddPoligon()
        {
            int userX = 0, userY = 0;

            bool isRun = true;

            List<Point> poligons = new List<Point>();
            char[,] pole = InitPole();

            while (isRun) {
                Console.Clear();
                
                DrawPole(pole, new Point(userX, userY));
                Controll changeMenu = ControllMenu();

                switch(changeMenu)
                {
                    case Controll.LEFT:
                        {
                            userX -= 1; break;
                        }
                    case Controll.UP:
                        {
                            userY -= 1; break;
                        }
                    case Controll.RIGHT:
                        {
                            userX += 1; break;
                        }
                    case Controll.DOWN:
                        {
                            userY += 1; break;
                        }
                    case Controll.EXIT:
                        {
                            isRun = false;
                            break;
                        }

                    case Controll.CHANGE:
                        {
                            poligons.Add(new Point(userX, userY));
                            pole[userY, userX] = '+';
                            break;
                        }
                }
            }

            Console.Write("Введ полигон/ Сохранить?(y/n): ");

            char change = Console.ReadLine()[0];
            if (change == 'y')
            {
                Console.Write("Укажите название: ");
                string name = Console.ReadLine();

                using (FileStream fs = new FileStream($"{DIRECTORY_POLIGON}/{name}", FileMode.CreateNew, FileAccess.Write))
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Point>));
                    xmlSerializer.Serialize(fs, poligons);
                }
            }
        }

        static void PrintPoligon(string name)
        {
            using (FileStream fs = new FileStream($"{DIRECTORY_POLIGON}/{name}", FileMode.Open, FileAccess.Read))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Point>));
                if (xmlSerializer.Deserialize(fs) is List<Point> poligons)
                {
                    char[,] pole = InitPole();

                    foreach (Point p in poligons) {
                        pole[p.X, p.Y] = '+';

                    }

                    DrawPole(pole);
                }
            }
        }

        static Controll ControllMenu()
        {
            Console.WriteLine("a - влево | w - вверх | d - вправо | s - вниз");
            Console.WriteLine("o - закончить | x - выбрать");

            char direction = Console.ReadLine()[0];

            switch(direction)
            {
                case 'a':
                case 'A':
                    return Controll.LEFT;

                case 'w':
                case 'W':
                    return Controll.UP;

                case 'd':
                case 'D':
                    return Controll.RIGHT;

                case 's':
                case 'S':
                    return Controll.DOWN;

                case 'x':
                case 'X':
                    return Controll.CHANGE;

                default:
                    return Controll.EXIT;
            }
        }
        static char[,] InitPole()
        {
            char[,] pole = new char[Console.WindowHeight - 3, Console.WindowWidth];

            for (int i = 0; i < pole.GetLength(0); ++i)
            {
                for(int j = 0; j < pole.GetLength(1); ++j)
                {
                    pole[i, j] = '.';
                }
            }

            return pole;
        }

        static void DrawPole(char[, ] pole, Point userCursor = null)
        {
            for (int i = 0; i < pole.GetLength(0); ++i)
            {
                for (int j = 0; j < pole.GetLength(1); ++j)
                {
                    if(userCursor != null && userCursor.Y == i && userCursor.X == j)
                    {
                        ConsoleColor bg = Console.BackgroundColor;
                        Console.BackgroundColor = ConsoleColor.Green;

                        Console.Write(pole[i, j]);
                        Console.BackgroundColor = bg;
                    } else
                    {
                        Console.Write(pole[i, j]);
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
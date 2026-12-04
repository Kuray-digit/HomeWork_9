using System;
using System.Collections.Generic;
using System.Linq;

namespace Program
{
    interface IGame
    {
        void Play(Team team);
    }

    class Team
    {
        public string Name { get; set; }
        public int Members { get; set; }

        public Team(string name, int members)
        {
            Name = name;
            Members = members;
        }
    }

    class BigRaces
    {
        public void RunGames(Team team, List<IGame> games)
        {
            Console.WriteLine("Команда: " + team.Name);
            Console.WriteLine("Участников: " + team.Members);

            int gameNumber = 1;

            foreach (IGame game in games)
            {
                Console.WriteLine("\nИгра " + gameNumber + ":");
                game.Play(team);
                gameNumber++;
            }
        }
    }

    class BeachGame : IGame
    {
        public void Play(Team team)
        {
            Console.WriteLine(team.Name + " проходит испытание «Пляж»");
        }
    }

    class MousetrapGame : IGame
    {
        public void Play(Team team)
        {
            Console.WriteLine(team.Name + " проходит испытание «Мышеловка»");
        }
    }

    class SeaGame : IGame
    {
        public void Play(Team team)
        {
            Console.WriteLine(team.Name + " проходит испытание «Море»");
        }
    }

    class FishingGame : IGame
    {
        public void Play(Team team)
        {
            Console.WriteLine(team.Name + " проходит испытание «Рыбалка»");
        }
    }

    class PostmenGame : IGame
    {
        public void Play(Team team)
        {
            Console.WriteLine(team.Name + " проходит испытание «Почтальоны»");
        }
    }

    class SlideGame : IGame
    {
        public void Play(Team team)
        {
            Console.WriteLine(team.Name + " проходит испытание «Горка»");
        }
    }

    class MazeGame : IGame
    {
        public void Play(Team team)
        {
            Console.WriteLine(team.Name + " проходит испытание «Лабиринт»");
        }
    }

    class HomeWork9
    {
        static void Main()
        {
            List<Team> teams = new List<Team>
        {
            new Team("Россия", 15),
            new Team("Франция", 15),
            new Team("Китай", 15),
            new Team("Казахстан", 15)
        };

            List<IGame> allGames = new List<IGame>
        {
            new BeachGame(),
            new MousetrapGame(),
            new SeaGame(),
            new FishingGame(),
            new PostmenGame(),
            new SlideGame(),
            new MazeGame()
        };

            BigRaces show = new BigRaces();

            Random random = new Random();

            foreach (Team team in teams)
            {
                List<IGame> selectedGames = allGames
                    .OrderBy(x => random.Next())
                    .Take(6)
                    .ToList();

                show.RunGames(team, selectedGames);
            }

            Console.WriteLine("\nВсе команды закончили соревнование!");
        }
    }
}
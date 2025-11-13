using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace pmp_09
{
    public class Game
    {
        Player player;
        bool run;
        List<GameItem> items;
        List<GameItem> itemsToRemove;
        List<GameItem> itemWithinDistance;
        List<Demon> demons;
        List<Demon> demonsToRemove;
        List<Demon> demonsWithinDistance;
        ConsoleRenderer renderer;
        GameLogic logic;
        Stopwatch stopwatchLogic = new Stopwatch();
        Stopwatch stopwatchRenderer = new Stopwatch();
        int mapwidth;
        int mapheight;
        
        public Game()
        {
            this.player = new Player(0,0);
            
            this.items = new List<GameItem>();
            this.itemsToRemove = new List<GameItem>();
            this.itemWithinDistance = new List<GameItem>();
            
            this.demons = new List<Demon>();
            this.demonsToRemove = new List<Demon>();
            this.demonsWithinDistance = new List<Demon>();
            
            this.renderer = new ConsoleRenderer(game:this);
            this.logic = new GameLogic(game:this);
        }

        public int MapWidth { get => mapwidth; set => mapwidth = value; }
        public int MapHeight { get => mapheight; set => mapheight = value; }
        public List<Demon> DemonsToRemove { get => demonsToRemove; set => demonsToRemove = value; }
        public List<Demon>  DemonsWithinDistance { get => demonsWithinDistance; set => demonsWithinDistance = value; }
        public List<Demon> Demons => demons;
        public List<GameItem> ItemWithinDistance { get => itemWithinDistance; set => itemWithinDistance = value; }
        public List<GameItem> ItemsRemoveList { get => itemsToRemove; set => itemsToRemove = value; }
        public List<GameItem> Items => items;//{ get => items; set => items = value; } // lehet hogy ez a helyes: => items
        public Player Player => player;
        public bool Exited { get => run; set => run = value; }

        public void LoadMapFromPlainText(string filepath)
        {
            StreamReader myReader = new StreamReader(filepath);
            string MapDimensions = myReader.ReadLine();
            string[] dimensions = MapDimensions.Split(',');
            this.MapHeight = int.Parse(dimensions[0]);
            this.MapWidth = int.Parse(dimensions[1]);

            Console.WindowHeight =  MapHeight;
            Console.WindowWidth = MapWidth;
            int x = 0;
            int y = 0;
            
            while (!myReader.EndOfStream)
            {
                x = 0;
                string MapItems = myReader.ReadLine();
                
                foreach (char c in MapItems)
                {
                    char symbol = c;
                    
                    switch (symbol)
                    {
                        case 'A':
                            items.Add(new GameItem(x,y,ItemType.Ammo));
                            break;
                        case 'B':
                            items.Add(new GameItem(x,y,ItemType.BFGCell));
                            break;
                        case 'D':
                            items.Add(new GameItem(x,y,ItemType.Door));
                            break;
                        case 'E':
                            items.Add(new GameItem(x,y,ItemType.LevelExit));
                            break;
                        case 'M':
                            items.Add(new GameItem(x,y,ItemType.Medikit));
                            break;
                        case 'T':
                            items.Add(new GameItem(x,y,ItemType.ToxicWaste));
                            break;
                        case 'W':
                            items.Add(new GameItem(x,y,ItemType.Wall));
                            break;
                        case 'z':
                            Demons.Add(new Demon(x,y,DemonType.Zombieman));
                            break;
                        case 'i':
                            Demons.Add(new Demon(x,y,DemonType.Imp));
                            break;
                        case 'm':
                            Demons.Add(new Demon(x,y,DemonType.Mancubus));
                            break;
                        case 'p':
                            this.player = new Player(x,y);
                            break;
                        case '_':
                            break;
                            
                    } 
                    x++;
                }
                y++;
            }
            myReader.Close();
        }
        
        private void UserAction() 
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo pressed = Console.ReadKey(true);
                switch (pressed.Key)
                { 
                    case ConsoleKey.RightArrow:
                        Position moveRight = new Position(+1,0);
                        Position estimatedDistanceR = Position.Add(this.player.Position, moveRight);
                        logic.Move(this.Player,estimatedDistanceR);
                        logic.PlayerDirectInteractionLogic();
                        break;

                    case ConsoleKey.LeftArrow:
                        Position moveLeft = new Position(-1 ,0);
                        Position estimatedDistanceL = Position.Add(this.player.Position, moveLeft);
                        logic.Move(this.Player,estimatedDistanceL);
                        logic.PlayerIndirectInteractionLogic();
                        break;

                    case ConsoleKey.UpArrow:
                        Position moveUp = new Position(0,-1);
                        Position estimatedDistanceU = Position.Add(this.player.Position, moveUp);
                        logic.Move(this.Player,estimatedDistanceU);
                        logic.PlayerIndirectInteractionLogic();
                        break;

                    case ConsoleKey.DownArrow:
                        Position moveDown = new Position(0,+1);
                        Position estimatedDistanceD = Position.Add(this.player.Position,moveDown);
                        logic.Move(this.Player,estimatedDistanceD);
                        logic.PlayerIndirectInteractionLogic();
                        break;

                    case ConsoleKey.Escape:
                        Exited = true;
                        break;
                    
                    case ConsoleKey.D:
                        for (int i = 0; i < Items.Count; i++)
                        {
                            Items[i].Interact();
                        }
                        logic.PlayerDirectInteractionLogic();
                        break;
                    case ConsoleKey.A:
                        logic.PlayerAttackLogic();
                        break;
                    case ConsoleKey.S:
                        logic.PlayerBFGAttackLogic();
                        break;
                }
            }
        }
        
        // Run metódus
        public void Run()
        {
            while (!Exited && this.Player.Alive == true)
            {
                stopwatchLogic.Start();
                stopwatchRenderer.Start();
                if (stopwatchLogic.ElapsedMilliseconds > 500)
                {
                    logic.UpdateGameState();
                    stopwatchLogic.Restart();
                }
                if (stopwatchRenderer.ElapsedMilliseconds > 25)
                {
                    renderer.RenderGame();
                    stopwatchRenderer.Restart();
                }
                UserAction();
                Thread.Sleep(25);
            } 
        }

    }
}

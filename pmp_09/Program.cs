namespace pmp_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Position test
            // Position p_1 = new Position(2, 3);
            // Position p_2 = new Position(3, 4);

            //Position osszeg = Position.Add(p_1, p_2);
            //Console.WriteLine(osszeg.X);
            //Console.WriteLine(osszeg.Y);

            //double tav = Position.Distance(p_1, p_2);
            //Console.WriteLine(tav);

            //ConsoleSprite test
            //ConsoleSprite bg = new ConsoleSprite(ConsoleColor.Green,ConsoleColor.Black,'A');

            //Console.WriteLine(bg.Background);
            //Console.WriteLine(bg.Foreground);
            //Console.WriteLine(bg.Glyph);

            //Player test
            //Player player = new Player(2, 3);

            // Console.SetCursorPosition(player.Position.X,player.Position.Y);
            // Console.BackgroundColor = player.Sprite.Background;
            // Console.ForegroundColor = player.Sprite.Foreground;
            // Console.WriteLine(player.Sprite.Glyph);
            
            //Game Test
            Game game = new Game();
            game.LoadMapFromPlainText("/home/benja/Downloads/pmp_09/map/map.txt");
            game.Run();
            //Console.SetCursorPosition(game.Player.Position.X,game.Player.Position.Y);
            //Console.WriteLine(game.Player.Sprite.Glyph);
        }
    }
}

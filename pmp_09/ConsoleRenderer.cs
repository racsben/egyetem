namespace pmp_09;

public class ConsoleRenderer
{
    Game game;

    public ConsoleRenderer(Game game)
    {
        this.game = game;
    }

    private void RenderSingleSprite(Position pos,ConsoleSprite sprite)
    {
        // Console.WindowHeight = 10;
        // Console.WindowWidth = 10;
        if (pos.X < Console.WindowWidth && pos.Y < Console.WindowHeight)
        {
            Console.SetCursorPosition(pos.X, pos.Y);
            Console.BackgroundColor = sprite.Background;
            Console.ForegroundColor = sprite.Foreground;
            Console.Write(sprite.Glyph);
        }
    }

    public void RenderGame()
    {
        Console.CursorVisible = false;
        Console.ResetColor();
        Console.Clear();
            
        // demon render
        foreach (Demon demon in game.Demons)
        {
            RenderSingleSprite(demon.Position,demon.Sprite);
        }
            
        // item render
        foreach (GameItem item in game.Items)
        {
            RenderSingleSprite(item.Position, item.Sprite);
        }
        RenderSingleSprite(game.Player.Position, game.Player.Sprite);
        
        // hud render
        RenderHUD();
    }

    private void RenderHUD()
    {
        Console.SetCursorPosition(0,game.MapHeight);
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"HP: {game.Player.Health} Ammo: {game.Player.Ammo}/{game.Player.MaxAmmo} " +
                          $"BFGAmmo: {game.Player.BfgCells}/{game.Player.MaxBfgCells}");
    }
}
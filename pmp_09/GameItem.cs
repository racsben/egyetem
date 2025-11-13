namespace pmp_09;

public enum ItemType { Ammo, BFGCell, Door, LevelExit, Medikit, ToxicWaste, Wall }
public class GameItem
{
    Position Itemposition;
    ConsoleSprite sprite;
    public ItemType type;
    private double fillingratio;
    bool available;

    public GameItem(int x, int y, ItemType type)
    {
        this.Itemposition = new Position(x, y);
        this.type = type;
        this.available = true;
        SetInitialProperties();
    }

    public ItemType Type => type; 
    public bool Available { get => available; set => available = value; }
    public double FillingRatio { get => fillingratio; set => fillingratio = value; }
    public Position Position { get => Itemposition; set => Itemposition = value; }
    public ConsoleSprite Sprite { get => sprite; set => sprite = value; }

    private void SetInitialProperties()
    {
        switch (Type)
        {
            case ItemType.Ammo:
                this.FillingRatio = 0.0;
                this.sprite = new ConsoleSprite(ConsoleColor.Red, ConsoleColor.Yellow, 'A');
                break;
            case ItemType.BFGCell:
                this.FillingRatio = 0.0;
                this.sprite = new ConsoleSprite(ConsoleColor.Green, ConsoleColor.Yellow, 'B');
                break;
            case ItemType.Door:
                this.FillingRatio = 1.0; 
                this.sprite = new ConsoleSprite(ConsoleColor.DarkGray, ConsoleColor.Yellow, '/');
                break;
            case ItemType.LevelExit:
                this.FillingRatio = 1.0;
                this.sprite = new ConsoleSprite(ConsoleColor.Cyan, ConsoleColor.Black, 'E');
                break;
            case ItemType.Medikit:
                this.FillingRatio = 0.0;
                this.sprite = new ConsoleSprite(ConsoleColor.Gray, ConsoleColor.Red, '+');
                break;
            case ItemType.ToxicWaste:
                this.FillingRatio = 0.0;
                this.sprite = new ConsoleSprite(ConsoleColor.DarkGreen, ConsoleColor.White, ':');
                break;
            case ItemType.Wall:
                this.FillingRatio = 1.0;
                this.sprite = new ConsoleSprite(ConsoleColor.DarkGray, ConsoleColor.DarkGray, '.');
                break;
                
        }
    }

    public void Interact()
    {
        switch (Type)
        {
            case ItemType.Ammo:
                available = false;
                break;
            case ItemType.BFGCell:
                available = false;
                break;
            case ItemType.Medikit:
                available = false;
                break;
            case ItemType.Door:
                this.FillingRatio = 0.0; 
                this.sprite =  new ConsoleSprite(ConsoleColor.DarkGray, ConsoleColor.DarkRed, '/');
                break;
        }
    }
    
}

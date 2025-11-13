using System.Runtime.CompilerServices;

namespace pmp_09;

public enum DemonType { Zombieman, Imp, Mancubus }
public enum DemonStateType { Idle, Move, Attack }
public class Demon
{
    Position demonPosition;
    ConsoleSprite sprite;
    public DemonType demontype;
    public DemonStateType state;
    double fillingRatio;
    int health;
    bool alive;
    int sightrange;
    int attackrange;
    int speed;
    
    public Demon(int x, int y, DemonType demontype)
    {
        this.Alive = true;
        this.demonPosition = new Position(x, y);
        this.demontype = demontype;
        this.State = DemonStateType.Idle;
        SetInitialProperties();
    }

    public int Speed { get => speed; set => speed = value; }
    public Position Position { get => demonPosition; set => demonPosition = value; }
    public ConsoleSprite Sprite { get => sprite; set => sprite = value; }
    public DemonStateType State { get => state; set => state = value; }
    public  DemonType Type { get => demontype; set => demontype = value; }
    public double  FillingRatio { get => fillingRatio; set => fillingRatio = value; }
    public int Health { get => health; set => health = value; }
    public bool Alive { get => alive; set => alive = value; }
    public int Sightrange { get => sightrange; set => sightrange = value; }
    public int Attackrange { get => attackrange; set => attackrange = value; }
    
    private void SetInitialProperties()
    {
        switch (Type)
        {
            case DemonType.Zombieman:
                FillingRatio = 0.4;
                Health = 20;
                Sightrange = 3;
                Attackrange = 1;
                Speed = 70;
                this.sprite = new ConsoleSprite(ConsoleColor.Black, ConsoleColor.White, 'o');
                break;
            
            case DemonType.Imp:
                FillingRatio = 0.4;
                Health = 60;
                Sightrange = 6;
                Attackrange = 3;
                Speed = 93;
                this.sprite = new ConsoleSprite(ConsoleColor.Black, ConsoleColor.Red, 'o');
                break;
            
            case DemonType.Mancubus:
                FillingRatio = 0.96;
                Health = 600;
                Sightrange = 9;
                Attackrange = 6;
                Speed = 70;
                this.sprite = new ConsoleSprite(ConsoleColor.Black, ConsoleColor.Red, 'O');
                break;
        }
    }
    
    public void UpdateState(Player player)
    {
        double distanceOfPlayer = Position.Distance(player.Position, demonPosition);
        if (distanceOfPlayer < Attackrange)
            this.State = DemonStateType.Attack;
        if (distanceOfPlayer < Sightrange)
            this.State = DemonStateType.Move;
        else
            this.State = DemonStateType.Idle;
    }

    public void TakeDamage(int damage)
    {
        this.Health -= damage;
        if (this.Health <= 0)
            this.Alive = false;
    }
}
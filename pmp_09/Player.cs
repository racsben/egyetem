using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pmp_09
{
    public class Player
    {
        Position playerPosition;
        ConsoleSprite sprite;
        double fillingRatio;
        int health;
        int ammo;
        bool alive;
        int combatpoints;
        int sightrange;
        int bfgcells;
        
        public Player(int x, int y)
        {
            this.FillingRatio = 0.4;
            this.Health = 100;
            this.Sightrange = 8;
            this.Alive = true;
            this.Ammo = 4;
            this.playerPosition = new Position(x, y);
            this.sprite = new ConsoleSprite(ConsoleColor.Black, Foreground:ConsoleColor.Green, '0');
        }

        public int BfgCells
        { get => bfgcells;
            set
            {
                int corrected = Math.Min(value, MaxBfgCells);
                this.bfgcells = corrected;
            }
        }
        public int MaxBfgCells => 3;

        public int MaxHealth => 100 + (CombatPoints / 100);
        public int MaxAmmo => 100 + (CombatPoints / 50);
        public int CombatPoints { get => combatpoints; set => combatpoints = value; }
        public bool Alive { get => alive; set => alive = value; }
        public int Sightrange { get => sightrange; set => sightrange = value; }
        public int Health 
        { get => health;
            set
            {
                int corrected = Math.Min(value, MaxHealth);
                this.health = corrected;
            } 
        }
        public int Ammo 
        { get => ammo;
            set
            {
                int corrected = Math.Min(value, MaxAmmo);
                this.ammo = corrected;
            }
        }
        public double FillingRatio { get => fillingRatio; set => fillingRatio = value; }
        public Position Position { get => playerPosition; set => playerPosition = value; }
        public ConsoleSprite Sprite { get => sprite; set => sprite = value; }

        public void Shoot()
        {
            this.Ammo--;
        }

        public void AddCombatPoints(int exp)
        {
            this.CombatPoints += exp;
        }

        public void TakeDamage(int damage)
        {
            this.Health -= damage;
            if (this.Health <= 0)
                Alive = false;
        }

        public void PickUpAmmo(int ammo)
        {
            if (ammo > MaxAmmo)
            {
                int corrected = Math.Min(ammo, MaxAmmo);
                this.Ammo += corrected;
            }
        }
        
        public void PickUpHealth(int health)
        {
            if (health > MaxHealth)
            {
                int corrected = Math.Min(health, MaxHealth);
                this.Health += corrected;
            }
        }

        public void PickUpBFGCell(int bfgCell)
        {
            if (bfgCell > MaxBfgCells)
            {
                int corrected = Math.Min(bfgCell, MaxBfgCells);
                this.BfgCells += corrected;
            }
        }

        public void ShootBfg()
        {
            this.bfgcells--;
        }
    }
}

namespace pmp_09;

public class GameLogic
{
    private Game game;

    public GameLogic(Game game)
    {
        this.game = game;
    }

    private void CleanUpGameItems()
        {
            foreach (GameItem item in game.Items)
            {
                if (item.Available == false)
                {
                    game.ItemsRemoveList.Add(item);
                }
            }

            foreach (GameItem itemtoremove in game.ItemsRemoveList)
            {
                game.Items.Remove(itemtoremove);
            }
            game.ItemsRemoveList.Clear();
        }

        private void CleanUpDemons()
        {
            foreach (Demon demon in game.Demons)
            {
                if (demon.Alive == false)
                {
                    game.DemonsToRemove.Add(demon);
                }
            }

            foreach (Demon demontoremove in game.DemonsToRemove)
            {
                game.Demons.Remove(demontoremove);
            }
            game.DemonsToRemove.Clear();
        }
        
        private void DemonMoveLogic(Demon demon)
        {
            Random RNG = new Random();
            int x = demon.Position.X + RNG.Next(-1, 2); // -1, 0, 1
            int y = demon.Position.Y + RNG.Next(-1, 2);
            Position targetPosition = new Position(x, y);
            Move(demon,targetPosition);
        }
       
        private void DemonAttackLogic(Demon demon)
        {
            Random rnd = new Random();
            int U = 0;
            DemonType type = demon.Type;
            switch (type)
            {
                case DemonType.Zombieman:
                    U = rnd.Next(3, 16);
                    break;
                case DemonType.Imp:
                    U = rnd.Next(3, 25);
                    break;
                case DemonType.Mancubus:
                    U = rnd.Next(8, 65);
                    break;
                    
            }
            GetDemonsWithinDistance(game.Player.Position,game.Player.Sightrange);
            double distanceFromPLayer = Position.Distance(demon.Position, game.Player.Position);
            int N =  game.DemonsWithinDistance.Count;
            double damagedbl = (2.0 * U) / (N * (1.0 + distanceFromPLayer));
            int damage = (int)Math.Round(damagedbl);
            game.Player.TakeDamage(damage);
        }
        
        private void GetGameItemsWithinDistance(Position pos, double distance)
        {
            game.ItemWithinDistance.Clear();
            foreach (GameItem item in game.Items)
            {
                if (Position.Distance(item.Position, pos) <= distance)
                {
                    game.ItemWithinDistance.Add(item);
                }
            }
        }
        
        private void GetDemonsWithinDistance(Position pos, double distance)
        {
            foreach (Demon demon in game.Demons)
            {
                if (Position.Distance(demon.Position, pos) <= distance)
                {
                    game.DemonsWithinDistance.Add(demon);
                }
            }
        }

        private double GetTotalFillingRatio(Position pos)
        {
            double max = 0;
            GetGameItemsWithinDistance(pos,0.0);
            GetDemonsWithinDistance(pos,0.0);
            foreach (GameItem item in game.ItemWithinDistance)
            {
                max += item.FillingRatio;
            }
            
            foreach (Demon demon in game.DemonsWithinDistance)
            {
                max += demon.FillingRatio;
            }
            game.ItemWithinDistance.Clear();
            game.DemonsWithinDistance.Clear();
            return max;
        }
        
        public Position Move(Player p, Position endPosition)
        {
            if (endPosition.X < 0 || endPosition.X >= game.MapWidth || 
                endPosition.Y < 0 || endPosition.Y >= game.MapHeight)
            {
                
                return null; 
            }
            double playerFillingRatio = GetTotalFillingRatio(endPosition) + p.FillingRatio;
            if (playerFillingRatio <= 1.0 )
                return game.Player.Position = endPosition;
            else
            {
                return null;
            }
        }
        
        public Position Move(Demon d, Position endPosition)
        {
            Random rndDbl = new Random();
            rndDbl.NextDouble();
            //long move = (d.Speed/100)*(25/1000.0000);
            if (endPosition.X < 0 || endPosition.X <= game.MapWidth || 
                endPosition.Y < 0 || endPosition.Y >= game.MapHeight)
            {
                
                return null; 
            }
            double demonFillingRatio = GetTotalFillingRatio(endPosition) + d.FillingRatio;
            if (demonFillingRatio <= 1.0 )//&& rndDbl < move)
                return d.Position = endPosition;
            else
            {
                return null;
            }
        }
        
        public void PlayerAttackLogic()
        {
            Random rnd = new Random();
            int U = rnd.Next(35, 106);
            
            bool ammo = false;
            if (game.Player.Ammo > 0)
                ammo = true;
            
            if (ammo == true)
                game.Player.Shoot();
            
            GetDemonsWithinDistance(game.Player.Position,game.Player.Sightrange);
            int N = game.DemonsWithinDistance.Count;
            foreach (Demon demon in game.DemonsWithinDistance)
            {
                double distanceFromEnemy = Position.Distance(game.Player.Position, demon.Position);
                double damagedbl = (2.0 * U) / (N * (1.0 + distanceFromEnemy));
                int damage =  (int)Math.Round(damagedbl);
                demon.TakeDamage(damage);
                
                DemonType type = demon.Type;
                if (demon.Alive == true)
                    switch (type)
                    {
                        case DemonType.Zombieman:
                            game.Player.AddCombatPoints(1);
                            break;
                        case DemonType.Imp:
                            game.Player.AddCombatPoints(3);
                            break;
                        case DemonType.Mancubus:
                            game.Player.AddCombatPoints(10);
                            break;
                    }
            }
        }
        
        public void PlayerBFGAttackLogic()
        {
            Random rnd = new Random();
            int U = rnd.Next(100, 801);
            
            bool bfgammo = false;
            if (game.Player.BfgCells > 0)
                bfgammo = true;
            
            if (bfgammo == true)
                game.Player.ShootBfg();
            
            GetDemonsWithinDistance(game.Player.Position,game.Player.Sightrange);
            int N = game.DemonsWithinDistance.Count;
            foreach (Demon demon in game.DemonsWithinDistance)
            {
                int damage = U;
                demon.TakeDamage(damage);
                DemonType type = demon.Type;
                if (demon.Alive == false)
                    game.Player.AddCombatPoints(1);
            }
        }
        
        private void UpdateDemons()
        {
            foreach (Demon demon in game.Demons)
            {
                demon.UpdateState(game.Player);
                DemonStateType currentState = demon.State;
                switch (currentState)
                {
                    case DemonStateType.Move:
                        DemonMoveLogic(demon);
                        break;
                    
                    case DemonStateType.Attack:
                        DemonAttackLogic(demon);
                        break;
                    
                    case DemonStateType.Idle:
                        break;
                }
                DemonIndirectInteractionLogic(demon);
            }
        }

        public void PlayerDirectInteractionLogic()
        {
            GetGameItemsWithinDistance(game.Player.Position, 1.0);

            foreach (var item in game.ItemWithinDistance)
            {
                switch (item.Type)
                {
                    case ItemType.Door:
                        item.Interact();
                        break;
                    case ItemType.LevelExit:
                        item.Interact();
                        game.Exited = true;
                        break;
                }
            }
        }

        public void PlayerIndirectInteractionLogic()
        {
            GetGameItemsWithinDistance(game.Player.Position, 0.0);
            foreach (var item in game.ItemWithinDistance)
            {
                switch (item.Type)
                {
                    case ItemType.Ammo:
                        item.Interact();
                        if (game.Player.Ammo < game.Player.MaxAmmo)
                            game.Player.PickUpAmmo(5);
                        break;
                    case ItemType.BFGCell:
                        item.Interact();
                        if (game.Player.BfgCells < game.Player.MaxBfgCells)
                            game.Player.PickUpBFGCell(1);
                        break;
                    case ItemType.Medikit:
                        item.Interact();
                        if (game.Player.Health < game.Player.MaxHealth)
                            game.Player.PickUpHealth(25);
                        break;
                    case ItemType.ToxicWaste:
                        item.Interact();
                        game.Player.TakeDamage(5);
                        break;
                }
            }
        }

        public void DemonIndirectInteractionLogic(Demon demon)
        {
            GetGameItemsWithinDistance(demon.Position, 0.0);
            foreach (var item in game.ItemWithinDistance)
            {
                switch (item.Type)
                {
                    case ItemType.ToxicWaste:
                        demon.TakeDamage(5);
                        break;
                }
            }
        }

        public void UpdateGameState()
        {
            UpdateDemons();
            CleanUpGameItems();
            CleanUpDemons();
        }
}

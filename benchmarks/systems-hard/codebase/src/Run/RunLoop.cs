using System;
using System.Collections.Generic;

namespace Game.Core
{
    /// <summary>
    /// Runs text commands against a RunState. Rules:
    /// - fight: fight the next living enemy on the floor.
    /// - bomb / potion: use one from the bag.
    /// - pick: take every pickup, only once the floor is cleared.
    /// - climb: go up, only once the floor is cleared; climbing from the top floor wins the run.
    /// - look: describe the floor (does not use a turn).
    /// - quit: end the run.
    /// After the run is over every command is an error.
    /// </summary>
    public sealed class RunLoop
    {
        public RunLoop(RunState state)
        {
            State = state ?? throw new ArgumentNullException(nameof(state));
        }

        public RunState State { get; }

        public IReadOnlyList<RunEvent> Execute(string input)
        {
            return Execute(Command.Parse(input));
        }

        public IReadOnlyList<RunEvent> Execute(Command command)
        {
            var events = new List<RunEvent>();
            if (State.IsOver)
            {
                events.Add(new RunEvent(RunEventKind.Error, "The run is over."));
                return events;
            }
            bool usedTurn;
            switch (command.Type)
            {
                case CommandType.Fight: usedTurn = Fight(events); break;
                case CommandType.Bomb: usedTurn = Bomb(events); break;
                case CommandType.Potion: usedTurn = Potion(events); break;
                case CommandType.Pick: usedTurn = Pick(events); break;
                case CommandType.Climb: usedTurn = Climb(events); break;
                case CommandType.Look:
                    events.Add(new RunEvent(RunEventKind.Info, Renderer.Describe(State)));
                    usedTurn = false;
                    break;
                case CommandType.Quit:
                    State.Status = RunStatus.Quit;
                    events.Add(new RunEvent(RunEventKind.Quit, "You leave the tower."));
                    usedTurn = true;
                    break;
                default:
                    events.Add(new RunEvent(RunEventKind.Error, $"Unknown command '{command.Text}'."));
                    usedTurn = false;
                    break;
            }
            if (usedTurn)
            {
                State.Turns++;
            }
            return events;
        }

        private bool Fight(List<RunEvent> events)
        {
            Enemy enemy = State.CurrentFloor.NextEnemy();
            if (enemy == null)
            {
                events.Add(new RunEvent(RunEventKind.Error, "There is nothing to fight."));
                return false;
            }
            CombatLog log = CombatResolver.Fight(State.Player, enemy);
            events.Add(new RunEvent(RunEventKind.Fight, string.Join(" ", log.Lines)));
            if (log.PlayerWon)
            {
                Reward(enemy, events);
            }
            else if (!State.Player.IsAlive)
            {
                State.Status = RunStatus.Died;
                events.Add(new RunEvent(RunEventKind.Died, $"You died on floor {State.FloorNumber}."));
            }
            return true;
        }

        private bool Bomb(List<RunEvent> events)
        {
            Enemy enemy = State.CurrentFloor.NextEnemy();
            if (enemy == null)
            {
                events.Add(new RunEvent(RunEventKind.Error, "There is nothing to bomb."));
                return false;
            }
            if (!State.Player.Bag.Remove(ItemType.Bomb))
            {
                events.Add(new RunEvent(RunEventKind.Error, "You have no bombs."));
                return false;
            }
            int dealt = CombatResolver.Bomb(enemy);
            events.Add(new RunEvent(RunEventKind.Fight, $"The bomb hits the {enemy.Name} for {dealt}."));
            if (!enemy.IsAlive)
            {
                Reward(enemy, events);
            }
            return true;
        }

        private bool Potion(List<RunEvent> events)
        {
            if (!State.Player.Bag.Remove(ItemType.Potion))
            {
                events.Add(new RunEvent(RunEventKind.Error, "You have no potions."));
                return false;
            }
            int healed = State.Player.Heal(Items.PotionHeal);
            events.Add(new RunEvent(RunEventKind.Heal, $"You heal {healed} HP."));
            return true;
        }

        private bool Pick(List<RunEvent> events)
        {
            Floor floor = State.CurrentFloor;
            if (!floor.IsCleared)
            {
                events.Add(new RunEvent(RunEventKind.Error, "Enemies guard the floor."));
                return false;
            }
            if (floor.Pickups.Count == 0)
            {
                events.Add(new RunEvent(RunEventKind.Error, "There is nothing to pick up."));
                return false;
            }
            foreach (Pickup p in floor.TakePickups())
            {
                if (p.IsCoins)
                {
                    State.Player.AddCoins(p.Amount);
                    State.CoinsEarned += p.Amount;
                    events.Add(new RunEvent(RunEventKind.Pickup, $"You pick up {p.Amount} coins."));
                }
                else if (State.Player.Bag.Add(p.Item) == 1)
                {
                    events.Add(new RunEvent(RunEventKind.Pickup, $"You pick up a {Items.Name(p.Item)}."));
                }
                else
                {
                    events.Add(new RunEvent(RunEventKind.Info, $"Your bag has no room for the {Items.Name(p.Item)}."));
                }
            }
            return true;
        }

        private bool Climb(List<RunEvent> events)
        {
            if (!State.CurrentFloor.IsCleared)
            {
                events.Add(new RunEvent(RunEventKind.Error, "Enemies block the stairs."));
                return false;
            }
            if (State.FloorNumber == State.Tower.Height)
            {
                State.Status = RunStatus.Won;
                events.Add(new RunEvent(RunEventKind.Won, "You reach the top of the tower!"));
                return true;
            }
            State.FloorNumber++;
            events.Add(new RunEvent(RunEventKind.Climb, $"You climb to floor {State.FloorNumber}."));
            return true;
        }

        private void Reward(Enemy enemy, List<RunEvent> events)
        {
            State.Kills++;
            State.Player.AddCoins(enemy.CoinReward);
            State.CoinsEarned += enemy.CoinReward;
            events.Add(new RunEvent(RunEventKind.Kill, $"The {enemy.Name} drops {enemy.CoinReward} coins."));
            int levels = State.Player.AddXp(enemy.XpReward);
            if (levels > 0)
            {
                events.Add(new RunEvent(RunEventKind.LevelUp, $"You reach level {State.Player.Level}."));
            }
        }
    }
}

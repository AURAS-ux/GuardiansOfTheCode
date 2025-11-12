using Common;
using GuardiansOfTheCode.Commands;
using GuardiansOfTheCode.Observer;
using GuardiansOfTheCode.Proxies;
using GuardiansOfTheCode.Strategies;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ICommand = GuardiansOfTheCode.Commands.ICommand;

namespace GuardiansOfTheCode.Facades
{
    public class GameboardFacade
    {
        private PrimaryPlayer _player;
        private int _level;
        private HttpClient _httpClient;
        private EnemyFactory _enemyFactory;
        private List<IEnemy> _enemies = new List<IEnemy>();

        private CardsProxy _cardsProxy;

        public GameboardFacade()
        {
            _cardsProxy = new CardsProxy();
        }

        public async Task PlayAsync(PrimaryPlayer player, int level)
        {
            _player = player;
            _level = level;
            ConfigurePlayerWeapon();
            await AddPlayerCards();
            InitializeEnemyFactory(_level);
            LoadZombies(_level);
            LoadWerewolves(_level);
            LoadGiants(_level);
            StartTurns();   
        }

        private void ConfigurePlayerWeapon()
        {
            string input;
            int choice;
            while (true)
            {
                Console.WriteLine("Pick a weapon");
                Console.WriteLine("1. Sword");
                Console.WriteLine("2. Fire Staff");
                Console.WriteLine("3. Ice Staff");

                input = Console.ReadLine();
                if (Int32.TryParse(input, out choice))
                {
                    if (choice == 1)
                    {
                        _player.Weapon = new Sword(15, 7);
                        break;
                    }
                    else if (choice == 2)
                    {
                        _player.Weapon = new FireStaff(12, 14);
                        break;
                    }
                    else if (choice == 3)
                    {
                        _player.Weapon = new IceStaff(5, 1);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input, please enter a number between 1 and 3.");
                        continue;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input, please enter a number between 1 and 3.");
                    continue;
                }
            }
        }

        private async Task AddPlayerCards()
        {
            _player.Cards = (await _cardsProxy.GetCards()).ToArray();
        }

        private void InitializeEnemyFactory(int areaLevel)
        {
            _enemyFactory = new EnemyFactory(areaLevel);
        }

        private void LoadZombies(int areaLevel)
        {
            int count;
            if (areaLevel < 5)
            {
                count = 10;
            }
            else
            {
                count = 20;
            }
            for(int i = 0; i < count; i++)
            {
                _enemies.Add(_enemyFactory.SpawnZombie(areaLevel));
            }
        }

        private void LoadWerewolves(int areaLevel)
        {
            int count;
            if(areaLevel < 5)
            {
                count = 3;
            }
            else
            {
                count = 7;
            }
            for (int i = 0; i < count; i++)
            {
                _enemies.Add(_enemyFactory.SpawnWerewolf(areaLevel));
            }
        }

        private void LoadGiants(int areaLevel)
        {
            int count;
            if (areaLevel < 5)
            {
                count = 1;
            }
            else
            {
                count = 3;
            }
            for (int i = 0; i < count; i++)
            {
                _enemies.Add(_enemyFactory.SpawnGiant(areaLevel));
            }
        }

        private void StartTurns()
        {
            IEnemy currentEnemy = null;
            var regularObserver = new HealthChangedObserver(new RegularDamageIndicator());
            var criticalObserver = new HealthChangedObserver(new CriticalHealthIndicator());
            regularObserver.WatchPlayerHealth(_player);
            criticalObserver.WatchPlayerHealth(_player);
            while (true)
            {
                if(currentEnemy == null)
                {
                    if (_enemies.Count > 0)
                    {
                        currentEnemy = _enemies[0];
                        _enemies.RemoveAt(0);
                    }
                    else
                    {
                        Console.WriteLine("You won this level!");
                        break;
                    }
                }
                
                var commands = GetCommands(currentEnemy);
                foreach (var command in commands)
                {
                    command.Execute();
                    if (_player.Health <= 0 || currentEnemy.Health <= 0)
                    {
                        break;
                    }
                }
            }
        }

        private IEnumerable<ICommand> GetCommands(IEnemy enemy)
        {
            List<ICommand> commands = new List<ICommand>();
            commands.Add(new PlayerEnemyBattleCommand(_player, enemy));
            foreach(var card in _player.Cards)
            {
                commands.Add(new CardEnemyBattleCommand(card, enemy));
            }
            return commands;
        }
    }
}

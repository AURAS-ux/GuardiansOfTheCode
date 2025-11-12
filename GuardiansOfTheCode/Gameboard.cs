using Common;
using GuardiansOfTheCode.Adapters;
using GuardiansOfTheCode.Facades;
using MilkyWayponLib;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace GuardiansOfTheCode;

public class Gameboard
{
    private GameboardFacade _facade;
    private PrimaryPlayer _player;
    public Gameboard()
    {
        _player = PrimaryPlayer.Instance;
        _facade = new GameboardFacade();
    }

    public async Task PlayArea(int lvl)
    {
        if(lvl == -1)
        {
            Console.WriteLine("Play the special level mode?");
            Console.ReadKey();
            PlaySpecialLevel();
        }
        else
        {
            await _facade.PlayAsync(_player, lvl);
        }
    }

    private void PlaySpecialLevel()
    {
        _player.Weapon = new WeaponAdapter(new Blaster(20, 15, 15));
    }
}

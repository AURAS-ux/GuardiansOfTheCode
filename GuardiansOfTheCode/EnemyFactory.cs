using System;

namespace GuardiansOfTheCode;

public class EnemyFactory
{
    private int _areaLevel;
    private Stack<Zombie> _zombiesPool = new Stack<Zombie>();
    private Stack<Werewolf> _werewolfsPool = new Stack<Werewolf>();
    private Stack<Giant> _giantsPool = new Stack<Giant>();
    public int AreaLevel => _areaLevel;

    private void PreLoadZombies()
    {
        int count;
        int health;
        int armor;
        int level;

        if (_areaLevel < 3)
        {
            count = 15;
            (health, level, armor) = GetZombieStats(_areaLevel);
        }
        else if (_areaLevel >= 3 && _areaLevel < 10)
        {
            count = 50;
            (health, level, armor) = GetZombieStats(_areaLevel);
        }
        else
        {
            count = 200;
            (health, level, armor) = GetZombieStats(_areaLevel);
        }

        for (int i = 0; i < count; i++)
        {
            _zombiesPool.Push(new Zombie(health, level, armor));
        }
    }

    public void ReclaimZombie(Zombie zombie)
    {
        (int health, int level, int armor) = GetZombieStats(_areaLevel);
        zombie.Health = health;
        zombie.Armor = armor;
        _zombiesPool.Push(zombie);
    }

    public void ReclaimWerewolf(Werewolf werewolf)
    {
        (int health, int level) = GetWerewolfStats(_areaLevel);
        werewolf.Health = health;
        _werewolfsPool.Push(werewolf);
    }

    public void ReclaimGiant(Giant giant)
    {
        (int health, int level) = GetGiantStats(_areaLevel);
        giant.Health = health;
        _giantsPool.Push(giant);
    }

    private (int health, int level, int armor) GetZombieStats(int areaLevel)
    {
        if (areaLevel < 3)
        {
            return (66, 2, 15);
        }
        else if (areaLevel >= 3 && areaLevel < 10)
        {
            return (66, 5, 15);
        }
        else
        {
            return (100, 8, 15);
        }
    }

    private (int health, int level) GetWerewolfStats(int areaLevel)
    {
        if (areaLevel < 5)
        {
            return (100, 12);
        }
        else
        {
            return (100, 20);
        }
    }

    private (int health, int level) GetGiantStats(int areaLevel)
    {
        if (areaLevel < 8)
        {
            return (100, 14);
        }
        else
        {
            return (100, 32);
        }
    }

    private void PreloadWerewolfs()
    {
        int count;
        int health;
        int level;
        if (_areaLevel < 5)
        {
            count = 10;
            (health, level) = GetWerewolfStats(_areaLevel);
        }
        else
        {
            count = 30;
            (health, level) = GetWerewolfStats(_areaLevel);
        }
        for (int i = 0; i < count; i++)
        {
            _werewolfsPool.Push(new Werewolf(health, level));
        }
    }
    
    private void PreloadGiants()
    {
        int count;
        int health;
        int level;
        if (_areaLevel < 8)
        {
            count = 5;
            (health, level) = GetGiantStats(_areaLevel);
        }
        else
        {
            count = 15;
            (health, level) = GetGiantStats(_areaLevel);
        }
        for (int i = 0; i < count; i++)
        {
            _giantsPool.Push(new Giant(health, level));
        }
    }

    public EnemyFactory(int areaLevel)
    {
        _areaLevel = areaLevel;
        PreLoadZombies();
        PreloadWerewolfs();
        PreloadGiants();
    }
    public Zombie SpawnZombie(int areaLevel)
    {
        if(_zombiesPool.Count > 0)
        {
            return _zombiesPool.Pop();
        }
        else
        {
            throw new InvalidOperationException("No zombies available in the pool.");
        }
    }

    public Werewolf SpawnWerewolf(int areaLevel)
    {
        if (_werewolfsPool.Count > 0)
        {
            return _werewolfsPool.Pop();
        }
        else
        {
            throw new InvalidOperationException("No werewolfs available in the pool.");
        }
    }
    
    public Giant SpawnGiant(int areaLevel)
    {
        if (_giantsPool.Count > 0)
        {
            return _giantsPool.Pop();
        }
        else
        {
            throw new InvalidOperationException("No giants available in the pool.");
        }
    }
}

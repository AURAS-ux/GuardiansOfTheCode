using System;
using Common;

namespace Api.Services;

public class CardsService : ICardsService
{
    public IEnumerable<Card> FetchCards()
    {
        return new List<Card>
        {
            new Card("Dragon", 2000, 1000),
            new Card ("Warrior", 2000, 1000),
            new Card ("Mage", 2000, 1000),
            new Card ("Archer", 2000, 1000)
        };
    }
}

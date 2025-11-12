using GuardiansOfTheCode;
using GuardiansOfTheCode.Battlefields;
using GuardiansOfTheCode.Facades;
using System.Net;

//PrimaryPlayer p1 = PrimaryPlayer.Instance;
//Console.WriteLine($"Player Name: {p1.Name}, Level: {p1.Level}");
//try
//{
//    TestApiConnection().Wait();
//    GameboardFacade gameboardFacade = new GameboardFacade();
//    gameboardFacade.PlayAsync(p1, 1).Wait();
//}
//catch(Exception ex)
//{
//    Console.WriteLine($"Error: {ex.Message}");
//}

BattlefieldTemplate battlefield = new SnowyBattlefield();
Console.WriteLine(battlefield.Describe());


static async Task TestApiConnection()
{
    int maxAttemtps = 20;
    int attemptInterval = 2000;
    using (var client = new HttpClient())
    {
        for(int i = 0; i < maxAttemtps; i++)
        {
            try
            {
                var response = await client.GetAsync("http://localhost:5238/api/cards");
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                Console.WriteLine("Lost connection. Attempting to reconnect.");
                Thread.Sleep(attemptInterval);
            }
        }
        throw new Exception("Could not connect to the API after multiple attempts.");
    }
    
} 
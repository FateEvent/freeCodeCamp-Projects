Random rand = new Random();

int coin = rand.Next(0,2);
Console.WriteLine(coin == 0 ? "Head" : "Tails");
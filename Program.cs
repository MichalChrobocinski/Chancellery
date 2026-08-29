using Chancellery.Domain;

const string appVersion = "1.0.1";

Console.WriteLine($"Chancellery v{appVersion}");

Stockpile stockpile = new Stockpile(100, 200, 300, 400);

stockpile.AddResource(ResourceType.Food, 50);

stockpile.AddResource(ResourceType.Food, 100000);

Console.WriteLine($"{stockpile.GetResourceAmount(ResourceType.Wood)}");

Console.WriteLine($"Is Food full: {stockpile.IsFull(ResourceType.Food)}");


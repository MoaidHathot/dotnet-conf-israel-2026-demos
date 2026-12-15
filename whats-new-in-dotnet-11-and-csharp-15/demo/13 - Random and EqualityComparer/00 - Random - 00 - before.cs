int d20 = Random.Shared.Next(1, 21);
long gold = Random.Shared.NextInt64(0, 1_000_000);
byte stones = (byte)Random.Shared.Next(0, 256);
float luck = Random.Shared.NextSingle();
Half hope = (Half)Random.Shared.NextSingle();

new { d20, gold, stones, luck, hope }.Dump();

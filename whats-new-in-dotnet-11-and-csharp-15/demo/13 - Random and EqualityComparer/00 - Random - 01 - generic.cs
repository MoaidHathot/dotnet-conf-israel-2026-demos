int d20 = Random.Shared.NextInteger(1, 21);
long gold = Random.Shared.NextInteger(0L, 1_000_000L);
byte stones = Random.Shared.NextInteger<byte>();
ulong stars = Random.Shared.NextInteger<ulong>();
float luck = Random.Shared.NextBinaryFloat<float>();
Half hope = Random.Shared.NextBinaryFloat<Half>();

new { d20, gold, stones, stars, luck, hope }.Dump();

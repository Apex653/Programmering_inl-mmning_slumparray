Random slump = new Random();


Console.Write("Hur många är det som deltar?");
long deltagare = long.Parse(Console.ReadLine());
int[] poäng = new int[deltagare];
int hp = 0;
int hi = 0;
Console.WriteLine($"Ett slumpoäng för alla {deltagare} deltagare mellan 0 och 100: ");

for (int i = 0; i < deltagare; i++)
{
    
	poäng[i] = slump.Next(0, 100);
	Console.WriteLine(poäng[i]);


	if (poäng[i] > hp)
	{
		hp = poäng[i];
		hi = i;

	}
    
}

Console.WriteLine($"Den högsta poängen = {hp} för deltagare {hi}");



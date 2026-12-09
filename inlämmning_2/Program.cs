Console.Write("Hur många färger vill du slumpa?");
int svar = int.Parse(Console.ReadLine());


string[] färger = { "Röd", "Grön", "Blå", "Gul", "Rosa", "Marinblå", "Lila", "Svart", "Orange", "Brun"};
Random slump = new Random();

for (int i = 0; i < svar; i++)
{
    int s = slump.Next(0, 10);
    Console.WriteLine(färger[s]);

}


 

Console.Write("Hur många dagar vill du simulera?");
int dagar = int.Parse(Console.ReadLine());

int[] temp = new int[dagar];
Random slump = new Random();

double summa = 0;

for (int i = 0; i < dagar; i++)
{
    temp[i] = slump.Next(-20, 41);
    Console.WriteLine(temp[i]);

    summa += temp[i];

}

double medel = summa / dagar;

Console.WriteLine($"Medeltemperaturen är {medel} grader");
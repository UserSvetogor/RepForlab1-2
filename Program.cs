Console.WriteLine("Whats your name?");
string name = Console.ReadLine();
int p,stepen=0,j=1;
Console.WriteLine("VVedite chislo: ");
p = Convert.ToInt32(Console.ReadLine());
for(int i = 0; i < p; i++)
{
    stepen = stepen + j;
    j = j + 2;
}
Console.WriteLine(stepen);
Console.ReadKey();

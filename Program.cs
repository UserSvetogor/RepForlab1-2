using System;
namespace myspace{
class Program{
static void Main()
{
Console.WriteLine("Whats your name?");
string n = Console.ReadLine();
for(int i = 0; i < n.Length; i++)
            {
                Console.WriteLine(n[i]);
            }

}
}
}
// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

int alder = 10;
float højde = 1.65f;
string tekst = "jeg kan godt lide hajer";
Console.WriteLine($"hej jeg hedder bjørk, jeg er {alder}, {højde} meter høj og {tekst}");

if(alder < 3)
{
    Console.WriteLine("baby");


}
else if(alder < 13)
{
    Console.WriteLine("barn");
}
else if(alder < 18)
{
    Console.WriteLine("teenager");
}
else if(alder >= 18)
    {
    Console.WriteLine("voksen");
}
int tæller = 0;
int amount = 1;
while (true)
{



    char input = Console.ReadKey(true).KeyChar;
    if (input == 'g' && tæller > 100)
    {
        tæller = tæller - 100;
        amount = amount + 1;
    }
    else
    {
        tæller = tæller + amount;
    }
    Console.WriteLine(tæller);
}
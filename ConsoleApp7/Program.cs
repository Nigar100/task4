// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
int x = 5;
int y = -3;

if (x > 0 && y < 0)
{
    Console.WriteLine("x musbet, y menfi");
}
else if (x > 0 && y > 0)
{
    Console.WriteLine("her ikisi musbet");
}
else if (x < 0 && y < 0)
{
    Console.WriteLine("her ikisi menfi");
}
else if (x < 0 && y > 0)
{
    Console.WriteLine("x menfi, y musbet");
}
else if (x == 0 || y == 0)
{
    Console.WriteLine("en azi bir eded sifirdir");
}
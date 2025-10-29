using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(IsLandscape(800, 600));
        Console.WriteLine(IsLandscape(600, 800));
        Console.WriteLine(IsLandscape(500, 500));
        Console.WriteLine(IsLandscape(1920, 1080));
        Console.WriteLine(IsLandscape(1080, 1920));
    }
    static bool IsLandscape(int width, int height)
    {
        return width > height;
    }
}
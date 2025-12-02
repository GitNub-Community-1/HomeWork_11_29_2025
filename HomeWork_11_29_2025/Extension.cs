namespace HomeWork_11_29_2025;

public static class Extension
{
    public static void Dump<T>(this IEnumerable<T> list)
    {
        foreach (var ls in list)
        {
            Console.WriteLine($"{ls}");
        }

        Console.WriteLine();
        Console.WriteLine();
    }
}
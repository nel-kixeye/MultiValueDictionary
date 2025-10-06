using System;
using MultiValueDictionary;

class Program
{
    static void Main()
    {
        var mvd1 = new MultiValueDictionary<string, int>();
        mvd1.Add("a", 1);
        mvd1.Add("a", 2);
        mvd1.Add("b", 3);

        var mvd2 = new MultiValueDictionary<string, int>();
        mvd2.Add("a", 2);
        mvd2.Add("a", 4);
        mvd2.Add("c", 5);

        Console.WriteLine("Before UnionWith:");
        PrintMVD(mvd1, "mvd1");
        PrintMVD(mvd2, "mvd2");

        mvd1.UnionWith(mvd2);
        Console.WriteLine("\nAfter UnionWith:");
        PrintMVD(mvd1, "mvd1");

        mvd1 = new MultiValueDictionary<string, int>();
        mvd1.Add("a", 1);
        mvd1.Add("a", 2);
        mvd1.Add("b", 3);
        mvd1.IntersectWith(mvd2);
        Console.WriteLine("\nAfter IntersectWith:");
        PrintMVD(mvd1, "mvd1");

        mvd1 = new MultiValueDictionary<string, int>();
        mvd1.Add("a", 1);
        mvd1.Add("a", 2);
        mvd1.Add("b", 3);
        mvd1.ExceptWith(mvd2);
        Console.WriteLine("\nAfter ExceptWith:");
        PrintMVD(mvd1, "mvd1");

        mvd1 = new MultiValueDictionary<string, int>();
        mvd1.Add("a", 1);
        mvd1.Add("a", 2);
        mvd1.Add("b", 3);
        mvd1.SymmetricExceptWith(mvd2);
        Console.WriteLine("\nAfter SymmetricExceptWith:");
        PrintMVD(mvd1, "mvd1");
    }

    static void PrintMVD<K, V>(IMultiValueDictionary<K, V> mvd, string name)
    {
        Console.WriteLine($"{name}:");
        foreach (var key in mvd.Keys)
        {
            var values = string.Join(", ", mvd.Get(key));
            Console.WriteLine($"  {key}: [{values}]");
        }
        if (mvd.IsEmpty)
            Console.WriteLine("  (empty)");
    }
}

using System;

class Program
{
    static void Main(string[] args)
    {
        string cumle = "Bu bir custom contains methodudur";

        Console.WriteLine(CustomContains(cumle, "Bu"));            
        Console.WriteLine(CustomContains(cumle, "bu"));            
        Console.WriteLine(CustomContains(cumle, "tains"));         
        Console.WriteLine(CustomContains(cumle, "ns Methodudur")); 
        Console.WriteLine(CustomContains(cumle, "bu bir custom")); 
    }

    static bool CustomContains(string source, string value)
    {
        if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(value))
            return false;

        source = source.ToLower();
        value = value.ToLower();

        for (int i = 0; i <= source.Length - value.Length; i++)
        {
            int j;
            for (j = 0; j < value.Length; j++)
            {
                if (source[i + j] != value[j])
                    break;
            }
            if (j == value.Length)
                return true;
        }

        return false;
    }
}

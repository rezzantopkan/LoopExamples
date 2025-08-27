using System;

class Program
{
    static void Main(string[] args)
    {
        // While loop örneği
        int number = 0;

        // Bu döngü number 5’ten küçük olduğu sürece çalışır
        while (number < 5)
        {
            Console.WriteLine("While loop: number = " + number);
            number++; // number’ı 1 arttır
        }

        // Do-While loop örneği
        int count = 0;

        // Do-While her zaman en az 1 kere çalışır
        do
        {
            Console.WriteLine("Do-While loop: count = " + count);
            count++; // count’u 1 arttır
        }
        while (count < 5); // koşul sona yazılır

        Console.WriteLine("Program finished. Press Enter to exit.");
        Console.ReadLine(); // Konsolu açık tut
    }
}

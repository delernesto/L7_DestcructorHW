

using System.Numerics;

class Program
{
    static void PlayCleanupTest()
    {
        System.Console.WriteLine("Play Test.");

        Play? play1 = new Play("Hamlet", "William Shakespeare", 1603, 1);
        Play? play2 = new Play("The Cherry Orchard", "Anton Chekhov", 1904, 2);
        Play? play3 = new Play("Death of a Salesman", "Arthur Miller", 1949, 3);
        play1 = null;
        play2 = null;
        play3 = null;
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();

        using (Play play4 = new Play("The Importance of Being Earnest", "Oscar Wilde", 1895, 4))
        {
            Play? play5 = new Play("A Doll's House", "Henrik Ibsen", 1879, 5);
            play5.Dispose();
        }

        System.Console.WriteLine("Програма PlayCleanupTest завершується.\n");
    }

    static void ShopCleanupTest()
    {
        System.Console.WriteLine("Shop Test.");

        using (Shop shop1 = new Shop("TechWorld", "Downtown", ShopType.Electronics))
        {
            Shop? shop2 = new Shop("FashionHub", "Uptown", ShopType.Clothing);
            shop2.Dispose();
        }

        System.Console.WriteLine("Програма  завершується.");
    }

    static void Main(string[] args)
    {
        PlayCleanupTest();
        ShopCleanupTest();
    }
}
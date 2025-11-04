using System;


namespace Inlämningsuppgift_kapitel_2_uppgift_3
{
     class Program
    {
        static void Main(string[] args)
        {
            int startavgift = 300;
            int kostnadPerKm = 1;
            int extraDagkostnad = 500;

            Console.WriteLine("Hur många dagar vill du hyra bilen?");
                        int dagar = int.Parse(Console.ReadLine());
            Console.WriteLine("Hur många kilometer planerar du att köra?");
            int kilometer = int.Parse(Console.ReadLine());

            

       
            int extraDagar = 0;
            if (dagar > 1)
            {
                extraDagar = dagar - 1;
            }

            int totalKostnad = startavgift + (kostnadPerKm * kilometer) + (extraDagkostnad * extraDagar);

            Console.WriteLine("Den totala hyran blir: " + totalKostnad + " kr");

        }
    }
}

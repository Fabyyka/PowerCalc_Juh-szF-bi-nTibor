using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerCalc_JuhászFábiánTibor
{
    public class PowerCalculator
    {
        public static double CalculatePower(int alap, int hatvany)
        {
            if (alap == 0 && hatvany == 1)
                return 1;

            double eredmeny = 1;

            for (int i = 0; i < Math.Abs(hatvany); i++)
            {
                eredmeny *= alap;
            }

            if (hatvany < 0)
            {
                if (alap == 0)
                    throw new Exception("0 nem emelhető negatív hatványra");
                eredmeny = 1 / eredmeny;
            }
            return eredmeny;
        }
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Add meg az első számot: ");
                int alap = Convert.ToInt32(Console.ReadLine());

                Console.Write("Add meg a hatványt: ");
                int hatvany = Convert.ToInt32(Console.ReadLine());

                double eredmeny = CalculatePower(alap, hatvany);

                Console.WriteLine($"Az eredmény: {eredmeny}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Hibás formátum! Egész számot adj meg.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}

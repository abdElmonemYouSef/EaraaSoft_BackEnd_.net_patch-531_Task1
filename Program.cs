using System.Diagnostics.Metrics;
using System.Globalization;
using System.Numerics;
using System.Threading.Tasks.Sources;

namespace EaraaSoft_BackEnd_.net_patch_531_Task1
{
    class Program
    {
        static void Main(string[] args)
        {

            var US = CultureInfo.GetCultureInfo("en-US");
            var EGP = CultureInfo.GetCultureInfo("ar-EG");

            Console.WriteLine("===============================================================================================");
            Console.WriteLine("    Islam's Carpet Cleaning Service\r\n    Charges:\r\n        $25 per small\r\n        $35 per large\r\n    Sales tax rate is 6%\r\n");
            Console.WriteLine("===============================================================================================");

            Console.WriteLine("please Enter a muber of small Carpet do you have : ");

            int UserIput_SmallCarpet = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("please Enter a muber of Larg Carper do you have : ");

            int UserIput_LargeCarpet = Convert.ToInt32(Console.ReadLine());


            int LargeCarpet_serviceCharges = 35;
            int  SamllCarpet_serviceCharges = 25;
            double TaxRate = 0.06;


            int LargeCarpetCost = LargeCarpet_serviceCharges * UserIput_LargeCarpet; 
            int SmallCarpetCost = SamllCarpet_serviceCharges * UserIput_SmallCarpet; 

            int ServiceChargesBeforTax = LargeCarpetCost + SmallCarpetCost; 

            double TaxCharge  = ServiceChargesBeforTax * TaxRate;

            double TotalCost = ServiceChargesBeforTax + TaxCharge;

            string USFormat = "##,#0.00 \"USD\""; 

            Console.WriteLine("________________________________________________________________________________");
            Console.WriteLine("THIS ISLAM'S CARPET ESTEMATED SEVICE RECEIPT ");
            Console.WriteLine("________________________________________________________________________________");

            Console.WriteLine($"Large Carpet Cost :{LargeCarpet_serviceCharges.ToString(USFormat)}");
            Console.WriteLine($"Small Carpet Cost :{SamllCarpet_serviceCharges.ToString(USFormat) }");
            Console.WriteLine($"Total Cost Before Taxes: {ServiceChargesBeforTax.ToString(USFormat)}");
            Console.WriteLine($"Tax Rate:{TaxRate:p0}");
            Console.WriteLine($"Tax charges:{TaxCharge.ToString(USFormat)}");
            Console.WriteLine("________________________________________________________________________________");
            Console.WriteLine($"Total Cost After Taxes: _________________________ {TotalCost.ToString(USFormat)} ");



            Console.WriteLine($"This An Estimated Cost as per last price list Updates , valid till 30 days form now {DateTime.Now:d}");



            Console.ReadLine(); 
          


        
        }
    }
}

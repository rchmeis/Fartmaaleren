using System.Drawing;
using static System.Net.WebRequestMethods;

namespace Fartmåleren
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                int afstand = 0;
                int tid = 0;

             
                while (true)
                {
                    try
                    {
                        Console.WriteLine("Indtast afstand i km:");
                        string input = Console.ReadLine();
                        afstand = Convert.ToInt32(input);

                        if (afstand < 0)
                        {
                            Console.WriteLine("Fejl: Afstanden kan ikke være negativ.");
                            continue;
                        }
                        break; // Success! Break out of the distance loop.
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Fejl: Feltet må ikke være blankt, og skal være et helt tal uden bogstaver.");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("Fejl: Tallet er for stort.");
                    }
                }

        
                while (true)
                {
                    try
                    {
                        Console.WriteLine("Indtast tid i minutter, f.eks. 55:");
                        string input = Console.ReadLine();
                        tid = Convert.ToInt32(input);

                        if (tid < 0)
                        {
                            Console.WriteLine("Fejl: Tiden kan ikke være negativ.");
                            continue;
                        }
                        if (tid == 0)
                        {
                            Console.WriteLine("Fejl: Tiden kan ikke være 0 minutter.");
                            continue;
                        }
                        break; // Success! Break out of the time loop.
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Fejl: Feltet må ikke være blankt, og skal være et helt tal uden bogstaver.");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("Fejl: Tallet er for stort.");
                    }
                }

               
                try
                {
                    double gnms_hastighed = afstand / (tid / 60.0); //tilføjet .0 ellers ser programmet int/int = 0.
                    Console.WriteLine($"Bilisten kørte {gnms_hastighed:F2} km/t");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Noget uventet gik galt under beregningen: {ex.Message}");
                }
            }
        }
    }

namespace CalculadorDias
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int totalDias, dias = 0, sem = 0, mes = 0, anios = 0;

            Console.WriteLine("Ingresa el total de días");

            totalDias = Convert.ToInt32(Console.ReadLine());

           while (totalDias > 0)// Mientras resten días por contar
           {
                if(totalDias >= 365)// Años
                {
                    anios++; //Sumar un año
                    totalDias -= 365;
                }
                else if (totalDias >= 30 && totalDias < 365)
                {
                    mes++;
                    totalDias -= 30;
                }
                else if (totalDias >= 7)
                {
                    sem++;
                    totalDias -= 7;
                }
                else
                {
                    dias = totalDias;
                    totalDias = 0;
                }
            }

            Console.WriteLine(anios + " años");
            Console.WriteLine(mes + " meses");
            Console.WriteLine(sem + " semanas");
            Console.WriteLine(dias + " días");
        }
    }
}

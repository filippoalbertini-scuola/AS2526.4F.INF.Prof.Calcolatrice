namespace AS2526._4F.INF.Prof.Calcolatrice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Prof;Lab2.11;07/10/25;Gestione di una calcolatrice");


            string operatore;
            double numero1;
            double numero2;

            double risultato = 0;

            // chiedi il primo numero
            Console.WriteLine("Digita il primo numero");
            numero1 = Convert.ToDouble(Console.ReadLine());

            // chiedi il secondo numero
            Console.WriteLine("Digita il secondo numero");
            numero2 = Convert.ToDouble(Console.ReadLine());

            // chiedi l'operatore (+ o -)
            Console.WriteLine("Digita l'operatore");
            operatore = Console.ReadLine();

            // dichiarazione e istanziazione dell'oggetto calcolatrice
            Calcolatrice calcolatrice = new Calcolatrice();

            switch (operatore)
            {
                case "+":
                    risultato = calcolatrice.Somma(numero1, numero2);
                    break;
                case "-":
                    risultato = calcolatrice.Sottrazione(numero1, numero2);
                    break;
                default:
                    Console.WriteLine("Operatore non valido");
                    break;
            }
            Console.WriteLine($"Risultato {risultato}");

        }
    }

    /// <summary>
    /// Classe che implementa le funzionalità di una calcolatrice
    /// </summary>
    public class Calcolatrice
    {
        public double Somma(double numero1, double numero2)
        {
            return numero1 + numero2;
        }
        public double Sottrazione(double numero1, double numero2)
        {
            return numero1 - numero2;
        }

        public double Moltiplicazione(double numero1, double numero2)
        {
            return numero1 * numero2;
        }
    }

}

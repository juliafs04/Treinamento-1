using System;

namespace treinamento
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Treinamento\n");

            treinamento.Etapa2.Etapa.Executar();

            Console.WriteLine("\n====================================\n");

            treinamento.Etapa3.Etapa.Executar();

            Console.WriteLine("\nTreinamento finalizado.");
        }
    }
}
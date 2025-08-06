using System;

namespace _04ExercicioIMC
{
    class Program
    {
        static void Main(string [] args)
        {
            Pessoa obj = new Pessoa();
            obj.peso = 75;
            obj.altura = 1.75;

            obj.mensagem();

        }
    }
}
//importar bibliotecas, comandos
using System;

//nome da pasto do projeto, que deve ficar no arquivo principal
namespace _01Conceitos
{
    //nome da classe
    class Program
    {
        //referência ao metodo principal(Main)
        static void Main(string [] args)
        {
            //Instanciação de um objeto
            Pessoa obj = new Pessoa();
            obj.nome = "Rutger";
            obj.idade = 45;
            obj.mensagem();
        }   
    }

}

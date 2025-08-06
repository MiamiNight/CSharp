using System;

class Pessoa
{
    public Pessoa()
    {
        Console.WriteLine("Construtor ativado");
    }

    public Pessoa(string nome)
    {
        Console.WriteLine("Construtor ativado por "+nome);
    }
}
using System;

class Pessoa
{

    public string nome = "Marcos";

    public Pessoa(string nome)
    {
        // Por padrão o programa em alguns casos vai assimilar o valor do metodo e não do atributo de mesmo nome.
        // Como nesse caso onde o Construtor pega o valor do método e não do atributo de mesmo nome.
        Console.WriteLine(nome);
        // O this força o programa a usar o atributo específicado.
        Console.WriteLine(this.nome);
    }
}
using System;

class Pessoa
{
    public double peso, altura;

    public double calculoImc()
    {
        return peso / (altura * altura);
    }

    public string avaliacao(double imc)
    {
        string retorno;

        switch (imc)
        {
            case < 18.5 :
             retorno = "Abaixo do Peso";
                break;
            
            case < 25 :
             retorno = "Peso Normal";
                break;
            
            case < 30 :
             retorno = "Acima do Peso";
                break;
            
            case < 35 :
             retorno = "Obesidade I";
                break;
            
            case < 40 :
             retorno = "Obsedidade II";
                break;

            default :
             retorno = "Obesidade III";
                break;
        }

        return retorno;
        
    }

    public void mensagem()
    {     
        double imc = calculoImc();
        string situacao = avaliacao(imc);
        
        Console.WriteLine("Seu IMC é de "+imc);
        Console.WriteLine("Sua situação é: "+situacao);
    }
}


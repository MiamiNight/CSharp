using System;

class Modificadores
{
    //variavel que guarda o valor da iterações dos modificadores
    public int valorMod;
    public int resultado;
    public int tipoTeste;

    // Instanceamento do D100
    public int valorDado = 0;
    public int valorDadoFinal = 0;
    Random dado = new Random();

    //instânceamento do objeto da classe Mensagem
    Mensagens obj = new Mensagens();

    
    //Tipo do teste
    public void modTipoTeste()
    {
        int mod1;
        do
        {
            mod1 = int.Parse(Console.ReadLine());
        }
        while (mod1 < 1 || mod1 > 2);

        tipoTeste = mod1;
    }


    //Dado d100
    public void dadoAberto()
    {
        int d100 = dado.Next(1, 100);
        obj.mensagemDado = d100;
        obj.mensagemRolagem();
        valorDado = d100;
    }

    public void aberturaAcerto()
    {
        if (valorDado > 95)
        {
            for (bool loop = true; loop != false; )
            {
                obj.mensagemDadoAberto();
                obj.mensagemAcertoCritico();
                int d100 = 0;
                d100 = dado.Next(1, 100);
                valorDado += d100;
                obj.mensagemDado = d100;
                obj.mensagemRolagem();
                valorDadoFinal += valorDado;
                
                if (d100 < 95)
                {
                    loop = false;
                    Console.WriteLine("O resultado final do dado foi :"+valorDadoFinal);
                }
            }

        }

    }

    public void aberturaErro()
    {
        if (valorDado < 6)
        {
            for (bool loop = true; loop != false; )
            {
                obj.mensagemDadoAberto();
                obj.mensagemErroCritico();
                int d100 = 0;
                d100 = dado.Next(1, 100);
                obj.mensagemDado = d100;
                obj.mensagemRolagem();
                d100 = - (d100);
                valorDado += d100;              
                valorDadoFinal = valorDado;

                if (d100 < 95)
                {
                    loop = false;
                    Console.WriteLine("O resultado final do dado foi :"+valorDadoFinal);
                }
            }

        }
    }
     

    //Modificador de Skills
    public void modSkills()
    {
        int mod1;
        do
        {
            mod1 = int.Parse(Console.ReadLine());
        }
        while (mod1 < -100 || mod1 > 100);

        valorMod += mod1;        
    }

    //Modificador de Itens
    public void modItem()
    {
        int mod2;
        do
        {
            mod2 = int.Parse(Console.ReadLine());
        }
        while (mod2 < 0);

        valorMod += mod2;
    }

    //Modificador sobre a porcentagem excedente da ativade de turno
    public void modPorcentagem()
    {
        int mod3;
        do
        {
            mod3 = int.Parse(Console.ReadLine());
        }
        while (mod3 < 0);

        valorMod += mod3;
    }
    
    
    //Metodo para calcular os mods que correlacionam HP e dano sofrido
    public int hpTotal, hpCorrente;

    public void modDanoSofrido()
    {              
        obj.mensagemHpTotal();
        
        do
        {
            hpTotal = int.Parse(Console.ReadLine());
        }
        while (hpTotal < 0);

        obj.mensagemHpCorrente();

        do
        {
            hpCorrente = int.Parse(Console.ReadLine());
        }
        while (hpCorrente < 0);

        int soma = hpTotal - hpCorrente;

        if (soma <= (hpTotal / 4))
        {
            valorMod -= 0; 
        }
        else if (soma > (hpTotal / 4) && soma <= (hpTotal / 2))
        {
            valorMod -= 10;
        }
        else if (soma > (hpTotal / 2) && soma <= (hpTotal / 1.33))
        {
           valorMod -= 20;
        }
        else
        {
              valorMod -= 30;   
        }

    }


    //Modificadores de outros tipos de ferimento
    public void modFerimentos()
    {      
        int mod6;
        
        do
        {
            mod6 = int.Parse(Console.ReadLine());
        }
        while (mod6 < 0 || mod6 > 3);

        if (mod6 == 1)
        {
            obj.mensagemDanoRound();
            
            do
            {
                mod6 = int.Parse(Console.ReadLine());
            }
            while (mod6 < 0);            
                          
            valorMod -= mod6 * 5;
            
        }
        else if (mod6 == 2)
        {
            obj.mensagemSelfDicipline();
            
            do
            {
                mod6 = int.Parse(Console.ReadLine());
            }
            while (mod6 < 0);

            valorMod += (mod6 * 3) - 50;
        }
        else
        {
            valorMod -= 0;
        }
    }

    
    //Metodo que correlaciona pontos de exaustão gastos com a dificuldade de continuar se submetendo a testes
    public int pontosExaustaoTotal;
    public int pontosExaustaoCorrente;
        
    public void modCalculoExaustao()
    {              
        obj.mensagemExaustaoTotal();
        pontosExaustaoTotal = int.Parse(Console.ReadLine());

        obj.mensagemExaustaoCorrente();
        pontosExaustaoCorrente = int.Parse(Console.ReadLine());
        int soma = pontosExaustaoTotal - pontosExaustaoCorrente;

        if (soma <= pontosExaustaoTotal / 4)
        {
            valorMod -= 0; 
        }
        else if (soma > pontosExaustaoTotal / 4 && soma <= pontosExaustaoTotal / 2)
        {
            valorMod -= 5;
        }
        else if (soma > pontosExaustaoTotal / 2 && soma <= pontosExaustaoTotal / 1.33)
        {
            valorMod -= 15;
        }
        else if (soma > pontosExaustaoTotal / 1.33 && soma <= pontosExaustaoTotal / 1.11)
        {
            valorMod -= -30;
        }
        else if (soma > pontosExaustaoTotal / 1.11 && soma <= pontosExaustaoTotal / 1.01)
        {
            valorMod -= 60;
        }
        else
        {
            valorMod -= 100;
        }

    }


    //Metodo que aplica o modificador relacionado a dificuldade
    public void modDificuldade()
    {
        int mod4;

        do
        {
            mod4 = int.Parse(Console.ReadLine());
        }
        while (mod4 > 9 || mod4 < 1);
        

        switch (mod4)
        {
            case 1 :
                valorMod += 30;
                break;
            case 2 :
                valorMod += 20;
                break;
            case 3 :
                valorMod += 10;
                break;
            case 4 :
                valorMod += 0;
                break;
            case 5 :
                valorMod -= 10;
                break;
            case 6 :
                valorMod -= 20;
                break;
            case 7 :
                valorMod -= 30;
                break;
            case 8 :
                valorMod -= 50;
                break;
            default :
                valorMod -= 70;
                break;         
        }

    }


    //Metodo que confere a situação de combate e aplica os modificadores corretos
    public void modSituacaoCombate()
    {
        int mod4;
        
        do
        {   
            mod4 = int.Parse(Console.ReadLine());  
        }    
        while (mod4 == 0 || mod4 > 3);
                
        switch (mod4)
        {
            case 1 :
                valorMod -= 20;
                break;
            case 2 :
                valorMod -= 10;
                break;
            default :
                valorMod -= 0;
                break;
        }

    }


    //Metodo que confere a iluminação do ambiente, quando desvantajosa, e aplica os modificadores corretos 
    public void modIluminacao()
    {
        int mod5;

        do
        {   
            mod5 = int.Parse(Console.ReadLine());   
        }    
        while (mod5 == 0 || mod5 > 2);

         if (mod5 == 1)
            {
                obj.mensagemIluminacao2();
                
                int mod6;
                
                do
                {   
                    mod6 = int.Parse(Console.ReadLine());
                }    
                while (mod6 == 0 || mod6 > 6);

                obj.mensagemGenero();

                int mod7;

                do
                {   
                    mod7 = int.Parse(Console.ReadLine());
                }    
                while (mod7 == 0 || mod7 > 4);

                switch (mod6)
                {
                    case 1 :
                        if (mod7 > 3)
                        {
                            valorMod += 5;
                            break;
                        }
                        else
                        {
                            valorMod += 10;
                            break;
                        }
                                            
                    case 2 :
                        if (mod7 > 3)
                        {
                            valorMod += 2;
                            break;
                        }
                        else
                        {
                            valorMod += 5;
                            break;
                        }                        
                    
                    case 3 :
                        valorMod += 0;
                        break;
                    
                    case 4 :
                        if (mod7 < 3)
                        {
                            valorMod -= 10;
                            break;
                        }
                        else
                        {
                            valorMod -= 0;
                            break;
                        }
                        
                    case 5 :
                        if (mod7 < 3)
                        {
                            valorMod -= 25;
                            break; 
                        }
                        else
                        {
                            valorMod -= 0;
                            break; 
                        }
                                          
                    default :
                        if (mod7 < 4)
                        {
                            valorMod -= 40;
                            break; 
                        }
                        else
                        {
                            valorMod -= 0;
                            break; 
                        }
                }
                            
            }

    }


    //Metodo que confere a escuridão do ambiente, quando vantajosa, e aplica os modificadores corretos
    public void modEscuridao()
    {
        int mod8;
        
        do
        {   
            mod8 = int.Parse(Console.ReadLine());
        }    
        while (mod8 == 0 || mod8 > 2);

        if (mod8 == 1)
        {
            obj.mensagemIluminacao2();
                
            int mod6;
                
            do
            {   
                mod6 = int.Parse(Console.ReadLine());
            }    
            while (mod6 == 0 || mod6 > 6);

            switch (mod6)
            {
                case 1 :
                    valorMod -= 30;
                    break;
                
                case 2 :
                    valorMod -= 20;
                    break;
                
                case 3 :
                    valorMod -= 0;
                    break;
                
                case 4 :
                    valorMod += 10;
                    break;
                
                case 5 :
                    valorMod += 30;
                    break;
                default :
                    valorMod += 40;
                    break;
            }
                            
        } 

    }

    public void manobraEstaticaRes()
    {
        if (resultado < -25)
        {
            Console.WriteLine("~~~~~~ Falha Espetacular ~~~~~~");
            Console.WriteLine("\r\nVocê fez uma confusão da bulbônica\r\n");
            Console.WriteLine("Ao tentar completar essa tarefa você se esqueceu");
            Console.WriteLine("até dos principios mais básicos dessa manobra.");
            Console.WriteLine("\r\nVocê tem -20 nas suas duas próximas ações enquanto se recupera da falha");
            Console.WriteLine("\r\nSHAME!!!");
            
        }
        else if (resultado > -24 && resultado < 5)
        {
            Console.WriteLine("~~~~~~ Falha Absoluta ~~~~~~");
            Console.WriteLine("Sua falha memorável marca você ao ridiculo");
            Console.WriteLine("Espero que seus pais não estejam olhando...");
        }
        else if (resultado == 66)
        {
            Console.WriteLine("~~~~~~ EVENTO INCOMUM ~~~~~~");
            Console.WriteLine("O resultado final da sua tarefa foi algo inesperadmente embasbacante");
        }
        else if (resultado > 4 && resultado < 76)
        {
            Console.WriteLine("~~~~~~ Falha ~~~~~~");
        }
        else if (resultado > 75 && resultado < 91)
        {
            Console.WriteLine("~~~~~~ Sucesso Parcial ~~~~~~");
            Console.WriteLine("Você executou 20% da tarefa");
        }
        else if (resultado > 90 && resultado < 111)
        {
            Console.WriteLine("~~~~~~ Quase Sucesso ~~~~~~");
            Console.WriteLine("Você executou 80% da tarefa");
        }
        else if (resultado == 100)
        {
            Console.WriteLine("~~~~~~ Sucesso Incomum ~~~~~~");
            Console.WriteLine("Você executou a sua tarefa de forma explendorosa");
        }
        else if (resultado > 110 && resultado < 176)
        {
            Console.WriteLine("~~~~~~ Sucesso ~~~~~~");
        }
        else if (resultado > 175)
        {
            Console.WriteLine("~~~~~~ Sucesso Absoluto ~~~~~~");
            Console.WriteLine("Você opera com essa skill daqui em diante com +10, até que você");
            Console.WriteLine("tire uma Falha Absoluta, ou Falha Espetacular");
        }

    }

    //Modificador relacionado a Moving Maneuver Penalty
    public void modMMP()
    {
        int mod1;
        mod1 = int.Parse(Console.ReadLine());   

        valorMod += mod1; 
    }
    
    
    //Iteração que define a dificuldade e mods relacionados a isso
    public void modDificuldadeMM()
    {
            int mod2;

            do
            {
                mod2 = int.Parse(Console.ReadLine());
            }
            while (mod2 < 0 || mod2 > 10);

            int dificuldade = mod2;

            if (dificuldade == 1) // Dificuldade Routine
            {
                if (valorMod < -200)
                {
                    Console.WriteLine("\r\n\"Voce caiu. +2 Hits. Voce esta fora por dois rounds.\"");
                }
                else if (valorMod > -201 && valorMod < -150)
                {
                    Console.WriteLine("\r\n\"Você falhou em agir.\"");
                }
                else if (valorMod > -151 && valorMod < -100)
                {
                    Console.WriteLine("\r\n\"0\"");
                }
                else if (valorMod > -101 && valorMod < -50)
                {
                    Console.WriteLine("\r\n\"30\"");
                }
                else if (valorMod > -51 && valorMod < -25)
                {
                    Console.WriteLine("\r\n\"50\"");
                }
                else if (valorMod > -26 && valorMod < 1)
                {
                    Console.WriteLine("\r\n\"70\"");
                }
                else if (valorMod > 0 && valorMod < 21)
                {
                    Console.WriteLine("\r\n\"80\"");
                }
                else if (valorMod > 20 && valorMod < 41)
                {
                    Console.WriteLine("\r\n\"90\"");
                }
                else if (valorMod > 40 && valorMod < 56)
                {
                    Console.WriteLine("\r\n\"10\"");
                }
                else if (valorMod > 55 && valorMod < 96)
                {
                    Console.WriteLine("\r\n\"100\"");
                }
                else if (valorMod > 95 && valorMod < 116)
                {
                    Console.WriteLine("\r\n\"110\"");
                }
                else if (valorMod > 115 && valorMod < 136)
                {
                    Console.WriteLine("\r\n\"120\"");
                }
                else if (valorMod > 137 && valorMod < 156)
                {
                    Console.WriteLine("\r\n\"130\"");
                }
                else if (valorMod > 155 && valorMod < 186)
                {
                    Console.WriteLine("\r\n\"140\"");
                }
                else if (valorMod > 185 && valorMod < 276)
                {
                    Console.WriteLine("\r\n\"150\"");
                }
                else 
                {
                    Console.WriteLine("\r\n\"Movimentaçao incrivel, você se sente bem. Cura 3 hits.\"");
                }
           
            }
            else if (dificuldade == 2) // Dificuldade Easy
            {
               if (valorMod < -200)
                {
                    Console.WriteLine("\r\n\"Caiu. Desmaiou. Voce esta fora por 12 rounds. +2 hits\"");
                }
                else if (valorMod > -201 && valorMod < -150)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Perdera 2 rounds. +2 hits \"");
                }
                else if (valorMod > -151 && valorMod < -100)
                {
                    Console.WriteLine("\r\n\"Falhou em agir\"");
                }
                else if (valorMod > -101 && valorMod < -50)
                {
                    Console.WriteLine("\r\n\"10\"");
                }
                else if (valorMod > -51 && valorMod < -25)
                {
                    Console.WriteLine("\r\n\"30\"");
                }
                else if (valorMod > -26 && valorMod < 1)
                {
                    Console.WriteLine("\r\n\"50\"");
                }
                else if (valorMod > 0 && valorMod < 21)
                {
                    Console.WriteLine("\r\n\"60\"");
                }
                else if (valorMod > 20 && valorMod < 41)
                {
                    Console.WriteLine("\r\n\"70\"");
                }
                else if (valorMod > 40 && valorMod < 56)
                {
                    Console.WriteLine("\r\n\"80\"");
                }
                else if (valorMod > 55 && valorMod < 66)
                {
                    Console.WriteLine("\r\n\"90\"");
                }
                else if (valorMod > 65 && valorMod < 106)
                {
                    Console.WriteLine("\r\n\"100\"");
                }
                else if (valorMod > 107 && valorMod < 126)
                {
                    Console.WriteLine("\r\n\"110\"");
                }
                else if (valorMod > 125 && valorMod < 146)
                {
                    Console.WriteLine("\r\n\"120\"");
                }
                else if (valorMod > 145 && valorMod < 166)
                {
                    Console.WriteLine("\r\n\"130\"");
                }
                else if (valorMod > 167 && valorMod < 226)
                {
                    Console.WriteLine("\r\n\"140\"");
                }
                else if (valorMod > 227 && valorMod < 276)
                {
                    Console.WriteLine("\r\n\"Movimentaçao incrivel, voce se sente bem. Cura 3 hits.\"");
                }
                else 
                {
                    Console.WriteLine("\r\n\"Seu movimento brilhante inspira a todos. Seu aliados tem +10 nos por 2 rounds.\"");
                } 
           
            }
            else if (dificuldade == 3) // Dificuldade Light
            {
                if (valorMod < -200)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou os braços. Você esta fora por 6 rounds. +10 hits.\"");
                }
                else if (valorMod > -201 && valorMod < -150)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Você esta fora por 4 rounds. +3 hits.\"");
                }
                else if (valorMod > -151 && valorMod < -100)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Você esta fora por 2 rounds. +2 hits.\"");
                }
                else if (valorMod > -101 && valorMod < -50)
                {
                    Console.WriteLine("\r\n\"Falhou em agir.\"");
                }
                else if (valorMod > -51 && valorMod < -25)
                {
                    Console.WriteLine("\r\n\"10\"");
                }
                else if (valorMod > -26 && valorMod < 1)
                {
                    Console.WriteLine("\r\n\"30\"");
                }
                else if (valorMod > 0 && valorMod < 21)
                {
                    Console.WriteLine("\r\n\"50\"");
                }
                else if (valorMod > 20 && valorMod < 41)
                {
                    Console.WriteLine("\r\n\"60\"");
                }
                else if (valorMod > 40 && valorMod < 56)
                {
                    Console.WriteLine("\r\n\"70\"");
                }
                else if (valorMod > 55 && valorMod < 66)
                {
                    Console.WriteLine("\r\n\"80\"");
                }
                else if (valorMod > 65 && valorMod < 76)
                {
                    Console.WriteLine("\r\n\"90\"");
                }
                else if (valorMod > 75 && valorMod < 116)
                {
                    Console.WriteLine("\r\n\"100\"");
                }
                else if (valorMod > 115 && valorMod < 136)
                {
                    Console.WriteLine("\r\n\"110\"");
                }
                else if (valorMod > 135 && valorMod < 166)
                {
                    Console.WriteLine("\r\n\"120\"");
                }
                else if (valorMod > 167 && valorMod < 186)
                {
                    Console.WriteLine("\r\n\"130\"");
                }
                else if (valorMod > 185 && valorMod < 226)
                {
                    Console.WriteLine("\r\n\"Movimentaçao incrivel, você se sente bem. Cura 4 hits.\"");
                }
                else if (valorMod > 225 && valorMod < 276)
                {
                    Console.WriteLine("\r\n\"Seu movimento brilhante inspira a todos. Seu aliados tem +10 nos por 2 rounds.\"");
                }
                else 
                {
                    Console.WriteLine("\r\n\"Seu movimento brilhante inspira a todos. Seu aliados tem +20 nos por 3 rounds.\"");
                } 
           
            }
            else if (dificuldade == 4) // Dificuldade Medium
            {
                if (valorMod < -200)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou um braço. Você esta fora por 9 rounds. +15 hits.\"");
                }
                else if (valorMod > -201 && valorMod < -150)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou o punho. Você esta fora por 6 rounds. +10 hits.\"");
                }
                else if (valorMod > -151 && valorMod < -100)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Tornoselo torcido. Você esta com -25. +5 hits.\"");
                }
                else if (valorMod > -101 && valorMod < -50)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Pedera 2 rounds. +3 hits.\"");
                }
                else if (valorMod > -51 && valorMod < -25)
                {
                    Console.WriteLine("\r\n\"Falha em agir.\"");
                }
                else if (valorMod > -26 && valorMod < 1)
                {
                    Console.WriteLine("\r\n\"5\"");
                }
                else if (valorMod > 0 && valorMod < 21)
                {
                    Console.WriteLine("\r\n\"10\"");
                }
                else if (valorMod > 20 && valorMod < 41)
                {
                    Console.WriteLine("\r\n\"20\"");
                }
                else if (valorMod > 40 && valorMod < 56)
                {
                    Console.WriteLine("\r\n\"30\"");
                }
                else if (valorMod > 55 && valorMod < 66)
                {
                    Console.WriteLine("\r\n\"40\"");
                }
                else if (valorMod > 65 && valorMod < 76)
                {
                    Console.WriteLine("\r\n\"50\"");
                }
                else if (valorMod > 75 && valorMod < 86)
                {
                    Console.WriteLine("\r\n\"60\"");
                }
                else if (valorMod > 85 && valorMod < 96)
                {
                    Console.WriteLine("\r\n\"70\"");
                }
                else if (valorMod > 95 && valorMod < 106)
                {
                    Console.WriteLine("\r\n\"80\"");
                }
                else if (valorMod > 105 && valorMod < 116)
                {
                    Console.WriteLine("\r\n\"90\"");
                }
                else if (valorMod > 115 && valorMod < 136)
                {
                    Console.WriteLine("\r\n\"100\"");
                }
                else if (valorMod > 135 && valorMod < 146)
                {
                    Console.WriteLine("\r\n\"110\"");
                }
                else if (valorMod > 145 && valorMod < 166)
                {
                    Console.WriteLine("\r\n\"120\"");
                }
                else if (valorMod > 165 && valorMod < 186)
                {
                    Console.WriteLine("\r\n\"Super movimento. Voce se sente bem. Cura 3 hits.\"");
                }
                else if (valorMod > 185 && valorMod < 226)
                {
                    Console.WriteLine("\r\n\"O movimento inspira a todos. Você não está mais atordoado. Aliados estão a +10 por 2 rounds.\"");
                }
                else if (valorMod > 225 && valorMod < 276)
                {
                    Console.WriteLine("\r\n\"Seu movimento inspira a todos. Seus aliados tem +20 por 3 rounds.\"");
                }
                else
                {
                    Console.WriteLine("\r\n\"Seu movimento inspira a todos. Seus aliados tem +25 por 3 rounds.\"");
                } 
            }
            else if (dificuldade == 5) // Dificuldade Hard
            {
                if (valorMod < -200)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou um braço. Voce esta fora por 18 rounds. +20 hits.\"");
                }
                else if (valorMod > -201 && valorMod < -150)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou a perna. Voce esta fora por 9 rounds. +15 hits.\"");
                }
                else if (valorMod > -151 && valorMod < -100)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Quebrou o braço. Você esta fora por 6 rounds. +10 hits.\"");
                }
                else if (valorMod > -101 && valorMod < -50)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Torceu o tornozelo. Você esta com -25. +5 hits.\"");
                }
                else if (valorMod > -51 && valorMod < -25)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Você esta fora por 3 rounds. +5 hits.\"");
                }
                else if (valorMod > -26 && valorMod < 1)
                {
                    Console.WriteLine("\r\n\"Falha em agir.\"");                }
                else if (valorMod > 0 && valorMod < 21)
                {
                    Console.WriteLine("\r\n\"5\"");
                }
                else if (valorMod > 20 && valorMod < 41)
                {
                    Console.WriteLine("\r\n\"10\"");
                }
                else if (valorMod > 40 && valorMod < 56)
                {
                    Console.WriteLine("\r\n\"20\"");
                }
                else if (valorMod > 55 && valorMod < 66)
                {
                    Console.WriteLine("\r\n\"30\"");
                }
                else if (valorMod > 65 && valorMod < 76)
                {
                    Console.WriteLine("\r\n\"40\"");
                }
                else if (valorMod > 75 && valorMod < 86)
                {
                    Console.WriteLine("\r\n\"50\"");
                }
                else if (valorMod > 85 && valorMod < 96)
                {
                    Console.WriteLine("\r\n\"60\"");
                }
                else if (valorMod > 95 && valorMod < 106)
                {
                    Console.WriteLine("\r\n\"70\"");
                }
                else if (valorMod > 105 && valorMod < 116)
                {
                    Console.WriteLine("\r\n\"80\"");
                }
                else if (valorMod > 115 && valorMod < 126)
                {
                    Console.WriteLine("\r\n\"90\"");
                }
                else if (valorMod > 125 && valorMod < 146)
                {
                    Console.WriteLine("\r\n\"100\"");
                }
                else if (valorMod > 145 && valorMod < 156)
                {
                    Console.WriteLine("\r\n\"110\"");
                }
                else if (valorMod > 155 && valorMod < 166)
                {
                    Console.WriteLine("\r\n\"120\"");
                }
                else if (valorMod > 165 && valorMod < 186)
                {
                    Console.WriteLine("\r\n\"Escelente movimento. Você não está mais atordoado. Aliados estão a +10 por 2 rounds.\"");
                }
                else if (valorMod > 185 && valorMod < 226)
                {
                    Console.WriteLine("\r\n\"Seu movimento inspira a seus companheiros. Seus aliados tem +20 por 3 rounds.\"");
                }
                else if (valorMod > 225 && valorMod < 276)
                {
                    Console.WriteLine("\r\n\"Seu movimento inspira a seus companheiros. Seus aliados tem +25 por 3 rounds.\"");
                }
                else
                {
                    Console.WriteLine("\r\n\"Seu movimento inspira a todos. Seus aliados tem +30 por 3 rounds.\"");
                }          

            }
            else if (dificuldade == 6) // Dificuldade Very Hard
            {
                if (valorMod < -200)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou os braços e o pescoço. Voce esta fora por 60 rounds. +30 hits.\"");
                }
                else if (valorMod > -201 && valorMod < -150)
                {
                    Console.WriteLine("\r\n\"Caiu. Braços quebrados. Seus braços são inuteis. Voce esta fora por 18 rounds. +20 hits.\"");
                }
                else if (valorMod > -151 && valorMod < -100)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou a perna. Voce esta fora por 6 rounds. +15 hits.\"");
                }
                else if (valorMod > -101 && valorMod < -50)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou o punho. Você esta fora por 6 rounds. +10 hits. Não muito suave.\"");
                }
                else if (valorMod > -51 && valorMod < -25)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Torceu o tornozelo e rompeu o ligamento. Você esta com -30. +15 hits.\"");
                }
                else if (valorMod > -26 && valorMod < 1)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Você esta fora por 3 rounds. +5 hits.\""); 
                }
                else if (valorMod > 0 && valorMod < 21)
                {
                    Console.WriteLine("\r\n\"Falha em agir.\"");
                }
                else if (valorMod > 20 && valorMod < 41)
                {
                    Console.WriteLine("\r\n\"5\"");
                }
                else if (valorMod > 40 && valorMod < 56)
                {
                    Console.WriteLine("\r\n\"10\"");
                }
                else if (valorMod > 55 && valorMod < 66)
                {
                    Console.WriteLine("\r\n\"20\"");
                }
                else if (valorMod > 65 && valorMod < 76)
                {
                    Console.WriteLine("\r\n\"30\"");
                }
                else if (valorMod > 75 && valorMod < 86)
                {
                    Console.WriteLine("\r\n\"40\"");
                }
                else if (valorMod > 85 && valorMod < 96)
                {
                    Console.WriteLine("\r\n\"50\"");
                }
                else if (valorMod > 95 && valorMod < 106)
                {
                    Console.WriteLine("\r\n\"60\"");
                }
                else if (valorMod > 105 && valorMod < 116)
                {
                    Console.WriteLine("\r\n\"70\"");
                }
                else if (valorMod > 115 && valorMod < 126)
                {
                    Console.WriteLine("\r\n\"80\"");
                }
                else if (valorMod > 125 && valorMod < 136)
                {
                    Console.WriteLine("\r\n\"90\"");
                }
                else if (valorMod > 135 && valorMod < 156)
                {
                    Console.WriteLine("\r\n\"100\"");
                }
                else if (valorMod > 155 && valorMod < 166)
                {
                    Console.WriteLine("\r\n\"110\"");
                }
                else if (valorMod > 165 && valorMod < 186)
                {
                    Console.WriteLine("\r\n\"120\"");
                }
                else if (valorMod > 185 && valorMod < 226)
                {
                    Console.WriteLine("\r\n\"Seu movimento inspira a seus companheiros. Seus aliados tem +30 por 2 rounds.\"");
                }
                else if (valorMod > 225 && valorMod < 276)
                {
                    Console.WriteLine("\r\n\"Seu movimento inspira a seus companheiros. Seus aliados tem +30 por 3 rounds.\"");
                }
                else
                {
                    Console.WriteLine("\r\n\"Seu movimento inspira a todos. Seus aliados tem +30 por 4 rounds.\"");
                }          

            }
            else if (dificuldade == 7) // Dificuldade Extremely Hard
            {
                if (valorMod < -200)
                {
                    Console.WriteLine("\r\n\"A queda o envia para um coma de três anos. Espinha quebrada. +30 hits.\"");
                }
                else if (valorMod > -201 && valorMod < -150)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou a coluna e as pernas. Paralisia da parte inferior do corpo. +25 hits.\"");
                }
                else if (valorMod > -151 && valorMod < -100)
                {
                    Console.WriteLine("\r\n\"Caiu. Espedaçou o joelho. Voce esta a -80, fora por 6 rounds. +30 hits.\"");
                }
                else if (valorMod > -101 && valorMod < -50)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou o braço. Você esta fora por 6 rounds. +12 hits.\"");
                }
                else if (valorMod > -51 && valorMod < -25)
                {
                    Console.WriteLine("\r\n\"Caiu. Desmaiado por 18 rounds. +10 hits. Você perdeu parceiro.\"");
                }
                else if (valorMod > -26 && valorMod < 1)
                {
                    Console.WriteLine("\r\n\"Caiu. Torceu o tornozelo e rompeu o ligamento. Você esta a -30. +10 hits.\""); 
                }
                else if (valorMod > 0 && valorMod < 21)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Você está fora por 3 rounds. +5 hits.\"");
                }
                else if (valorMod > 20 && valorMod < 41)
                {
                    Console.WriteLine("\r\n\"Falha em agir.\"");
                }
                else if (valorMod > 40 && valorMod < 56)
                {
                    Console.WriteLine("\r\n\"5\"");
                }
                else if (valorMod > 55 && valorMod < 66)
                {
                    Console.WriteLine("\r\n\"10\"");
                }
                else if (valorMod > 65 && valorMod < 76)
                {
                    Console.WriteLine("\r\n\"20\"");
                }
                else if (valorMod > 75 && valorMod < 86)
                {
                    Console.WriteLine("\r\n\"30\"");
                }
                else if (valorMod > 85 && valorMod < 96)
                {
                    Console.WriteLine("\r\n\"40\"");
                }
                else if (valorMod > 95 && valorMod < 106)
                {
                    Console.WriteLine("\r\n\"50\"");
                }
                else if (valorMod > 105 && valorMod < 116)
                {
                    Console.WriteLine("\r\n\"60\"");
                }
                else if (valorMod > 115 && valorMod < 126)
                {
                    Console.WriteLine("\r\n\"70\"");
                }
                else if (valorMod > 125 && valorMod < 136)
                {
                    Console.WriteLine("\r\n\"80\"");
                }
                else if (valorMod > 135 && valorMod < 146)
                {
                    Console.WriteLine("\r\n\"90\"");
                }
                else if (valorMod > 145 && valorMod < 166)
                {
                    Console.WriteLine("\r\n\"100\"");
                }
                else if (valorMod > 165 && valorMod < 186)
                {
                    Console.WriteLine("\r\n\"110\"");
                }
                else if (valorMod > 185 && valorMod < 226)
                {
                    Console.WriteLine("\r\n\"120\"");
                }
                else if (valorMod > 225 && valorMod < 276)
                {
                    Console.WriteLine("\r\n\"Você tem metade do round para agir.\"");
                }
                else
                {
                    Console.WriteLine("\r\n\"Seu movimento inspira seus aliados. +30 para seus companheiros.\"");
                }          

            }
            else if (dificuldade == 8) // Dificuldade Sheer Folly
            {
                if (valorMod < -200)
                {
                    Console.WriteLine("\r\n\"A queda quebra seu pescoço. Voce morre em 3 rounds.\"");
                }
                else if (valorMod > -201 && valorMod < -150)
                {
                    Console.WriteLine("\r\n\"Caiu. Voce arrebenta sua coluna e esta em coma por 1 ano.\"");
                }
                else if (valorMod > -151 && valorMod < -100)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou os dois braços e o pescoço. Voce esta a -80, fora por 6 rounds. +30 hits.\"");
                }
                else if (valorMod > -101 && valorMod < -50)
                {
                    Console.WriteLine("\r\n\"Caiu. Esmigalhou o joelho. Você esta a -80, por 9 rounds. +30 hits.\"");
                }
                else if (valorMod > -51 && valorMod < -25)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou o braço. Voce esta fora por 6 rounds. +12 hits.\"");
                }
                else if (valorMod > -26 && valorMod < 1)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou o punho. Você esta fora por 2 rounds. +20 hits. Não muito suave.\""); 
                }
                else if (valorMod > 0 && valorMod < 21)
                {
                    Console.WriteLine("\r\n\"Caiu. Destendeu um musculo da perna. Voce está a -25, fora por 2 rounds. +5 hits.\"");
                }
                else if (valorMod > 20 && valorMod < 41)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Voce toma 3 hits por round, esta fora por 2 rounds. +7 hits.\"");
                }
                else if (valorMod > 40 && valorMod < 56)
                {
                    Console.WriteLine("\r\n\"Caiu no chao. Voce esta fora por 3 rounds. +5 hits.\"");
                }
                else if (valorMod > 55 && valorMod < 66)
                {
                    Console.WriteLine("\r\n\"Falha em agir.\"");
                }
                else if (valorMod > 65 && valorMod < 76)
                {
                    Console.WriteLine("\r\n\"5\"");
                }
                else if (valorMod > 75 && valorMod < 86)
                {
                    Console.WriteLine("\r\n\"10\"");
                }
                else if (valorMod > 85 && valorMod < 96)
                {
                    Console.WriteLine("\r\n\"20\"");
                }
                else if (valorMod > 95 && valorMod < 106)
                {
                    Console.WriteLine("\r\n\"30\"");
                }
                else if (valorMod > 105 && valorMod < 116)
                {
                    Console.WriteLine("\r\n\"40\"");
                }
                else if (valorMod > 115 && valorMod < 126)
                {
                    Console.WriteLine("\r\n\"50\"");
                }
                else if (valorMod > 125 && valorMod < 136)
                {
                    Console.WriteLine("\r\n\"60\"");
                }
                else if (valorMod > 135 && valorMod < 146)
                {
                    Console.WriteLine("\r\n\"70\"");
                }
                else if (valorMod > 145 && valorMod < 166)
                {
                    Console.WriteLine("\r\n\"80\"");
                }
                else if (valorMod > 165 && valorMod < 186)
                {
                    Console.WriteLine("\r\n\"90\"");
                }
                else if (valorMod > 185 && valorMod < 276)
                {
                    Console.WriteLine("\r\n\"100\"");
                }
                else
                {
                    Console.WriteLine("\r\n\"Seu movimento atordoa seus inimigos dentro de 30' por 1 round. Você e seus companheiros estao +15.\"");
                }          

            }
            else if (dificuldade == 9) // Dificuldade Absurd
            {
                if (valorMod < -200)
                {
                    Console.WriteLine("\r\n\"A queda quebra seu cranio.\"");
                }
                else if (valorMod > -201 && valorMod < -150)
                {
                    Console.WriteLine("\r\n\"A quedo o paraliza do pescoço para baixo.\"");
                }
                else if (valorMod > -151 && valorMod < -100)
                {
                    Console.WriteLine("\r\n\"Caiu. Voce esbagaçou sua coluna e esta em coma por 1 ano.\"");
                }
                else if (valorMod > -101 && valorMod < -50)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou a coluna e as pernas. Paralesia da parte de baixo do corpo. +25 hits.\"");
                }
                else if (valorMod > -51 && valorMod < -25)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou os braços. Voce esta fora por 18 rounds. +25 hits.\"");
                }
                else if (valorMod > -26 && valorMod < 1)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou a perna. Voce esta a -75, fora por 6 rounds. +10 hits.\""); 
                }
                else if (valorMod > 0 && valorMod < 21)
                {
                    Console.WriteLine("\r\n\"Caiu. Quebrou o braço. Voce está fora por 6 rounds. +15 hits.\"");
                }
                else if (valorMod > 20 && valorMod < 41)
                {
                    Console.WriteLine("\r\n\"Caiu. Desmaiou. Você esta fora por 3 rounds. +10 hits.\"");
                }
                else if (valorMod > 40 && valorMod < 56)
                {
                    Console.WriteLine("\r\n\"Caiu. Torceu o tornozelo. Voce esta a -30. +15 hits.\"");
                }
                else if (valorMod > 55 && valorMod < 66)
                {
                    Console.WriteLine("\r\n\"Caiu. 3 hits por round, fora por 2 rounds. 7 hits.\"");
                }
                else if (valorMod > 65 && valorMod < 76)
                {
                    Console.WriteLine("\r\n\"Congelado por 2 rounds.\"");
                }
                else if (valorMod > 75 && valorMod < 86)
                {
                    Console.WriteLine("\r\n\"Falha em agir.\"");
                }
                else if (valorMod > 85 && valorMod < 96)
                {
                    Console.WriteLine("\r\n\"5\"");
                }
                else if (valorMod > 95 && valorMod < 106)
                {
                    Console.WriteLine("\r\n\"10\"");
                }
                else if (valorMod > 105 && valorMod < 116)
                {
                    Console.WriteLine("\r\n\"20\"");
                }
                else if (valorMod > 115 && valorMod < 126)
                {
                    Console.WriteLine("\r\n\"30\"");
                }
                else if (valorMod > 125 && valorMod < 136)
                {
                    Console.WriteLine("\r\n\"40\"");
                }
                else if (valorMod > 135 && valorMod < 146)
                {
                    Console.WriteLine("\r\n\"50\"");
                }
                else if (valorMod > 145 && valorMod < 156)
                {
                    Console.WriteLine("\r\n\"60\"");
                }
                else if (valorMod > 155 && valorMod < 166)
                {
                    Console.WriteLine("\r\n\"70\"");
                }
                else if (valorMod > 165 && valorMod < 185)
                {
                    Console.WriteLine("\r\n\"80\"");
                }
                else if (valorMod > 185 && valorMod < 226)
                {
                    Console.WriteLine("\r\n\"90\"");
                }
                else if (valorMod > 225 && valorMod < 276)
                {
                    Console.WriteLine("\r\n\"100\"");
                }
                else
                {
                    Console.WriteLine("\r\n\"Seu movimento atordoa seus inimigos dentro de 50' por 1 round. Você e seus companheiros estao +15.\"");
                }          
            }
    }   


    
}
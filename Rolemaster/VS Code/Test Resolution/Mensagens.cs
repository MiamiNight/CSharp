using System;

    class Mensagens
    {
        public int mensagemDado;

        //Mensagens do dado
        public void mensagemRolagem()
        {
            Console.WriteLine("\r\nO valor do dado foi: "+mensagemDado);
        }
        public void mensagemDadoAberto()
        {
            Console.WriteLine("O dado abriu!!!");
        }
        public void mensagemAcertoCritico()
        {
            Console.WriteLine("ACERTO CRÍTICO!!!"); 
        }
        public void mensagemErroCritico()
        {
            Console.WriteLine("ERRO CRÍTICO!!!");
        }
        
        
        //Mensagem sobre o tipo do teste
        public void mensagemTipoTeste()
        {
            Console.WriteLine("\r\nQual tipo de teste sera realizado?");
            Console.WriteLine("1-Manobra Estatica   2-Manobra de Movimento");
        }
        
        
        //Modificador de Skills
        public void mensagemModSkills()
        {
            Console.WriteLine("\r\nQual o modificador provindo da Skill?");
        }


        //Modificador de Item
        public void mensagemModItem()
        {
            Console.WriteLine("\r\nQual o modificador provindo de item(s)?");
        }


        //Percentage of Activity Used
        public void mensagemModPorcentagem()
        {
            Console.WriteLine("\r\nEm quanto sua porcentagem de atividade excedeu o total?");
        }


        //Hits Taken
        public void mensagemHpTotal()
        {
            Console.WriteLine("\r\nQual seu HP total?");
        }
        public void mensagemHpCorrente()
        {
            Console.WriteLine("Qual seu HP corrente?");
        }


        //Modificadores de ferimentos
        public void mensagemFerimentos()
        {
            Console.WriteLine("\r\nVocê sofre de algum desses tipos de ferimentos?");
            Console.WriteLine("1-Dano por round 2-Atordoamento 3-Nenhum desses");
        }
        public void mensagemDanoRound()
        {
            Console.WriteLine("Quanto de dano por round você está sofrendo?");
        }
        public void mensagemSelfDicipline()
        {
            Console.WriteLine("Qual seu bônus de atributo, de Self Dicipline?");
        }

        
        //Pontos de Exaustao Gastos
        public void mensagemExaustaoTotal()
        {
            Console.WriteLine("\r\nQual é o seu total de pontos de Exaustão?");
        }
        public void mensagemExaustaoCorrente()
        {
            Console.WriteLine("Quantos pontos de exaustão você tem nesse momento?");
        }


        //Difficulty
        public void mensagemDificuldade()
        {
            Console.WriteLine("\r\nDigite a opção que corresponde a dificuldade do teste:");
            Console.WriteLine("1-Routine 2-Easy 3-Light 4-Medium 5-Hard 6-Very Hard 7-Extremely Hard 8-Sheer Folly 9-Absurd");
        }

        
        //Mensagens relacionados a situação de combate
        public void mensagemSituacaoCombate()
        {
            Console.WriteLine("\r\nVocê está em uma situação corpo-a-corpo, ou sendo alvejado por projeteis?");
            Console.WriteLine("1-Situação corpo-a-corpo 2-Alvejado por projetreis 3-Fora de situação de combate");
        }


        //Mensagens relacionados a iluminação como um problema
        public void mensagemIluminacao()
        {
            Console.WriteLine("\r\nA iluminação é um problema?");
            Console.WriteLine("1-Sim 2-Não");
        }
        public void mensagemIluminacao2()
        {
            Console.WriteLine("\r\nQuão escuro está o ambiente?");
            Console.WriteLine("1-Sem Sombras 2-Poucas Sombras 3-Consideráveis Sombras 4-Muito Sombrio 5-Escuro 6-Escuridão Total");
        }
        public void mensagemGenero()
        {
            Console.WriteLine("\r\nQual raça você é?");
            Console.WriteLine("1-Humano 2-Halfling 3-Elfo 4-Anão");
        }


        //Mensagens relacionadas a escuridão como vantajosa
        public void mensagemEscuridao()
        {
            Console.WriteLine("\r\nA escuridão é vantajosa?");
            Console.WriteLine("1-Sim 2-Não");
        }


        //Mensagem do moficiador de MMP
        public void mensagemMMP()
        {
        Console.WriteLine("\r\nQual e o seu Moving Maneuver Penalty(Penalidade de Manobras de Movumento)?");
        } 

        //Mensagem sobre qual dificuldade será aplicado no teste 
        public void mensagemDificuldadeMM()
        {
            Console.WriteLine("\r\nQual é a dificuldade do teste?");
            Console.WriteLine("1-Routine 2-Easy 3-Light 4-Medium 5-Hard 6-Very Hard 7-Extremely Hard 8-Sheer Folly 9-Absurd");
        }     

    }
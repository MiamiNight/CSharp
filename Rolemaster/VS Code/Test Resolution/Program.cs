using System;

namespace _TesteResolution
{
    class Program
    {
        static void Main(string [] args)
        {

        Modificadores mods = new Modificadores();
        Mensagens mens = new Mensagens();    
        
            void Maneuver()
            {
                //Tipo de teste
                mens.mensagemTipoTeste();
                mods.modTipoTeste();

                if (mods.tipoTeste == 1)
                {                 
                    //dado
                    mods.dadoAberto();
                    mods.aberturaAcerto();
                    mods.aberturaErro();

                    //skills
                    mens.mensagemModSkills();
                    mods.modSkills();

                    //Item(s)
                    mens.mensagemModItem();
                    mods.modItem();

                    //Porcentagem de atividade
                    mens.mensagemModPorcentagem();
                    mods.modPorcentagem();
                    
                    //Dano Sofrido
                    mods.modDanoSofrido();
                    
                    //Ferimentos
                    mens.mensagemFerimentos();
                    mods.modFerimentos();

                    //Exaustao
                    mods.modCalculoExaustao();

                    //Dificuldade
                    mens.mensagemDificuldade();
                    mods.modDificuldade();

                    //Situação
                    mens.mensagemSituacaoCombate();
                    mods.modSituacaoCombate();

                    //Iluminação como um problema
                    mens.mensagemIluminacao();
                    mods.modIluminacao();

                    //Iluminação como uma vantagem
                    mens.mensagemEscuridao();
                    mods.modEscuridao();

                    //Resultado
                    mods.resultado = mods.valorMod + mods.valorDado; 
                    Console.WriteLine("\r\nO resultado foi: "+mods.resultado);

                    //Resultado Final
                    mods.manobraEstaticaRes();                        
                                    
                }
                else
                {
                    //dado
                    mods.dadoAberto();
                    mods.aberturaAcerto();
                    mods.aberturaErro();

                    //skills
                    mens.mensagemModSkills();
                    mods.modSkills();

                    //Item(s)
                    mens.mensagemModItem();
                    mods.modItem();

                    //MMP
                    mens.mensagemMMP();
                    mods.modMMP();

                    //Porcentagem de atividade
                    mens.mensagemModPorcentagem();
                    mods.modPorcentagem();
                    
                    //Dano Sofrido
                    mods.modDanoSofrido();
                    
                    //Ferimentos
                    mens.mensagemFerimentos();
                    mods.modFerimentos();

                    //Exaustao
                    mods.modCalculoExaustao();

                    //Situação
                    mens.mensagemSituacaoCombate();
                    mods.modSituacaoCombate();

                    //Iluminação como um problema
                    mens.mensagemIluminacao();
                    mods.modIluminacao();

                    //Iluminação como uma vantagem
                    mens.mensagemEscuridao();
                    mods.modEscuridao();

                    //Dificuldade de Moving Moneuver
                    mens.mensagemDificuldadeMM();
                    mods.modDificuldadeMM();
                                       
                }

            Console.ReadLine();
            Console.Clear();

            }

            while (true)
            {
                Maneuver();
            }
            
                                       
        }

        
    }
}
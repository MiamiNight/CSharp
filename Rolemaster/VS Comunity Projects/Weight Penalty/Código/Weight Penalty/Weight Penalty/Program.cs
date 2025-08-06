using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weight_Penalty
{
    internal class Program
    {
       

            static void Main(string[] args)
            {
            void weightP()
            {

                Console.WriteLine("\r\nQual e o peso de carregamento permitido do seu personagem?");
                double pesoPermitido;
                pesoPermitido = double.Parse(Console.ReadLine());

                Console.WriteLine("\r\nQuanto seu personagem esta carregando?");
                double pesoCarregado;
                pesoCarregado = double.Parse(Console.ReadLine());

                Console.WriteLine("\r\nQual seu bonus de força");
                int bonusForca;
                bonusForca = int.Parse(Console.ReadLine());
                bonusForca *= 3;

                Console.WriteLine("\r\nQual seu Armor Quickness Penalty?");
                int aqp;
                aqp = int.Parse(Console.ReadLine());

                double pesoTotal = aqp + bonusForca;

                if (pesoCarregado > pesoPermitido)
                {
                    
                    if (pesoCarregado > pesoPermitido || pesoCarregado < pesoPermitido * 2)
                    {
                        if(pesoTotal -8 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 8);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 2 || pesoCarregado < pesoPermitido * 3)
                    {
                        if (pesoTotal - 16 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 16);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 3 || pesoCarregado < pesoPermitido * 4)
                    {
                        if (pesoTotal - 24 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 24);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 4 || pesoCarregado < pesoPermitido * 5)
                    {
                        if (pesoTotal - 32 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 32);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 5 || pesoCarregado < pesoPermitido * 6)
                    {
                        if (pesoTotal - 40 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 40);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 6 || pesoCarregado < pesoPermitido * 7)
                    {
                        if (pesoTotal - 48 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 48);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 7 || pesoCarregado < pesoPermitido * 8)
                    {

                        if (pesoTotal - 56 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 56);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 8 || pesoCarregado < pesoPermitido * 9)
                    {
                        if (pesoTotal - 64 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 64);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 9 || pesoCarregado < pesoPermitido * 10)
                    {
                        if (pesoTotal - 72 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 72);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 10 || pesoCarregado < pesoPermitido * 11)
                    {
                        if (pesoTotal - 80 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 80);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 11 || pesoCarregado < pesoPermitido * 12)
                    {
                        if (pesoTotal - 88 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 88);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else if (pesoCarregado > pesoPermitido * 12 || pesoCarregado < pesoPermitido * 13)
                    {
                        if (pesoTotal - 96 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 96);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }
                    else
                    {
                        if (pesoTotal - 104 >= 0)
                        {
                            Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                        }
                        else
                        {
                            Console.Write("\r\nVocê esta com ");
                            Console.Write(pesoTotal - 104);
                            Console.Write(" de Weight Penalty(Penalidade de Sobrepeso)\r\n");
                        }
                    }


                }
                else
                {
                    Console.WriteLine("\r\nVoce nao esta com sobrepeso\r\n");
                }

                Console.ReadLine();
                Console.Clear();

            }

            while (true)
            {
                weightP();
            }

        }
    }
 }


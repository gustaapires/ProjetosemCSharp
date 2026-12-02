using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LPmaio2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            /*trabalho realizado em dupla ANIBAL MOUSINHO & RODRIGO GUSTAVO PIRES
             * */
            //MF = 0,35 * P1 + 0,35 * P2 + 0,30 * MProg
            //MProg = Media aritmética de 3 programas propostos

            /*atividade de programação 2
            
            implementar um código em C# tal que, quando o programa for executado, ele exiba para o usuário o menu de uma lanchonete, contendo opções de bebidas e lanches. Um exemplo seria:
            1. refrigerante em lata $5,00
            2. Suco de caixinha $4,00
            3. Cachorro quente $9,00
            4. Hamburguer $10,00
            5. X-eggs $12,00
            6. Sair menu

            Após o usuário, especificar um opção, deve-se pedir que ele digite a quantidade. O menu deve ser reaprentado até que o usuário digite a opção correspondente a "Encerrar". 
            A exibição do menu deve ser implementada dentro de um laço do-while.
            A determinação de qual a opção digitada em cada rodada do laço deve ser feita por meio do uso de um switch-case, onde inclusive, deve-se calcular o valor parcial da conta a ser paga e incrementar esse valor na variável que, ao final, terá o valor total da conta.
            Quando o usuário optar por encerrar deve ser exibido a ele o valor a ser pago, terminando assim o programa.
            */

            int opcao, quantidade;
            double total = 0;

            do
            {

                Console.WriteLine("\n ======== MENU LANCHONETE =======");
                Console.WriteLine("1 > Refrigerante Diet lata: $5,95");
                Console.WriteLine("2 > Suco de graviola 300ml: $9,95");
                Console.WriteLine("3 > Cachorro Quente sem salsicha: $15,95");
                Console.WriteLine("4 > Hamburguer de soja vegana: $15,95");
                Console.WriteLine("5 > X-Omelete de gema mole: $19,95");
                Console.WriteLine("6 > sair do menu");

                opcao = int.Parse(Console.ReadLine());

                
                

                if (opcao >= 1 && opcao <= 5)
                {
                    Console.WriteLine("Digite a quantidade: ");
                    quantidade = int.Parse(Console.ReadLine());
                    double valor_parcial_pedido = 0;
                   

                    switch (opcao)
                    {
                        case 1:
                            
                            valor_parcial_pedido = 5.95 * quantidade;
                            Console.WriteLine("Adicionado" + quantidade + "x Refrigerante Diet Lata");
                            break;

                        case 2:
                            
                            valor_parcial_pedido = 9.95 * quantidade;
                            Console.WriteLine("Adicionado" + quantidade + "x Suco de graviola 300ml");
                            break;

                        case 3:
                            
                            valor_parcial_pedido = 15.95 * quantidade;
                            Console.WriteLine("Adicionado" + quantidade + "x Cachorro quente sem salsicha");
                            break;

                        case 4:
                          
                            valor_parcial_pedido = 15.95 * quantidade;
                            Console.WriteLine("Adicionado" + quantidade + "x Hamburguer de soja vegana");
                            break;

                        case 5:
                            
                            valor_parcial_pedido = 19.95 * quantidade;
                            Console.WriteLine("Adicionado" + quantidade + "x X - Omelete de gema mole");
                            break;


                    }


                    total += valor_parcial_pedido;
                    Console.WriteLine("Subtotal: " + valor_parcial_pedido);
                    Console.WriteLine("Total do pedido: " + total);

                }
                else if (opcao == 6)
                {
                    Console.WriteLine("Fechando pedido");
                }

            } while (opcao != 6);

            Console.WriteLine($"Valor total a pagar: {total:F2} ");






        }
    }
}
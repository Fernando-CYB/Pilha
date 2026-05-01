using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PilhaObjeto
{
    class Pilha
    {
        public Pilha()
        {
            info = 0;
            next = null;
        }

        public void Push(int n, ref Pilha TOPO)
        {
            this.info = n;
            this.next = TOPO;
            TOPO = this;
        }

        public int Pop(ref Pilha TOPO)
        {
            int valorRemovido = 0;

            if (TOPO == null)
            {
                Console.WriteLine("Pilha vazia! Não é possível remover.");
                Console.ReadKey();
                return -1;
            }
            else
            {
                valorRemovido = TOPO.info;
                TOPO = TOPO.next;
                Console.WriteLine($"Elemento {valorRemovido} removido da pilha!");
                Console.ReadKey();
                return valorRemovido;
            }
        }

        public void Listar(Pilha TOPO)
        {
            if (TOPO == null)
            {
                Console.WriteLine("Pilha vazia!");
            }
            else
            {
                Console.WriteLine("Elementos da Pilha:");
                Console.WriteLine("==================");

                Pilha aux = TOPO;
                int posicao = 1;

                while (aux != null)
                {
                    Console.WriteLine($"Posição {posicao}: {aux.info}");
                    aux = aux.next;
                    posicao++;
                }

                Console.WriteLine("==================");
                Console.WriteLine($"Total de elementos: {posicao - 1}");
            }
            Console.ReadKey();
        }

        public int Consultar(Pilha TOPO)
        {
            if (TOPO == null)
            {
                Console.WriteLine("Pilha vazia!");
                Console.ReadKey();
                return -1;
            }
            else
            {
                Console.WriteLine($"Elemento no topo da pilha: {TOPO.info}");
                Console.ReadKey();
                return TOPO.info;
            }
        }

        private int info;
        Pilha next;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Pilha TOPO = null;
            int n, escolha, resultado;
            Pilha pp;

            do
            {
                Console.Clear();
                Console.WriteLine(" Menu Principal");
                Console.WriteLine("==================");
                Console.WriteLine("(1) - Insere um elemento na Pilha");
                Console.WriteLine("(2) - Remove um elemento da Pilha");
                Console.WriteLine("(3) - Consulta o topo da Pilha");
                Console.WriteLine("(4) - Imprime os elementos da Pilha");
                Console.WriteLine("(5) - Para SAIR");
                Console.WriteLine("==================");
                Console.Write("Escolha uma opção: ");

                escolha = int.Parse(Console.ReadLine());

                switch (escolha)
                {
                    case 1: 
                        Console.Clear();
                        pp = new Pilha();
                        Console.Write("Entre com um número: ");
                        n = int.Parse(Console.ReadLine());
                        pp.Push(n, ref TOPO);
                        Console.WriteLine("Elemento inserido com sucesso!");
                        Console.ReadKey();
                        break;

                    case 2: 
                        Console.Clear();
                        if (TOPO == null)
                        {
                            pp = new Pilha();
                            resultado = pp.Pop(ref TOPO);
                        }
                        else
                        {
                            resultado = TOPO.Pop(ref TOPO);
                        }
                        break;

                    case 3:
                        Console.Clear();
                        if (TOPO == null)
                        {
                            Console.WriteLine("Pilha vazia!");
                            Console.ReadKey();
                        }
                        else
                        {
                            TOPO.Consultar(TOPO);
                        }
                        break;

                    case 4: 
                        Console.Clear();
                        if (TOPO == null)
                        {
                            Console.WriteLine("Pilha vazia!");
                            Console.ReadKey();
                        }
                        else
                        {
                            TOPO.Listar(TOPO);
                        }
                        break;

                    case 5: 
                        Console.Clear();
                        Console.WriteLine("Programa encerrado!");
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        Console.ReadKey();
                        break;
                }

            } while (escolha != 5);
        }
    }
}
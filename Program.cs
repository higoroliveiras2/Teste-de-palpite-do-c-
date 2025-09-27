// Importa a biblioteca System, essencial para usar o Console.
using System;

// Namespace para organizar o nosso projeto.
namespace JogoAdivinhacaoNumeros
{
    // Classe principal do programa.
    class Program
    {
        // Ponto de entrada, onde o código começa a ser executado.
        static void Main(string[] args)
        {
            // 1. Definimos o número que o usuário precisa adivinhar.
            const int numeroSecreto = 7;

            // 2. Criamos uma variável para guardar o palpite do usuário.
            //    Inicializamos com 0 (ou qualquer número diferente do secreto).
            int palpite = 0;

            // 3. Exibimos as instruções do jogo.
            Console.WriteLine("--- Jogo de Adivinhar o Número ---");
            Console.WriteLine("Tente adivinhar o número secreto entre 1 e 10.");
            Console.WriteLine("------------------------------------");

            // 4. Início do loop while.
            //    A condição é: "Enquanto o 'palpite' for diferente do 'numeroSecreto'".
            while (palpite != numeroSecreto)
            {
                Console.Write("Digite seu palpite: ");
                // Lê o que o usuário digitou como texto.
                string inputDoUsuario = Console.ReadLine();

                // Tenta converter o texto para um número inteiro.
                // Se conseguir, 'sucesso' será true e o número irá para a variável 'palpite'.
                // Se não conseguir (ex: usuário digitou "abc"), 'sucesso' será false.
                bool sucesso = int.TryParse(inputDoUsuario, out palpite);

                // 5. Verifica se a conversão deu certo.
                if (sucesso)
                {
                    // Se a conversão foi bem-sucedida, verifica se o palpite está correto.
                    if (palpite != numeroSecreto)
                    {
                        Console.WriteLine("Número incorreto. Tente novamente!");
                    }
                }
                else
                {
                    // Se a conversão falhou, avisa o usuário.
                    Console.WriteLine("Entrada inválida. Por favor, digite apenas números.");
                }
            }

            // 6. Esta parte do código só é alcançada quando o loop termina,
            //    ou seja, quando o usuário acerta o número.
            Console.WriteLine("\n------------------------------------");
            Console.WriteLine($"Parabéns! Você acertou! O número secreto era {numeroSecreto}!");
            Console.WriteLine("------------------------------------");

            Console.ReadKey(); // Pausa o programa antes de fechar.
        }
    }
}
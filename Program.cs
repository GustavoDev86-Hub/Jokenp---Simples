// See https://aka.ms/new-console-template for more information
using System;

public enum Jogada { Pedra = 1, Papel = 2, Tesoura = 3 }

class Program
{
    static void Main()
    {
        // Instanciamos o Random UMA VEZ no início
        Random rf = new Random();
        
        Console.WriteLine("--- JOKENPÔ REAL ---");
        Console.WriteLine("Escolha: [1] Pedra, [2] Papel, [3] Tesoura");
        
        string entrada = Console.ReadLine() ?? ""; // Garante que entrada não seja nula
        
        if (int.TryParse(entrada, out int escolhaUsuario) && escolhaUsuario >= 1 && escolhaUsuario <= 3)
        {
            Jogada jogador = (Jogada)escolhaUsuario;
            

            Jogada computador = (Jogada)rf.Next(1, 4); 

            Console.WriteLine($"\n> Você: {jogador}");
            Console.WriteLine($"> Computador: {computador}\n");

            if (jogador == computador)
            {
                Console.WriteLine("Resultado: EMPATE!");
            }
            else if ((jogador == Jogada.Pedra && computador == Jogada.Tesoura) ||
                     (jogador == Jogada.Papel && computador == Jogada.Pedra) ||
                     (jogador == Jogada.Tesoura && computador == Jogada.Papel))
            {
                Console.WriteLine("Resultado: VOCÊ GANHOU!");
            }
            else
            {
                Console.WriteLine("Resultado: COMPUTADOR GANHOU!");
            }
        }
        else
        {
            Console.WriteLine("Opção inválida! Digite 1, 2 ou 3.");
        }
    }
}
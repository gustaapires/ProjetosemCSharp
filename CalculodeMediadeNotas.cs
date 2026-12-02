//Implemente um programa em C# que:
//
//- Preencha uma matriz bidimensional (FLOAT[,]) com 20 linhas e 3 colunas, onde cada linha //representa um aluno e cada coluna representa as notas de P1, P2 e Trabalho, respectivamente.
//- Os valores devem ser gerados aleatoriamente entre 0 e 10, com uma precisão de até duas //casas decimais.
//- Após preencher a matriz, o programa deve imprimir as notas de cada aluno no formato:
//
//Aluno X: nota1, nota2, nota3 -> Média do Aluno: media
//
//Onde:- X é o número do aluno (1 a 20).
//- nota1, nota2 e nota3 são as notas de P1, P2 e Trabalho, respectivamente, com duas casas //decimais e separadas por vírgulas.
//- media é a média do aluno calculada pela fórmula:
//
//\[media = 0.35 \times P1 + 0.35 \times P2 + 0.30 \times Trabalho\]
//
//A média deve ser exibida também com duas casas decimais.
//
//- Após exibir todas as médias individuais, o programa deve calcular e mostrar as médias da //turma nas avaliações P1, P2 e Trabalho, também com duas casas decimais, no formato:
//
//Média da Turma:
//Média na P1: valor
//Média na P2: valor
//Média no Trabalho: valor
//
//Para gerar valores aleatórios em C#, utiliza-se a classe Random, conforme o exemplo a //seguir:
//
//Random random = new Random();
//notas[i, j] = (float)(random.Next(0, 101) / 10.0);



using System;

class Program
{
    static void Main()
    {
        float[,] matrizDeNotasDosAlunos = new float[20, 3];

        Random geradorAleatorio = new Random();
        
        for (int indiceAluno = 0; indiceAluno < 20; indiceAluno++)
        {
            for (int indiceNota = 0; indiceNota < 3; indiceNota++)
            {
               matrizDeNotasDosAlunos[indiceAluno, indiceNota] = geradorAleatorio.Next(0, 1001) / 100.0f;
            }
        }

        float somatoriaNotaProva1 = 0;
        float somatoriaNotaProva2 = 0;
        float somatoriaNotaTrabalho = 0;

        Console.WriteLine("--- Notas e Médias dos Alunos ---\n");

        for (int indiceAluno = 0; indiceAluno < 20; indiceAluno++)
        {
            float notaProva1 = matrizDeNotasDosAlunos[indiceAluno, 0];
            float notaProva2 = matrizDeNotasDosAlunos[indiceAluno, 1];
            float notaTrabalho = matrizDeNotasDosAlunos[indiceAluno, 2];

            somatoriaNotaProva1 += notaProva1;
            somatoriaNotaProva2 += notaProva2;
            somatoriaNotaTrabalho += notaTrabalho;

            float pesoProva1 = 0.35f;
            float pesoProva2 = 0.35f;
            float pesoTrabalho = 0.30f;
            
            float mediaFinalDoAluno = (notaProva1 * pesoProva1) + 
                                      (notaProva2 * pesoProva2) + 
                                      (notaTrabalho * pesoTrabalho);

            Console.WriteLine($"Aluno {indiceAluno + 1}: {notaProva1:F2}, {notaProva2:F2}, {notaTrabalho:F2} -> Média do Aluno: {mediaFinalDoAluno:F2}");
        }

        float mediaGeralProva1 = somatoriaNotaProva1 / 20;
        float mediaGeralProva2 = somatoriaNotaProva2 / 20;
        float mediaGeralTrabalho = somatoriaNotaTrabalho / 20;

        Console.WriteLine("\n--- Média da Turma ---");
        Console.WriteLine($"Média na P1: {mediaGeralProva1:F2}");
        Console.WriteLine($"Média na P2: {mediaGeralProva2:F2}");
        Console.WriteLine($"Média no Trabalho: {mediaGeralTrabalho:F2}");
    }
}

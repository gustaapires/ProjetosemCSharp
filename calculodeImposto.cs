using System;

class Program
{
    static void Main()
    {
        
        Console.WriteLine("Digite o seu salário bruto mensal: R$ ");
        double salarioBrutoMensal = double.Parse(Console.ReadLine());

        
        double aliquotaPercentual = 0;
        double parcelaADeduzir = 0;
        string situacaoDoSalario = "";

        
        if (salarioBrutoMensal <= 2428.80)
        {
            situacaoDoSalario = "Isento de Imposto de Renda.";
            aliquotaPercentual = 0;
            parcelaADeduzir = 0;
        }
        else if (salarioBrutoMensal <= 2826.65)
        {
            situacaoDoSalario = "Isento de Imposto de Renda.";
            aliquotaPercentual = 7.5;
            parcelaADeduzir = 182.16;
        }
        else if (salarioBrutoMensal <= 3751.05)
        {
            situacaoDoSalario = "Isento de Imposto de Renda.";
            aliquotaPercentual = 15.0;
            parcelaADeduzir = 394.16;
        }
        else if (salarioBrutoMensal <= 4664.68)
        {
            situacaoDoSalario = "Isento de Imposto de Renda.";
            aliquotaPercentual = 22.5;
            parcelaADeduzir = 675.49;
        }
        else
        {
            situacaoDoSalario = "Isento de Imposto de Renda.";
            aliquotaPercentual = 27.5;
            parcelaADeduzir = 908.73;
        }

        
        double impostoDevido = (salarioBrutoMensal * aliquotaPercentual / 100) - parcelaADeduzir;

        
        if (impostoDevido < 0)
        {
            impostoDevido = 0;
        }

       
        Console.WriteLine("\n--- Resultado do Imposto de Renda ---");
        Console.WriteLine($"Salário bruto informado: R$ {salarioBrutoMensal:F2}");
        Console.WriteLine($"Situação: {situacaoDoSalario}");
        Console.WriteLine($"Alíquota aplicada: {aliquotaPercentual}%");
        Console.WriteLine($"Parcela a deduzir: R$ {parcelaADeduzir:F2}");
        Console.WriteLine($"Imposto de Renda devido: R$ {impostoDevido:F2}");
    }
}

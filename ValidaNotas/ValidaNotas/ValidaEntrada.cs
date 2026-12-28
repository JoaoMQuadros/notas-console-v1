using System;
using System.Globalization;

public class ValidaEntrada
{
    // Aceita somente notas de 0 a 10, com vírgula ou ponto
    public double ValidadorCaracter()
    {
        while (true)
        {
            string texto = LerLinha().Trim().Replace(',', '.');
            double nota;
            if (double.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out nota) && nota <= 10)
            {
                return nota;
            }
            Console.WriteLine("Você não digitou a nota correta, faça novamente.");
        }
    }

    public string ValidadorNome()
    {
        while (true)
        {
            string nome = LerLinha().Trim();
            if (nome.Length > 0)
            {
                return nome;
            }
            Console.WriteLine("Digite um nome.");
        }
    }

    private string LerLinha()
    {
        string linha = Console.ReadLine();
        if (linha == null)
        {
            Environment.Exit(0); // entrada encerrada
        }
        return linha;
    }
}

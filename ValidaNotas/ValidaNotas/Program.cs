using System;
using System.Collections.Generic;

namespace IniciandoProgramacaoTeste
{
    class program
    {
        static void Main(string[] args)
        {
            RecolheNota recebeNota = new RecolheNota();
            //Informação para o usuário
            Console.WriteLine("|******************|");
            Console.WriteLine("|***Bem vindo ao Validador de notas !!!**|");
            Console.WriteLine("|******************|");
            recebeNota.RecebeNota();
        }
    }
    //---------------------------------------------------------------------------------------------------------------------------//
    public class RecolheNota
    {
        public List<RecebeNota> RecebeNota()
        {
            List<RecebeNota> lstNotasB1 = new List<RecebeNota>();
            ValidaEntrada validador = new ValidaEntrada();
            for (int i = 0; i < 2; i++)
            {
                RecebeNome aluno = new RecebeNome();
                aluno.lstNotas = new List<RecebeNota>();
                Console.WriteLine("|***Qual o nome do aluno(a) ?******|");
                aluno.nomeAluno = validador.ValidadorNome();
                for (int j = 0; j < 2; j++)
                {
                    RecebeNota recebe = new RecebeNota();
                    // Começa a recolher as informações
                    Console.WriteLine("|***Qual a nota do {0} em Matemática ?***|", aluno.nomeAluno);
                    recebe.notaMat = validador.ValidadorCaracter();
                    Console.WriteLine("|***Qual a nota do {0} em Português ?***|", aluno.nomeAluno);
                    recebe.notaPor = validador.ValidadorCaracter();
                    aluno.lstNotas.Add(recebe);
                    lstNotasB1.Add(recebe);
                }
            }
            return lstNotasB1;
        }
    }
    //---------------------------------------------------------------------------------------------------------------------------//
}

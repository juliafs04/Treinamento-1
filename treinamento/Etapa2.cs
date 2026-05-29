using System;
using System.Collections.Generic;

namespace treinamento.Etapa2
{
    public class Etapa
    {
        public static void Executar()
        {
            Console.WriteLine("=== 2ª etapa ===\n");

            // 1 - Tipos explícitos e implícitos com var
            int idade = 23;
            string nome = "Julia";
            var linguagem = "C#";
            var ano = 2026;

            Console.WriteLine("1 - Tipos explícitos e implícitos");
            Console.WriteLine($"Nome: {nome}, Idade: {idade}, Linguagem: {linguagem}, Ano: {ano}\n");

            // 2 - Iterações com for e foreach
            Console.WriteLine("2 - for e foreach");

            string[] alunos = { "Ana", "Bruno", "Carla" };

            Console.WriteLine("Usando for:");
            for (int i = 0; i < alunos.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {alunos[i]}");
            }

            Console.WriteLine("Usando foreach:");
            foreach (string aluno in alunos)
            {
                Console.WriteLine(aluno);
            }

            Console.WriteLine();

            // 3 - Enums e Enums com [Flags]
            Console.WriteLine("3 - Enums e [Flags]");

            DiaSemana dia = DiaSemana.Segunda;
            Permissoes permissoes = Permissoes.Ler | Permissoes.Escrever;

            Console.WriteLine($"Dia escolhido: {dia}");
            Console.WriteLine($"Permissões: {permissoes}");

            bool podeEscrever = (permissoes & Permissoes.Escrever) == Permissoes.Escrever;
            Console.WriteLine($"Pode escrever? {podeEscrever}\n");

            // 4 e 5 - Herança e construtor da classe pai
            Console.WriteLine("4 e 5 - Herança e uso do construtor da classe pai");

            Aluno alunoDev = new Aluno("João", 16, "Desenvolvimento de Sistemas");
            alunoDev.Apresentar();

            Console.WriteLine();

            // 6 - Parâmetros named e optional
            Console.WriteLine("6 - Parâmetros named e optional");

            ExibirMensagem("Mensagem normal");
            ExibirMensagem(texto: "Mensagem usando parâmetro nomeado", vezes: 2);

            Console.WriteLine();

            // 7 - Parâmetros out
            Console.WriteLine("7 - Parâmetros out");

            Calcular(10, 5, out int soma, out int multiplicacao);

            Console.WriteLine($"Soma: {soma}");
            Console.WriteLine($"Multiplicação: {multiplicacao}");

            if (int.TryParse("123", out int numeroConvertido))
            {
                Console.WriteLine($"Número convertido com sucesso: {numeroConvertido}");
            }

            Console.WriteLine();

            // 8 - Arrays
            Console.WriteLine("8 - Arrays");

            int[] notas = { 8, 9, 7, 10 };

            foreach (int nota in notas)
            {
                Console.WriteLine($"Nota: {nota}");
            }

            Console.WriteLine();

            // 9 - Listas
            Console.WriteLine("9 - Listas");

            List<string> tarefas = new List<string>();
            tarefas.Add("Estudar C#");
            tarefas.Add("Criar projeto");
            tarefas.Add("Apresentar trabalho");

            foreach (string tarefa in tarefas)
            {
                Console.WriteLine($"Tarefa: {tarefa}");
            }

            Console.WriteLine();

            // 10 - Dictionary
            Console.WriteLine("10 - Dictionary");

            Dictionary<string, int> estoque = new Dictionary<string, int>();
            estoque["Mouse"] = 10;
            estoque["Teclado"] = 5;
            estoque["Monitor"] = 3;

            foreach (var item in estoque)
            {
                Console.WriteLine($"{item.Key}: {item.Value} unidades");
            }

            if (estoque.TryGetValue("Mouse", out int quantidadeMouse))
            {
                Console.WriteLine($"Quantidade de Mouse: {quantidadeMouse}");
            }

            Console.WriteLine();

            // 11 - Comparação de strings
            Console.WriteLine("11 - Comparação de strings");

            string texto1 = "csharp";
            string texto2 = "CSharp";

            Console.WriteLine($"Usando == : {texto1 == texto2}");
            Console.WriteLine($"Equals normal: {texto1.Equals(texto2)}");
            Console.WriteLine($"Equals ignorando maiúsculas/minúsculas: {string.Equals(texto1, texto2, StringComparison.OrdinalIgnoreCase)}");
            Console.WriteLine($"Compare ignorando maiúsculas/minúsculas: {string.Compare(texto1, texto2, StringComparison.OrdinalIgnoreCase)}");

            Console.WriteLine();

            // 12 - Properties
            Console.WriteLine("12 - Properties");

            Produto produto = new Produto("Notebook", 2500m);
            produto.Preco = 2300m;

            Console.WriteLine(produto.Descricao);

            Console.WriteLine("\n2ª etapa finalizada.");
        }

        static void ExibirMensagem(string texto, int vezes = 1)
        {
            for (int i = 0; i < vezes; i++)
            {
                Console.WriteLine(texto);
            }
        }

        static void Calcular(int a, int b, out int soma, out int multiplicacao)
        {
            soma = a + b;
            multiplicacao = a * b;
        }
    }

    enum DiaSemana
    {
        Domingo,
        Segunda,
        Terca,
        Quarta,
        Quinta,
        Sexta,
        Sabado
    }

    [Flags]
    enum Permissoes
    {
        Nenhuma = 0,
        Ler = 1,
        Escrever = 2,
        Excluir = 4,
        Administrador = Ler | Escrever | Excluir
    }

    class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }

        public Pessoa(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }

        public virtual void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome}, Idade: {Idade}");
        }
    }

    class Aluno : Pessoa
    {
        public string Curso { get; set; }

        public Aluno(string nome, int idade, string curso) : base(nome, idade)
        {
            Curso = curso;
        }

        public override void Apresentar()
        {
            Console.WriteLine($"Aluno: {Nome}, Idade: {Idade}, Curso: {Curso}");
        }
    }

    class Produto
    {
        public string Nome { get; private set; }

        private decimal preco;

        public decimal Preco
        {
            get
            {
                return preco;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("O preço não pode ser negativo.");
                }

                preco = value;
            }
        }

        public string Descricao
        {
            get
            {
                return $"{Nome} - R$ {Preco:F2}";
            }
        }

        public Produto(string nome, decimal preco)
        {
            Nome = nome;
            Preco = preco;
        }
    }
}
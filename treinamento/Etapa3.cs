using System;
using System.Collections.Generic;
using System.Linq;

namespace treinamento.Etapa3
{
    public class Etapa
    {
        public static void Executar()
        {
            Console.WriteLine("=== 3ª etapa ===\n");

            var usuarios = new List<Usuario>()
            {
                new Usuario() { Id = 5, Grupo = "Diretoria", Nome = "Carlos" },
                new Usuario() { Id = 21, Grupo = "Diretoria", Nome = "José" },
                new Usuario() { Id = 3, Grupo = "RH", Nome = "Camila" },
                new Usuario() { Id = 42, Grupo = "RH", Nome = "Joana" },
                new Usuario() { Id = 102, Grupo = "", Nome = "Joaquim" },
                new Usuario() { Id = 7, Grupo = "RH", Nome = "Camila" },
                new Usuario() { Id = 105, Grupo = "Operações", Nome = "Vitor" }
            };

            // 1 - Concatenar uma nova lista de usuários à lista fornecida usando AddRange
            Console.WriteLine("1 - AddRange: concatenando nova lista de usuários");

            var novosUsuarios = new List<Usuario>()
            {
                new Usuario() { Id = 200, Grupo = "Financeiro", Nome = "Mariana" },
                new Usuario() { Id = 201, Grupo = "TI", Nome = "Rafael" }
            };

            usuarios.AddRange(novosUsuarios);

            foreach (var usuario in usuarios)
            {
                Console.WriteLine($"{usuario.Id} - {usuario.Nome} - {usuario.Grupo}");
            }

            Console.WriteLine();

            // 2 - Encontrar todos os usuários que pertencem ao grupo Diretoria
            Console.WriteLine("2 - Usuários do grupo Diretoria");

            Console.WriteLine("Primeira forma usando Where:");
            var diretoriaComWhere = usuarios.Where(usuario => usuario.Grupo == "Diretoria");

            foreach (var usuario in diretoriaComWhere)
            {
                Console.WriteLine($"{usuario.Id} - {usuario.Nome} - {usuario.Grupo}");
            }

            Console.WriteLine();

            Console.WriteLine("Segunda forma usando FindAll:");
            var diretoriaComFindAll = usuarios.FindAll(usuario => usuario.Grupo == "Diretoria");

            foreach (var usuario in diretoriaComFindAll)
            {
                Console.WriteLine($"{usuario.Id} - {usuario.Nome} - {usuario.Grupo}");
            }

            Console.WriteLine();

            Console.WriteLine("Diferença:");
            Console.WriteLine("Where pertence ao LINQ e retorna um IEnumerable, executando a busca de forma adiada.");
            Console.WriteLine("FindAll pertence à List e retorna uma nova List com os itens encontrados.");

            Console.WriteLine();

            // 3 - Encontrar um usuário que não possui grupo usando FirstOrDefault
            Console.WriteLine("3 - FirstOrDefault: usuário que não possui grupo");

            var usuarioSemGrupo = usuarios.FirstOrDefault(usuario => string.IsNullOrWhiteSpace(usuario.Grupo));

            if (usuarioSemGrupo != null)
            {
                Console.WriteLine($"Usuário sem grupo encontrado: {usuarioSemGrupo.Id} - {usuarioSemGrupo.Nome}");
            }
            else
            {
                Console.WriteLine("Não existe usuário sem grupo.");
            }

            Console.WriteLine();

            // 4 - Encontrar um usuário cujo nome seja Camila usando Find
            Console.WriteLine("4 - Find: encontrar um usuário chamado Camila");

            var camila = usuarios.Find(usuario => usuario.Nome == "Camila");

            if (camila != null)
            {
                Console.WriteLine($"Camila encontrada: {camila.Id} - {camila.Nome} - {camila.Grupo}");
            }
            else
            {
                Console.WriteLine("Nenhuma Camila foi encontrada.");
            }

            Console.WriteLine();

            // 5 - Obter uma lista dos ids dos usuários em ordem crescente
            Console.WriteLine("5 - OrderBy e Select: ids em ordem crescente");

            var idsCrescentes = usuarios
                .OrderBy(usuario => usuario.Id)
                .Select(usuario => usuario.Id)
                .ToList();

            foreach (var id in idsCrescentes)
            {
                Console.WriteLine(id);
            }

            Console.WriteLine();

            // 6 - Obter uma lista dos ids dos usuários em ordem decrescente
            Console.WriteLine("6 - OrderByDescending e Select: ids em ordem decrescente");

            var idsDecrescentes = usuarios
                .OrderByDescending(usuario => usuario.Id)
                .Select(usuario => usuario.Id)
                .ToList();

            foreach (var id in idsDecrescentes)
            {
                Console.WriteLine(id);
            }

            Console.WriteLine();

            // 7 - Agrupar usuários por grupo usando GroupBy
            Console.WriteLine("7 - GroupBy: usuários agrupados por grupo");

            var usuariosAgrupados = usuarios.GroupBy(usuario => usuario.Grupo);

            foreach (var grupo in usuariosAgrupados)
            {
                string nomeDoGrupo = string.IsNullOrWhiteSpace(grupo.Key) ? "Sem Grupo" : grupo.Key;

                Console.Write($"{nomeDoGrupo} - ");

                foreach (var usuario in grupo)
                {
                    Console.Write($"{usuario.Nome}{usuario.Id}{nomeDoGrupo} ");
                }

                Console.WriteLine();
            }

            Console.WriteLine();

            // 8 - Obter uma lista de Pessoas a partir da lista de Usuários
            Console.WriteLine("8 - Lista de Pessoas a partir da lista de Usuários");

            Console.WriteLine("Primeira forma usando Select:");
            var pessoasComSelect = usuarios
                .Select(usuario => new Pessoa { Nome = usuario.Nome })
                .ToList();

            foreach (var pessoa in pessoasComSelect)
            {
                Console.WriteLine(pessoa.Nome);
            }

            Console.WriteLine();

            Console.WriteLine("Segunda forma usando ConvertAll:");
            var pessoasComConvertAll = usuarios.ConvertAll(usuario => new Pessoa { Nome = usuario.Nome });

            foreach (var pessoa in pessoasComConvertAll)
            {
                Console.WriteLine(pessoa.Nome);
            }

            Console.WriteLine();

            Console.WriteLine("Diferença:");
            Console.WriteLine("Select pertence ao LINQ e pode ser usado com IEnumerable.");
            Console.WriteLine("ConvertAll pertence à List e transforma uma lista em outra lista.");

            Console.WriteLine();

        }
    }

    public class Usuario
    {
        public string Nome { get; set; } = "";
        public int Id { get; set; }
        public string Grupo { get; set; } = "";
    }

    public class Pessoa
    {
        public string Nome { get; set; } = "";
    }
}
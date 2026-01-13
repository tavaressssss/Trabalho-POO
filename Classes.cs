using System;

namespace Trabalho_Final
{
    // ==========================================
    // NÚCLEO DE CLASSES (Conforme Enunciado)
    // ==========================================

    // 1. CLASSE ABSTRATA (Pessoa)
    public abstract class Pessoa
    {
        public string Nome { get; set; }

        public Pessoa(string nome)
        {
            Nome = nome;
        }

        public override string ToString()
        {
            return Nome;
        }
    }

    // 2. CLASSE CLIENTE (Herda de Pessoa)
    public class Cliente : Pessoa
    {
        public string Codigo { get; set; }

        // Construtor
        public Cliente(string codigo, string nome) : base(nome)
        {
            Codigo = codigo;
        }

        // Sobrecarga (Polimorfismo) - Construtor vazio
        public Cliente() : base("Desconhecido")
        {
            Codigo = "0";
        }

        public override string ToString()
        {
            return $"{Codigo} - {Nome}";
        }
    }

    // 3. CLASSE ANIMAL
    public class Animal
    {
        public string Dono { get; set; }
        public string Nome { get; set; }
        public string Especie { get; set; }

        // Construtor
        public Animal(string dono, string nome, string especie)
        {
            Dono = dono;
            Nome = nome;
            Especie = especie;
        }

        // Override para a ComboBox mostrar apenas o nome
        public override string ToString()
        {
            return Nome;
        }
    }

    // 4. CLASSE ATENDIMENTO (Agregadora)
    public class Atendimento
    {
        public string CodCliente { get; set; }
        public string NomeCliente { get; set; }
        public DateTime DataHora { get; set; }
        public string NomeAnimal { get; set; }
        public string Servico { get; set; }
        public decimal Preco { get; set; }

        // Construtor completo
        public Atendimento(string codCli, string nomeCli, DateTime data, string animal, string servico, decimal preco)
        {
            CodCliente = codCli;
            NomeCliente = nomeCli;
            DataHora = data;
            NomeAnimal = animal;
            Servico = servico;
            Preco = preco;
        }
    }
}
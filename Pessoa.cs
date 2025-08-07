namespace AULA02
{
    public class Pessoa
    {

        public string? Nome { get; set; }
        public int? CPF { get; set; }
        public DateOnly? DataNascimento { get; set; }


        public void Apresentar()
        {
            Console.WriteLine($"Olá, meu nome é {Nome}, meu CPF é {CPF} e eu nasci em {DataNascimento}.");
        }

        public Pessoa() { }

        public Pessoa(string nome, int cpf, DateOnly dataNascimento)
        {
            Nome = nome;
            CPF = cpf;
            DataNascimento = dataNascimento;
        }
    }
}
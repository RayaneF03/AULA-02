using AULA02;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Criando um Objeto");


        Pessoa pessoa1 = new Pessoa();
        pessoa1.Nome = "João";
        pessoa1.CPF = 123456789;
        pessoa1.DataNascimento = new DateOnly(1990, 1, 1);

        pessoa1.Apresentar();


        Pessoa pessoa2 = new Pessoa("Maria", 987654321, new DateOnly(1995, 5, 15));
        pessoa2.Apresentar();

        Console.WriteLine("\n-------------------------------------");
        Console.WriteLine("Criando um Objeto Aluno Herdado de Pessoa");
        Aluno aluno1 = new Aluno();
        aluno1.Nome = "Carlos";
        aluno1.CPF = 123456789;
        aluno1.DataNascimento = new DateOnly(2000, 1, 1);
        aluno1.Curso = "Engenharia";
        aluno1.Matricula = 2021001;

        aluno1.Apresentar();

        Console.WriteLine("\n-------------------------------------");
        Console.WriteLine("Criando um Objeto Professor herdando de Pessoa");
        Professor Professor1 = new Professor();
        Professor1.Nome = "Ana";
        Professor1.Salario = 5000;
        Professor1.Especialidade = "Matemática";
        Professor1.Registro = "PROF12345";

        Professor1.Apresentar();
    }

}
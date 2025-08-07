namespace AULA02
{
    public class Professor
    {
        public string? Nome { get; set; }
        public string? Especialidade { get; set; }
        public string? Registro { get; set; }
        public double Salario { get; set; }



        public void Apresentar()
        {
            Console.WriteLine($"Olá, meu nome é {Nome}, minha especialidade é {Especialidade}, meu registro é {Registro} e meu salário é {Salario:C}.");
        }

    }
}

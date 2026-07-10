namespace AulaPratica01.AulaPraticaSemana9
{
    public class Funcionario : Pessoa
    {

        public string Cargo { get; private set; }
        public DateTime DataAdmissao { get; private set; }

        public Funcionario(
            string nome,
            int idade,
            string cargo,
            DateTime dataAdmissao)
            : base(nome, idade)
        {
            Cargo = cargo;
            DataAdmissao = dataAdmissao;
        }

        public void Trabalhar()
        {
            Console.WriteLine($"{Nome} está trabalhando como {Cargo}. Admitdo no dia {DataAdmissao}");
        }
    }
}

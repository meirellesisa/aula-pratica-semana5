namespace AulaPratica01.AulaPraticaSemana9
{
    public class Pessoa
    {
        public string Nome { get; private set; }
        public int Idade { get; private set; }


        public Pessoa(string nome, int idade)
        {
            Nome = string.IsNullOrEmpty(nome) ? "Nome não setado" : nome;

            //Idade = idade < 0 ? 0 : idade;

            if (idade < 0)
            {
                Idade = 0;
            }
            else
            {
                Idade = idade;

            }
        }
        public void Falar()
        {
            Console.WriteLine($"Olá, meu nome é {Nome} e tenho {Idade} anos.");
        }

        public void Andar()
        {
            Console.WriteLine($"{Nome} está andando.");
        }

        public void Aniversario()
        {
            Idade++;
            Console.WriteLine($"Parabéns {Nome}, você agora tem {Idade} anos.");
        }

        
    }
}

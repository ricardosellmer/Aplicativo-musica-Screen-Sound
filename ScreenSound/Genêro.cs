public class Genero
{

    public string Nome { get; }

    public Genero(string nome)
    {
        Nome = nome;
    }

    public void ExibirGenero()
    {
        Console.WriteLine($"Gênero {Nome}");
    }
}
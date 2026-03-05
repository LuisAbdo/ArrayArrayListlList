//List <Pessoa> qualquer tipo

//foi tipado depois 
using System.Runtime.InteropServices.Java;

internal class Program
{
    private static void Main(string[] args)
    {
        var lista = new List<string>();
        lista.Add("Laranja");
        //já está tipado
        List<int> lista2 = new();

        var lista3 = new List<string>()
        {
            "Brasil", "Espanha", "Portugal"};
        List<Carro> carros = new List<Carro>();
        carros.Add (new Carro("Renault", "Sandero", 2015));
    }
}

public class Carro
{
    public Carro(string marca, string modelo, int ano)
    {
        Marca = marca;
        Modelo = modelo;
        Ano = ano;
    }
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public int Ano { get; set; }
}
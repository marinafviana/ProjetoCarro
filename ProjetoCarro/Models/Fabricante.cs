namespace ProjetoCarro.Models;

public class Fabricante
{
    public int FabricanteId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    //Conexão com Carro
    public ICollection<Carro>? Carros { get; set; }
}
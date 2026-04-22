namespace ProjetoCarro.Models;

public class Carro
{
    public int CarroId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Valor { get; set; } = string.Empty;
    public string Cor { get; set; } = string.Empty;
    public string Placa { get; set; } = string.Empty;

    //Fazendo conexão com Fabricante
    public int FabricanteId { get; set; }
    public Fabricante? Fabricante { get; set; }
    //public ICollection<Fabricante>? Fabricantes { get; set; } VOLTAR ESSA LINHA E APAGAR A DE CIMA CASO DÊ ERRADO!!
}
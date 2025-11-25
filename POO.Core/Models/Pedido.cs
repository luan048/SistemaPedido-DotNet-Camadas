using POO.Console.Enums;
using POO.Core.Interfaces;

namespace POO.Console.Models;

public abstract class Pedido : IPedido
{
    private static int countId = 1;
    private int _id;
    private DateTime _dataCriacao;
    private string _clienteNome;
    private int _quantidadeItens;
    private decimal _valorTotal;
    private StatusPedidoEnums _statusPedido = StatusPedidoEnums.Criado;

    public Pedido(string clienteNome, int quantidadeItens, decimal valorTotal)
    {
        _id = countId++;
        _dataCriacao = DateTime.Now;
        _clienteNome = clienteNome;
        _quantidadeItens = quantidadeItens;
        _valorTotal = valorTotal;
    }

    public override string ToString()
    {
        return $"Número pedido: {Id}\n" +
               $"Nome Cliente: {ClienteNome}\n" +
               $"Data Criacao {DataCricao}\n" +
               $"Quantidade Itens: {QuantidadeItens}\n" +
               $"Valor total: R${ValorTotal.ToString("F2")}\n" +
               $"Status do pedido: {StatusPedido}";
    }

    public int Id => _id;
    public DateTime DataCricao => _dataCriacao;
    public string ClienteNome => _clienteNome;
    public int QuantidadeItens => _quantidadeItens;
    public decimal ValorTotal => _valorTotal;
    public StatusPedidoEnums StatusPedido => _statusPedido;

    public void AlterarStatus(StatusPedidoEnums novoStatusPedido) => _statusPedido = novoStatusPedido;
    public void AlterarValorTotal(decimal novoValor) => _valorTotal = novoValor;
    public void BuscarPedidoId(int id) => _id = id;
    public void CancelarPedido() => _statusPedido = StatusPedidoEnums.Cancelado;

    public abstract bool ValidacaoPedido();
    public abstract bool ProcessamentoPedido(bool pedidoValidado, bool pagamentoEfetuado);
    public abstract bool SepararPedido(bool processamentoPedido);
    public abstract bool EnviarPedido(bool separacaoPedido);
}

using POO.Console.Enums;
using POO.Console.Models;
using POO.Core.Interfaces.Repositories;
using POO.Core.Interfaces.Services;

namespace POO.Core.Models;

public class PedidoService<T> : IPedidoService<T> where T : Pedido
{
    private readonly IPedidoRepository<T> _pedidoRepository;

    public PedidoService(IPedidoRepository<T> pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public bool AtualizarStatusPedido(int id, StatusPedidoEnums novoStatus, out string mensagemRetorno)
    {
        var pedido = _pedidoRepository.BuscarPedidoPorId(id);
        if(pedido == null)
        {
            mensagemRetorno = "Pedido não encontrado";
            return false;
        }

        _pedidoRepository.AtualizarStatusPedido(pedido, novoStatus);
        mensagemRetorno = "Pedido atualizado";
        return true;
    }

    public bool AtualizarValorFinal(int id, decimal valorTotal, out string mensagemRetorno)
    {
        var pedido = _pedidoRepository.BuscarPedidoPorId(id);
        if(pedido == null)
        {
            mensagemRetorno = "Pedido não encontrado";
            return false;
        }

        _pedidoRepository.AtualizarValorFinal(pedido, valorTotal);
        mensagemRetorno = "Pedido atualizado";
        return true;
    }

    public T? BuscarPedidoId(int id)
    {
        return _pedidoRepository.BuscarPedidoPorId(id);
    }

    public bool CriarPedido(T pedido, out string mensagemRetorno)
    {
        if(pedido == null)
        {
            mensagemRetorno = "Pedido não pode ser nulo";
            return false;
        }

        if(string.IsNullOrWhiteSpace(pedido.ClienteNome))
        {
            mensagemRetorno = "Nome do cliente não pode ser nulo";
            return false;
        }

        if(pedido.QuantidadeItens <= 0)
        {
            mensagemRetorno = "Quantidade não pode ser menor ou igual a zero";
            return false;
        }

        if(pedido.ValorTotal <= 0)
        {
            mensagemRetorno = "Valor total não pode ser menor ou igual a zero";
            return false;
        }

        _pedidoRepository.Criar(pedido);
        mensagemRetorno = "Pedido criado com sucesso";
        return true;
    }

    public bool EnvioPedido(T pedido)
    {
        throw new NotImplementedException();
    }

    public List<T> ListarPedidos(out string mensagemRetorno)
    {
        var pedidos = _pedidoRepository.Listar();

        if(pedidos.Count == 0)
            mensagemRetorno = "Sem pedidos cadastrados";
        else
            mensagemRetorno = string.Empty;

        return pedidos;
    }

    public bool ProcessarPedido(T pedido, bool pagamentoEfetuado)
    {
        throw new NotImplementedException();
    }

    public bool SeparacaoPedido(T pedido)
    {
        throw new NotImplementedException();
    }

    public bool ValidarPedido(T pedido)
    {
        throw new NotImplementedException();
    }
}

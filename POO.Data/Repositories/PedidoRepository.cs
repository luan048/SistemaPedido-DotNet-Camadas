using POO.Console.Enums;
using POO.Console.Models;
using POO.Core.Interfaces.Repositories;
using POO.Data.Context;

namespace POO.Data.Repositories;

public class PedidoRepository<T> : IPedidoRepository<T> where T : Pedido
{
    public void AtualizarStatusPedido(T pedido, StatusPedidoEnums novoStatus)
    {
        pedido.AlterarStatus(novoStatus);
    }

    public void AtualizarValorFinal(T pedido, decimal valorTotal)
    {
        pedido.AlterarValorTotal(valorTotal);
    }

    public T? BuscarPedidoPorId(int id)
    {
        return PedidoContext.ListaPedidos
            .OfType<T>()
            .FirstOrDefault(p => p.Id == id);
    }

    public void Cancelar(int id, StatusPedidoEnums status = StatusPedidoEnums.Cancelado)
    {
        var pedido = PedidoContext.ListaPedidos.FirstOrDefault(p => p.Id == id);
        if (pedido != null)
            pedido.AlterarStatus(status);
    }

    public void Criar(T pedido)
    {
        PedidoContext.ListaPedidos.Add(pedido);
    }

    public List<T> Listar()
    {
        return PedidoContext.ListaPedidos
            .OfType<T>()
            .ToList();
    }
}

using POO.Console.Enums;
using POO.Console.Models;

namespace POO.Core.Interfaces.Repositories;

public interface IPedidoRepository<T> where T : Pedido
{
    void Criar(T pedido);
    List<T> Listar();
    T? BuscarPedidoPorId(int id);
    void AtualizarValorFinal(T pedido, decimal valorTotal);
    void AtualizarStatusPedido(T pedido, StatusPedidoEnums novoStatus);
    void Cancelar(int id, StatusPedidoEnums status = StatusPedidoEnums.Cancelado);
}

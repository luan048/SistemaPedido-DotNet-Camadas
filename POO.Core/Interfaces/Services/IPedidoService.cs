using POO.Console.Enums;
using POO.Console.Models;

namespace POO.Core.Interfaces.Services;

public interface IPedidoService<T> where T : Pedido
{
    bool CriarPedido(T pedido, out string mensagemRetorno);
    List<T> ListarPedidos(out string mensagemRetorno);
    T? BuscarPedidoId(int id);
    bool AtualizarValorFinal(int id, decimal valorTotal, out string mensagemRetorno);
    bool AtualizarStatusPedido(int id, StatusPedidoEnums novoStatus, out string mensagemRetorno);
    bool ValidarPedido(T pedido);
    bool ProcessarPedido(T pedido, bool pagamentoEfetuado);
    bool SeparacaoPedido(T pedido);
    bool EnvioPedido(T pedido);
}

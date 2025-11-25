using POO.Console.Enums;

namespace POO.Core.Interfaces;

public interface IPedido
{
    void AlterarStatus(StatusPedidoEnums novoStatusPedido);
    void AlterarValorTotal(decimal novoValor);
    void BuscarPedidoId(int id);
    void CancelarPedido();

    abstract bool ValidacaoPedido();
    abstract bool ProcessamentoPedido(bool pedidoValidado, bool pagamentoEfetuado);
    abstract bool SepararPedido(bool processamentoPedido);
    abstract bool EnviarPedido(bool separacaoPedido);
}

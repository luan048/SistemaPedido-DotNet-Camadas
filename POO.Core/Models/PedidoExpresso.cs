namespace POO.Console.Models;

public class PedidoExpresso : Pedido
{
    public PedidoExpresso(string clienteNome, int quantidadeItens, decimal valorTotal)
        : base(clienteNome, quantidadeItens, valorTotal)
    {
    }

    public override bool ValidacaoPedido()
    {
        if(QuantidadeItens > 1)
        {
            AlterarStatus(Enums.StatusPedidoEnums.AguardandoPagamento);
            return true;
        }

        return false;
    }

    public override bool ProcessamentoPedido(bool pedidoValidado, bool pagamentoEfetuado)
    {
        if(pedidoValidado == true && pagamentoEfetuado == true)
        {
            AlterarStatus(Enums.StatusPedidoEnums.Pago);
            return true;
        }

        return false;
    }

    public override bool SepararPedido(bool processamentoPedido)
    {
        return true;
    }

    public override bool EnviarPedido(bool separacaoPedido)
    {
        AlterarStatus(Enums.StatusPedidoEnums.Enviado);
        return true;
    }
}

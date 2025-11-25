namespace POO.Console.Models;

public class PedidoNormal : Pedido
{
    public PedidoNormal(string clienteNome, int quantidadeItens, decimal valorTotal)
        : base(clienteNome, quantidadeItens, valorTotal)
    {
    }

    public override bool ValidacaoPedido()
    {
        if(QuantidadeItens >= 1)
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
        if(processamentoPedido == true)
        {
            AlterarStatus(Enums.StatusPedidoEnums.EmSeparacao);
            return true;
        }

        return false;
    }

    public override bool EnviarPedido(bool separacaoPedido)
    {
        if(separacaoPedido == true)
        {
            AlterarStatus(Enums.StatusPedidoEnums.Enviado);
            return true;
        }

        return false;
    }
}

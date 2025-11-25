namespace POO.Console.Models;

public class PedidoInternacional : Pedido
{
    public PedidoInternacional(string clienteNome, int quantidadeItens, decimal valorTotal)
        : base(clienteNome, quantidadeItens, valorTotal)
    {
    }

    public override bool ValidacaoPedido()
    {
        var partesNomeComposto =  ClienteNome.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if(partesNomeComposto.Length > 2)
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

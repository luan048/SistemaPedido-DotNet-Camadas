using POO.Console.Enums;
using POO.Console.Models;
using POO.Console.Services;
using POO.Core.Helpers;
using POO.Data.Context;
using POO.Data.Repositories;

namespace POO.Console
{
    class Program
    {
        private static readonly PedidoNormalService _pedidoNormalService = new(new PedidoNormalRepository());
        private static readonly PedidoExpressoService _pedidoExpressoService = new(new PedidoExpressoRepository());
        private static readonly PedidoInternacionalService _pedidoInternacionalService = new(new PedidoInternacionalRepository());
        static void Main(string[] args)
        {
            int opcao;

            do
            {
                System.Console.Clear();
                System.Console.WriteLine("\n === Bem-vindo(a)! === ");
                System.Console.WriteLine("[1] - Criar Pedido");
                System.Console.WriteLine("[2] - Listar Pedidos");
                System.Console.WriteLine("[3] - Atualizar Valor Total do Pedido");
                System.Console.WriteLine("[4] - Cancelar Pedido");
                System.Console.WriteLine("[0] - Sair");

                System.Console.WriteLine(" ");
                System.Console.Write("Informe qual operação você deseja realizar: ");
                string entrada = System.Console.ReadLine()!;

                if (!int.TryParse(entrada, out opcao))
                {
                    System.Console.WriteLine(" ");
                    System.Console.WriteLine("Entrada inválida. Tente novamente.");
                    Thread.Sleep(1500);

                    opcao = -1;
                    continue;
                }

                switch (opcao)
                {
                    case 1:
                        System.Console.WriteLine("Tipos Pedidos");
                        System.Console.WriteLine("[1] - Pedido Normal");
                        System.Console.WriteLine("[2] - Pedido Expresso");
                        System.Console.WriteLine("[3] - Pedido Internacional");
                        int tipoPedido = InputHelper.IntegerValidation("Informe qual tipo de pedido você deseja: ");

                        if (tipoPedido == 1)
                        {
                            System.Console.WriteLine();
                            string nome = InputHelper.StringValidation("Informe o nome do cliente: ");
                            int quantidadeItens = InputHelper.IntegerValidation("Informe a quantidade de itens: ");
                            decimal valorTotal = InputHelper.DecimalValidation("Informe o valor total do pedido: ");

                            var pedido = new PedidoNormal(nome, quantidadeItens, valorTotal);
                            _pedidoNormalService.CriarPedido(pedido, out string mensagemRetorno);
                            System.Console.WriteLine(mensagemRetorno);
                            System.Console.ReadLine();
                        }
                        else if (tipoPedido == 2)
                        {
                            System.Console.WriteLine();
                            string nome = InputHelper.StringValidation("Informe o nome do cliente: ");
                            int quantidadeItens = InputHelper.IntegerValidation("Informe a quantidade de itens: ");
                            decimal valorTotal = InputHelper.DecimalValidation("Informe o valor total do pedido: ");

                            var pedido = new PedidoExpresso(nome, quantidadeItens, valorTotal);
                            _pedidoExpressoService.CriarPedido(pedido, out string mensagemRetorno);
                            System.Console.WriteLine(mensagemRetorno);
                            System.Console.ReadLine();
                        }
                        else if (tipoPedido == 3)
                        {
                            System.Console.WriteLine();
                            string nome = InputHelper.StringValidation("Informe o nome do cliente: ");
                            int quantidadeItens = InputHelper.IntegerValidation("Informe a quantidade de itens: ");
                            decimal valorTotal = InputHelper.DecimalValidation("Informe o valor total do pedido: ");

                            var pedido = new PedidoInternacional(nome, quantidadeItens, valorTotal);
                            _pedidoInternacionalService.CriarPedido(pedido, out string mensagemRetorno);
                            System.Console.WriteLine(mensagemRetorno);
                            System.Console.ReadLine();
                        }
                        else
                        {
                            System.Console.WriteLine("Tipo inválido. Tente novamente");
                            System.Console.ReadLine();
                            continue;
                        }
                        break;
                    case 2:
                        if (PedidoContext.ListaPedidos.OfType<PedidoNormal>().ToList().Count <= 0)
                        {
                            System.Console.WriteLine("Sem pedidos normais cadastrados.");
                            System.Console.ReadLine();
                        }
                        else
                        {
                            System.Console.WriteLine("=== PEDIDOS NORMAIS ===");
                            var pedidos = _pedidoNormalService.ListarPedidos(out string mensagemRetorno);
                            if (!string.IsNullOrEmpty(mensagemRetorno))
                                System.Console.WriteLine(mensagemRetorno);
                            else
                                pedidos.ForEach(pn => System.Console.WriteLine(pn));
                            System.Console.ReadLine();
                        }

                        if (PedidoContext.ListaPedidos.OfType<PedidoExpresso>().ToList().Count <= 0)
                        {
                            System.Console.WriteLine("Sem pedidos expressos cadastrados.");
                            System.Console.ReadLine();
                        }
                        else
                        {
                            System.Console.WriteLine("=== PEDIDOS EXPRESSOS ===");
                            var pedidos = _pedidoExpressoService.ListarPedidos(out string mensagemRetorno);
                            if (!string.IsNullOrEmpty(mensagemRetorno))
                                System.Console.WriteLine(mensagemRetorno);
                            else
                                pedidos.ForEach(pe => System.Console.WriteLine(pe));
                            System.Console.ReadLine();
                        }

                        if (PedidoContext.ListaPedidos.OfType<PedidoInternacional>().ToList().Count <= 0)
                        {
                            System.Console.WriteLine("Sem pedidos internacionais cadastrados.");
                            System.Console.ReadLine();
                        }
                        else
                        {
                            System.Console.WriteLine("=== PEDIDOS INTERNACIONAIS ===");
                            var pedidos = _pedidoInternacionalService.ListarPedidos(out string mensagemRetorno);
                            if (!string.IsNullOrEmpty(mensagemRetorno))
                                System.Console.WriteLine(mensagemRetorno);
                            else
                                pedidos.ForEach(pi => System.Console.WriteLine(pi));
                            System.Console.ReadLine();
                        }
                        break;
                    case 3:
                        int idPedidoAtualizar = InputHelper.IntegerValidation("Informe o ID do pedido: ");

                        if (_pedidoNormalService.BuscarPedidoId(idPedidoAtualizar) != null)
                        {
                            decimal novoValor = InputHelper.DecimalValidation("Informe o novo valor do pedido: R$");
                            _pedidoNormalService.AtualizarValorFinal(idPedidoAtualizar, novoValor, out string mensagemRetorno);
                            System.Console.WriteLine(mensagemRetorno);
                            System.Console.ReadLine();
                        }
                        else if (_pedidoExpressoService.BuscarPedidoId(idPedidoAtualizar) != null)
                        {
                            decimal novoValor = InputHelper.DecimalValidation("Informe o novo valor do pedido: R$");
                            _pedidoExpressoService.AtualizarValorFinal(idPedidoAtualizar, novoValor, out string mensagemRetorno);
                            System.Console.WriteLine(mensagemRetorno);
                            System.Console.ReadLine();
                        }
                        else if (_pedidoInternacionalService.BuscarPedidoId(idPedidoAtualizar) != null)
                        {
                            decimal novoValor = InputHelper.DecimalValidation("Informe o novo valor do pedido: R$");
                            _pedidoInternacionalService.AtualizarValorFinal(idPedidoAtualizar, novoValor, out string mensagemRetorno);
                            System.Console.WriteLine(mensagemRetorno);
                            System.Console.ReadLine();
                        }
                        else
                        {
                            System.Console.WriteLine("Pedido não cadastrado");
                            System.Console.ReadLine();
                        }
                        break;
                    case 4:
                        int idPedidoCancelar = InputHelper.IntegerValidation("Informe o ID do pedido: ");

                        if (_pedidoNormalService.BuscarPedidoId(idPedidoCancelar) != null)
                        {
                            _pedidoNormalService.AtualizarStatusPedido(idPedidoCancelar, StatusPedidoEnums.Cancelado, out string mensagemRetorno);
                            System.Console.WriteLine(mensagemRetorno);
                            System.Console.ReadLine();
                        }
                        else if (_pedidoExpressoService.BuscarPedidoId(idPedidoCancelar) != null)
                        {
                            _pedidoExpressoService.AtualizarStatusPedido(idPedidoCancelar, StatusPedidoEnums.Cancelado, out string mensagemRetorno);
                            System.Console.WriteLine(mensagemRetorno);
                            System.Console.ReadLine();
                        }
                        else if (_pedidoInternacionalService.BuscarPedidoId(idPedidoCancelar) != null)
                        {
                            _pedidoInternacionalService.AtualizarStatusPedido(idPedidoCancelar, StatusPedidoEnums.Cancelado, out string mensagemRetorno);
                            System.Console.WriteLine(mensagemRetorno);
                            System.Console.ReadLine();
                        }
                        else
                        {
                            System.Console.WriteLine("Pedido não cadastrado");
                            System.Console.ReadLine();
                        }
                        break;
                    case 0:
                        goto EncerrarPrograma;
                    default:
                        System.Console.WriteLine("Opção inválida. Tente novamente");
                        Thread.Sleep(1500);
                        break;
                }

            } while (opcao != 0);

        EncerrarPrograma:
            System.Console.Clear();
            System.Console.WriteLine("Encerrando programa...");
            Thread.Sleep(1500);
        }
    }
}

using POO.Console.Models;
using POO.Core.Interfaces.Repositories;
using POO.Core.Models;

namespace POO.Console.Services;

public class PedidoNormalService : PedidoService<PedidoNormal>
{
    public PedidoNormalService(IPedidoRepository<PedidoNormal> pedidoRepository)
        : base(pedidoRepository)
    {
    }
}

using POO.Console.Models;
using POO.Core.Interfaces.Repositories;
using POO.Core.Models;

namespace POO.Console.Services;

public class PedidoExpressoService : PedidoService<PedidoExpresso>
{
    public PedidoExpressoService(IPedidoRepository<PedidoExpresso> pedidoRepository) : base(pedidoRepository)
    {
    }
}

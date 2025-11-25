using POO.Console.Models;
using POO.Core.Interfaces.Repositories;
using POO.Core.Models;

namespace POO.Console.Services;

public class PedidoInternacionalService : PedidoService<PedidoInternacional>
{
    public PedidoInternacionalService(IPedidoRepository<PedidoInternacional> pedidoRepository) : base(pedidoRepository)
    {
    }
}

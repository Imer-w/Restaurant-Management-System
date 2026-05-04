using System.Collections.Generic;
using System.Threading.Tasks;
using FastServePOS.Models;
using FastServePOS.Repositories;

namespace FastServePOS.Services
{
    public sealed class KitchenService
    {
        private readonly OrderRepository _orderRepository = new OrderRepository();

        public Task<IList<KitchenOrderTicket>> GetTicketsAsync()
        {
            return Task.Run(() => _orderRepository.GetKitchenTickets());
        }

        public Task UpdateStatusAsync(int orderItemId, KitchenStatus status)
        {
            return Task.Run(() => _orderRepository.UpdateKitchenStatus(orderItemId, status));
        }
    }
}

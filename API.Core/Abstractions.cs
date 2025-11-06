using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Core
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<User> CreateAsync(string email, string name, CancellationToken ct = default);
    }

    public interface IEmailSender
    {
        Task SendWelcomeEmailAsync(User user, CancellationToken ct = default);
    }

    public interface IClock
    {
        DateTime Now { get; }
    }
    
    public interface IPriceFeed
    {
        event EventHandler<PriceChangedEventArgs>? PriceChanged;
    }

    public interface IPriceAlert
    {
        ValueTask NotifyAsync(string symbol, decimal price, CancellationToken ct = default);
    }

    public class PriceChangedEventArgs : EventArgs
    {
        public string Symbol { get; }
        public decimal Price { get; }

        public PriceChangedEventArgs(string symbol, decimal price)
        {
            Symbol = symbol;
            Price = price;
        }

    }
}

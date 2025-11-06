using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Core
{
    public class PriceWatcher : IDisposable
    {
        private readonly IPriceFeed _priceFeed;
        private readonly IPriceAlert _priceAlert;
        private readonly decimal _threshold;

        private bool _disposed;

        public PriceWatcher(IPriceFeed priceFeed, IPriceAlert priceAlert, decimal threshold)
        {
            _priceFeed = priceFeed;
            _priceAlert = priceAlert;
            _threshold = threshold;

            _priceFeed.PriceChanged += OnPriceChanged;
        }

        private async void OnPriceChanged(object? sender, PriceChangedEventArgs e)
        {
            try
            {
                if (e.Price >= _threshold)
                {
                    await _priceAlert.NotifyAsync(e.Symbol, e.Price);
                }
            }
            catch
            {
                // in a real project, some logs or error handling will come here
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _priceFeed.PriceChanged -= OnPriceChanged;
            _disposed = true;
        }
    }
}

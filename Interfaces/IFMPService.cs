using testowy.Model;

namespace testowy.Interfaces
{
    public interface IFMPService
    {
        Task<Stock?> FindStockByNameAsync(string name);
    }
}

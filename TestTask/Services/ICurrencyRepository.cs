using TestTask.Models;

namespace TestTask.Services;

public interface ICurrencyRepository
{
    List<Currency> GetAll();
    void UpsertApiCurrencies(IEnumerable<Currency> currencies);
    void InsertUserCurrency(Currency currency);
    void Delete(string id);
    bool HasData();
}

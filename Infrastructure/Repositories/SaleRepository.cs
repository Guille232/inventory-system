using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class SaleRepository : ISaleRepository
{
    private static readonly List<Sale> _sales = new();

    public List<Sale> GetAll()
    {
        return _sales;
    }

    public void Add(Sale sale)
    {
        _sales.Add(sale);
    }
}
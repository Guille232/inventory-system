using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductRepository _productRepository;

    public SaleService(ISaleRepository saleRepository, IProductRepository productRepository)
    {
        _saleRepository = saleRepository;
        _productRepository = productRepository;
    }

    public List<SaleDto> GetAll()
    {
        var sales = _saleRepository.GetAll();

        return sales.Select(s => new SaleDto
        {
            Id = s.Id,
            ProductId = s.ProductId,
            Quantity = s.Quantity,
            SaleDate = s.SaleDate,
            TotalAmount = s.TotalAmount,
            Profit = s.Profit
        }).ToList();
    }

    public SaleDto Create(CreateSaleDto dto)
    {
        var product = _productRepository.GetById(dto.ProductId);

        if (product is null)
            throw new Exception("Producto no encontrado.");

        if (dto.Quantity <= 0)
            throw new Exception("La cantidad debe ser mayor que cero.");

        if (product.Stock < dto.Quantity)
            throw new Exception("Stock insuficiente.");

        var totalAmount = product.SalePrice * dto.Quantity;
        var profit = (product.SalePrice - product.PurchasePrice) * dto.Quantity;

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            Quantity = dto.Quantity,
            SaleDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            Profit = profit
        };

        product.Stock -= dto.Quantity;
        product.UnitsSold += dto.Quantity;

        _saleRepository.Add(sale);
        _productRepository.Update(product);

        return new SaleDto
        {
            Id = sale.Id,
            ProductId = sale.ProductId,
            Quantity = sale.Quantity,
            SaleDate = sale.SaleDate,
            TotalAmount = sale.TotalAmount,
            Profit = sale.Profit
        };
    }
}
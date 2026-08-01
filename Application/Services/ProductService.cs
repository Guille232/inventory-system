using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public List<ProductDto> GetAll()
    {
        var products = _productRepository.GetAll();

        return products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            PurchasePrice = p.PurchasePrice,
            SalePrice = p.SalePrice,
            Stock = p.Stock,
            UnitsSold = p.UnitsSold
        }).ToList();
    }

    public ProductDto? GetById(Guid id)
    {
        var product = _productRepository.GetById(id);

        if (product is null)
            return null;

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            PurchasePrice = product.PurchasePrice,
            SalePrice = product.SalePrice,
            Stock = product.Stock,
            UnitsSold = product.UnitsSold
        };
    }

    public ProductDto Create(CreateProductDto dto)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            PurchasePrice = dto.PurchasePrice,
            SalePrice = dto.SalePrice,
            Stock = dto.Stock,
            UnitsSold = 0
        };

        _productRepository.Add(product);

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            PurchasePrice = product.PurchasePrice,
            SalePrice = product.SalePrice,
            Stock = product.Stock,
            UnitsSold = product.UnitsSold
        };
    }

    public bool Update(Guid id, UpdateProductDto dto)
    {
        var product = _productRepository.GetById(id);

        if (product is null)
            return false;

        product.Name = dto.Name;
        product.PurchasePrice = dto.PurchasePrice;
        product.SalePrice = dto.SalePrice;
        product.Stock = dto.Stock;

        _productRepository.Update(product);
        return true;
    }

    public bool Delete(Guid id)
    {
        var product = _productRepository.GetById(id);

        if (product is null)
            return false;

        _productRepository.Delete(product);
        return true;
    }
}
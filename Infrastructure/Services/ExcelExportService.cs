using Application.Interfaces;
using ClosedXML.Excel;
using Domain.Entities;

namespace Infrastructure.Services;

public class ExcelExportService : IExcelExportService
{
    private readonly IProductRepository _productRepository;

    public ExcelExportService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public byte[] ExportProductsToExcel()
    {
        var products = _productRepository.GetAll();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Products");

        worksheet.Cell(1, 1).Value = "Id";
        worksheet.Cell(1, 2).Value = "Name";
        worksheet.Cell(1, 3).Value = "Purchase Price";
        worksheet.Cell(1, 4).Value = "Sale Price";
        worksheet.Cell(1, 5).Value = "Stock";
        worksheet.Cell(1, 6).Value = "Units Sold";

        for (int i = 0; i < products.Count; i++)
        {
            var product = products[i];
            var row = i + 2;

            worksheet.Cell(row, 1).Value = product.Id.ToString();
            worksheet.Cell(row, 2).Value = product.Name;
            worksheet.Cell(row, 3).Value = product.PurchasePrice;
            worksheet.Cell(row, 4).Value = product.SalePrice;
            worksheet.Cell(row, 5).Value = product.Stock;
            worksheet.Cell(row, 6).Value = product.UnitsSold;
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IExcelExportService _excelExportService;

    public ReportsController(IExcelExportService excelExportService)
    {
        _excelExportService = excelExportService;
    }

    [HttpGet("export-excel")]
    public IActionResult ExportExcel()
    {
        var fileBytes = _excelExportService.ExportProductsToExcel();
        var fileName = $"products-report-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
        var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        return File(fileBytes, contentType, fileName);
    }
}
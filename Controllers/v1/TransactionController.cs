using doccentric.test.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace doccentric.test.Controllers.v1;

[ApiController]
[Route("api/[controller]")]
public class TransactionController(IPdfService pdfService): ControllerBase
{ 
    [HttpGet("test")]
    public IActionResult Generate()
    {
        var pdfBytes = pdfService.GenerateTestPdf();

        return File(
            pdfBytes,
            "application/pdf",
            "test-report.pdf"
        );
    }
}
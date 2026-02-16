using doccentric.test.Application.Transaction;
using doccentric.test.Common.Interfaces;
using Docentric.Documents.ObjectModel;
using Docentric.Documents.Reporting; 

namespace doccentric.test.Services;

public class PdfService(IWebHostEnvironment env) : IPdfService
{
    public byte[] GenerateTestPdf()
    { 
        var model = Bogus.TransactionFaker();

        var templatePath = Path.Combine(
            env.ContentRootPath,
            "Assets",
            "Transactions",
            "recibo_es.docx"
        );


        using var templateStream = File.OpenRead(templatePath);
        using var outputStream = new MemoryStream();

        var dg = new DocumentGenerator(model);

        var result = dg.GenerateDocument(templateStream, outputStream);
        var options = new PdfSaveOptions();
        dg.GenerateDocument(templateStream, outputStream, options);

        if (result.HasErrors)
        {
            var errors = string.Join(" | ", result.Errors.Select(e => e.Message));
            throw new Exception($"Docentric errors: {errors}");
        }
        
        return outputStream.ToArray();
    }
     
}
namespace doccentric.test.Application.Transaction.Models;

public class TransactionModel
{
    public required string Date { get; set; }
    public required string Amount { get; set; }
    public required string Origin { get; set; }
    public required string Destiny { get; set; }
    public required string Reference { get; set; }
    public required string Concept { get; set; }
} 
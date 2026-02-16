using doccentric.test.Application.Transaction.Models;

namespace doccentric.test.Application.Transaction;

public class Bogus
{
    public static TransactionModel TransactionFaker()
    {
        return new TransactionModel()
        {
            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            Amount = "C$ 25,000.00", 
            Origin = "000-123456-789",
            Destiny = "001-987654-321",
            Reference = "TRX-998877",
            Concept = "Cancelación de factura para Flor de Caña con texto adicional de valoración y ampliado UX"
        };
    }
}

using LibrarySystem.Domain.Common;

namespace LibrarySystem.Domain.Entities;

public class StockMovement
{
    private StockMovement() { }

    public StockMovement(int bookId, int quantity, string reason, DateTime nowUtc)
    {
        BookId = bookId;
        Quantity = quantity;
        Reason = reason;
        CreatedAtUtc = nowUtc;
    }

    public int Id { get; private set; }
    public int BookId { get; private set; }
    public int Quantity { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
}

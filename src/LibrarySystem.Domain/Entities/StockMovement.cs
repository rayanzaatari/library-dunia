using System;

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

    public int Id { get; set; }
    public int BookId { get; set; }
    public int Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

namespace LibrarySystem.Domain.Entities;

public class StockMovement
{
    private StockMovement() { }

   
public StockMovement(int bookId, int quantity, string reason, DateTime nowUtc)
{
    if (bookId < 1)
        throw new DomainException("StockMovement_InvalidBookId");

    if (quantity < 1)
        throw new DomainException("StockMovement_InvalidQuantity");

    if (string.IsNullOrWhiteSpace(reason))
        throw new DomainException("StockMovement_InvalidReason");

    BookId = bookId;
    Quantity = quantity;
    Reason = reason;
    CreatedAtUtc = nowUtc;
}

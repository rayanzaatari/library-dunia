using LibrarySystem.Domain.Common;
namespace LibrarySystem.Domain.Entities;

public class Book {

	public string Title { get; private set; }
	public int TotalCopies { get; private set; }
	public int AvailableCopies { get; private set; }

	public Book(string title, int totalCopies){
	AvailableCopies = totalCopies;
	TotalCopies = totalCopies;
	Title = title;
}
    public void CheckOut()
    {
        if (AvailableCopies == 0) throw new DomainException("Loan_NoCopies");
        AvailableCopies--;
    }
    public void CheckIn()
    {
        if (AvailableCopies >= TotalCopies) throw new DomainException("Loan_NothingToReturn");
        AvailableCopies++;
    }
}

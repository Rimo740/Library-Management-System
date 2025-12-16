public class Lending
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime RequestDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public string Status { get; set; } = "Requested"; // "Requested", "Approved", "Returned", "Rejected"
    public bool IsAcknowledged { get; set; } // <-- Add this
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = ""; // "Admin" or "Member"
    public ICollection<Lending> Lendings { get; set; } = new List<Lending>();
}

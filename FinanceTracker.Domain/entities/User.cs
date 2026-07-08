namespace FinanceTracker.DomainEntitites.entities
{
    public class User
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; }
        = string.Empty;
        public string PasswordHash { get; set; }
        = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Currency { get; set; } = string.Empty;
        public bool IsActive { get; set; }

    }
}

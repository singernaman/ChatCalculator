namespace ChatCalculator.Models
{
    public class User
    {
        public string UserName { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Salt { get; set; } = null!;
    }
}

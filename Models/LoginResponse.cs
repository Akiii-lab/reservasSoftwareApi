namespace pruebatecnica.Models
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public Usuario User { get; set; } = null!;
    }
}

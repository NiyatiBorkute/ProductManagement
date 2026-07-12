namespace ProductManagement.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(string username);
        string GenerateRefreshToken();
    }
}
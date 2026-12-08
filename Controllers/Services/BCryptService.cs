namespace app_bank.Controllers.Services;

public class BCryptService : IHashService
{
    public bool HashMatch(string raw, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(raw, hash);
    }

    public string HashString(string txt)
    {
        return BCrypt.Net.BCrypt.HashPassword(txt);
    }
}

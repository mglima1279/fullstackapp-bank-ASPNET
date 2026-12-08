namespace app_bank.Controllers.Services;

public interface IHashService
{
    string HashString(string txt);
    bool HashMatch(string raw, string hash);
}

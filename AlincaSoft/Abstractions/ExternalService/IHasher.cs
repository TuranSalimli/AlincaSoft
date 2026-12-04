namespace AlincaSoftApi.Abstractions;

public interface IHasher
{
    string Hash(string data);
    bool VerifyHashedData(string data, string hashedData);
}

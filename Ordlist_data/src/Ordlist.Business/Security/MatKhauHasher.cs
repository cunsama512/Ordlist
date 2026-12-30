using System.Security.Cryptography;

namespace Ordlist.Business.Security;

/// <summary>Băm mật khẩu PBKDF2-SHA256, 100.000 vòng. Hash lưu dạng hex, salt lưu dạng Base64.</summary>
public static class MatKhauHasher
{
    private const int SoVong = 100_000;
    private const int DoDaiHash = 32;
    private const int DoDaiSalt = 16;

    public static (string Hash, string Salt) TaoHash(string matKhau)
    {
        var salt = RandomNumberGenerator.GetBytes(DoDaiSalt);
        return (Convert.ToHexString(Bam(matKhau, salt)), Convert.ToBase64String(salt));
    }

    public static bool KiemTra(string matKhau, string hash, string salt)
    {
        try
        {
            return CryptographicOperations.FixedTimeEquals(
                Bam(matKhau, Convert.FromBase64String(salt)),
                Convert.FromHexString(hash));
        }
        catch (FormatException)
        {
            return false; // Dữ liệu trong CSDL hỏng thì coi như sai mật khẩu.
        }
    }

    private static byte[] Bam(string matKhau, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(matKhau, salt, SoVong, HashAlgorithmName.SHA256, DoDaiHash);
}

namespace StorePilot.Application.Common.Normalizers;

public static class ProductDataNormalizer
{
    public static string? NormalizeCode(string? code)
    {
        return string.IsNullOrWhiteSpace(code)
            ? null
            : code.Trim();
    }
}

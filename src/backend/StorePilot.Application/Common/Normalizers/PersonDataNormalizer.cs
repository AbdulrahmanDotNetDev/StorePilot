namespace StorePilot.Application.Common.Normalizers;

public static class PersonDataNormalizer
{
    public static string? NormalizePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return null;

        var normalized = new string(
            phone.Where(character =>
                !char.IsWhiteSpace(character) &&
                character is not '-' and not '(' and not ')')
            .ToArray());

        return string.IsNullOrEmpty(normalized)
            ? null
            : normalized;
    }
}

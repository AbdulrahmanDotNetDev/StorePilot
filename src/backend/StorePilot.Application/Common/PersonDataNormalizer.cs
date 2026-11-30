namespace StorePilot.Application.Common;

public static class PersonDataNormalizer
{
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return string.Empty;

        return string.Join(
            ' ',
            name.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries));
    }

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

    public static string? NormalizeOptionalText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return value.Trim();
    }
}

using System.Text.RegularExpressions;

public sealed class Email
{
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new Exception("El email es obligatorio");

        var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        if (!regex.IsMatch(value))
            throw new Exception("Formato de email inválido");

        return new Email(value);
    }
}

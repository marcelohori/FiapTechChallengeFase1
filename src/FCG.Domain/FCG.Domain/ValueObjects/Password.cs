using System;
using System.Linq;

namespace FCG.Domain.ValueObjects;

public class Password
{
    public string HashedValue { get; private set; }

    private Password(string hashedValue)
    {
        if (string.IsNullOrWhiteSpace(hashedValue))
            throw new ArgumentException("Password hash cannot be empty", nameof(hashedValue));

        HashedValue = hashedValue;
    }

    // Cria senha a partir de texto puro
    public static Password CreateFromPlain(string plainPassword)
    {
        ValidatePlainPassword(plainPassword);
        var hash = BCrypt.Net.BCrypt.HashPassword(plainPassword);
        return new Password(hash);
    }

    // Cria senha a partir de hash (usado pelo EF)
    public static Password CreateFromHash(string hashedValue)
        => new Password(hashedValue);

    // Verifica senha
    public bool Verify(string plainPassword)
        => BCrypt.Net.BCrypt.Verify(plainPassword, HashedValue);

    private static void ValidatePlainPassword(string password)
    {
        if (password.Length < 8)
            throw new ArgumentException("Password must be at least 8 characters long.");

        if (!password.Any(char.IsUpper))
            throw new ArgumentException("Password must contain at least one uppercase letter.");

        if (!password.Any(char.IsLower))
            throw new ArgumentException("Password must contain at least one lowercase letter.");

        if (!password.Any(char.IsDigit))
            throw new ArgumentException("Password must contain at least one number.");

        if (!password.Any(ch => "!@#$%^&*()-_=+[]{};:'\",.<>?/\\|`~".Contains(ch)))
            throw new ArgumentException("Password must contain at least one special character.");
    }

    public override string ToString() => HashedValue;
}

using System.Text.RegularExpressions;
namespace FCG.Domain.ValueObjects;

/// <summary>
/// Usando 'record' para obter igualdade de valor (Value Equality) de graça.
/// Isso faz o teste 'Equals_WithSameEmail_ShouldReturnTrue' passar.
/// </summary>
public record Email
{
    // Regex simples e rigorosa que exige um TLD (ex: .com)
    // Isso fará com que "invalid@domain" falhe na validação.
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Value { get; }

    // Construtor privado para forçar o uso do método 'Create'
    private Email(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Cria uma instância de Email após validar o formato.
    /// </summary>
    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email cannot be null or whitespace.", nameof(email));
        }

        
        if (!EmailRegex.IsMatch(email))
        {
            
            throw new ArgumentException("Email is not in a valid format.", nameof(email));
        }

        // O teste de unidade espera que o valor seja salvo em minúsculas
        return new Email(email.ToLowerInvariant());
    }

    // Permite conversão implícita de Email para string (ex: user.Email == "test@test.com")
    public static implicit operator string(Email email) => email.Value;
}


using System.ComponentModel.DataAnnotations;
using BarrocIntensTLS.Models;

namespace BarrocIntensTLS.Services;

internal static class CustomerValidator
{
    public static List<string> Validate(Customer customer)
    {
        var errors = new List<string>();

        ValidateField(customer.Name, "Naam / bedrijfsnaam", 150, true, errors);
        ValidateField(customer.Address, "Adres", 255, true, errors);
        ValidateField(customer.PostalCode, "Postcode", 20, false, errors);
        ValidateField(customer.City, "Plaats", 100, false, errors);
        ValidateField(customer.Email, "E-mailadres", 150, true, errors);
        ValidateField(customer.Phone, "Telefoonnummer", 30, true, errors);
        ValidateField(customer.PaymentMethod, "Betaalwijze", 50, true, errors);

        if (!string.IsNullOrWhiteSpace(customer.Email) &&
            !new EmailAddressAttribute().IsValid(customer.Email))
        {
            errors.Add("Vul een geldig e-mailadres in.");
        }

        if (!string.IsNullOrWhiteSpace(customer.Phone))
        {
            var phone = customer.Phone.Trim();
            var digitCount = phone.Count(char.IsAsciiDigit);

            var hasInvalidCharacter = phone.Any(character =>
                !char.IsAsciiDigit(character) &&
                character != ' ' &&
                character != '+' &&
                character != '-' &&
                character != '(' &&
                character != ')');

            var plusCount = phone.Count(character => character == '+');

            if (digitCount < 7 || digitCount > 15 ||
                hasInvalidCharacter || plusCount > 1 ||
                (plusCount == 1 && !phone.StartsWith('+')))
            {
                errors.Add(
                    "Vul een geldig telefoonnummer in (7 tot 15 cijfers).");
            }
        }

        return errors;
    }

    private static void ValidateField(
        string? value,
        string label,
        int maxLength,
        bool required,
        List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            if (required)
            {
                errors.Add($"{label} is verplicht.");
            }

            return;
        }

        if (value.Length > maxLength)
        {
            errors.Add(
                $"{label} mag maximaal {maxLength} tekens bevatten.");
        }
    }
}

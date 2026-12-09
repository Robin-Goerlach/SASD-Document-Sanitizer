namespace Sasd.DocumentSanitizer.Core.Detection;

public enum SensitiveDataCategory
{
    Email,
    PhoneNumber,
    Iban,
    IpAddress,
    Url,
    Date,
    Person,
    Organization,
    Address,
    Identifier,
    Custom
}

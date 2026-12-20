using System.ComponentModel.DataAnnotations;

namespace UnivManagement.Models.AcademicManagement;

/// <summary>
/// Student model class from Academic Management domain.
/// </summary>
public class Student : IValidatableObject
{
    public int StudentId { get; set; }

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [RegularExpression(@"^(1[0-9]{6}|2000000)$", ErrorMessage = "O {0} deve ser um número entre 1000000 e 2000000.")]
    [Display(Name = "Número de Aluno")]
    public required string NumStudent { get; set; }

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [StringLength(70, ErrorMessage = "O {0} não pode ter mais de {1} caracteres.")]
    [Display(Name = "Nome")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [RegularExpression("^[MF]$", ErrorMessage = "O {0} deve ser 'M' ou 'F'.")]
    [Display(Name = "Genero")]
    public required string Gender { get; set; }

    /* ---------- NACIONALIDADE (cidadania) ---------- */
    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [Range(1, int.MaxValue, ErrorMessage = "A {0} é obrigatória.")]
    [Display(Name = "Nacionalidade")]
    public int? NationalityId { get; set; }

    public Nationality? Nationality { get; set; }

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data de Nascimento")]
    public DateOnly? BirthDate { get; set; }

    /* ---------- MORADA ---------- */

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [StringLength(120, ErrorMessage = "A {0} não pode ter mais de {1} caracteres.")]
    [Display(Name = "Rua")]
    public required string Street { get; set; }

    /* APARTAMENTO — opcional*/
    [StringLength(20, ErrorMessage = "O {0} não pode ter mais de {1} caracteres.")]
    [Display(Name = "Apartamento")]
    public string? Apartment { get; set; }

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "O {0} deve ter exatamente {1} caracteres e deve estar no formato XXXX-YYY.")]
    [RegularExpression(@"^[0-9]{4}-[0-9]{3}$", ErrorMessage = "O {0} deve estar no formato XXXX-YYY.")]
    [Display(Name = "Código Postal")]
    public required string PostalCode { get; set; }

    [Required(ErrorMessage = "A {0} é obrigatória.")]
    [StringLength(60, ErrorMessage = "A {0} não pode ter mais de {1} caracteres.")]
    [Display(Name = "Cidade")]
    public required string City { get; set; }

    /* COUNTRY — país de residência */
    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [StringLength(60, ErrorMessage = "O {0} não pode ter mais de {1} caracteres.")]
    [Display(Name = "País")]
    public required string Country { get; set; }

    /* ---------- CONTACTO ---------- */

    /* NIF — obrigatório*/
    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [StringLength(9, MinimumLength = 9, ErrorMessage = "O {0} deve ter exatamente 9 dígitos.")]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "O {0} deve conter apenas dígitos.")]
    [Display(Name = "NIF")]
    public required string NIF { get; set; }

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [StringLength(100, ErrorMessage = "O {0} não pode ter mais de {1} caracteres.")]
    [EmailAddress(ErrorMessage = "O {0} não é válido.")]
    [Display(Name = "Email")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "O {0} é obrigatório.")]
    [Display(Name = "Indicativo do País")]
    public int? CountryPhoneCodeId { get; set; }

    public CountryPhoneCode? CountryPhoneCode { get; set; }

    [Required(ErrorMessage = "O {0} é obrigatório.")]
    [RegularExpression(@"^[0-9]{6,15}$", ErrorMessage = "O {0} deve conter entre 6 e 15 dígitos.")]
    [Display(Name = "Telefone")]
    public required string Telephone { get; set; }

    /* ---------- VALIDAÇÃO CUSTOM ---------- */

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(NIF))
            yield break;

        if (!IsValidNif(NIF))
        {
            yield return new ValidationResult(
                "O NIF não é válido.",
                new[] { nameof(NIF) });
        }
    }

    /// <summary>
    /// Validação NIF português: 9 dígitos + prefixo válido + dígito de controlo.
    /// </summary>
    public static bool IsValidNif(string? nif)
    {
        if (nif is null || nif.Length != 9) return false;

        if (nif[0] is not ('1' or '2' or '3' or '5' or '7' or '8' or '9')) return false;

        var sum = 0;
        for (var i = 0; i < 8; i++)
        {
            if (!char.IsAsciiDigit(nif[i])) return false;
            sum += (nif[i] - '0') * (9 - i);
        }

        if (!char.IsAsciiDigit(nif[8])) return false;

        var remainder = sum % 11;
        var expectedCheckDigit = remainder < 2 ? 0 : 11 - remainder;

        return expectedCheckDigit == nif[8] - '0';
    }
}
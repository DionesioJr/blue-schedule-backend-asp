using Agenda.Application.DTOs;
using FluentValidation;

namespace Agenda.Application.Validators;

public class ContactCreateDtoValidator : AbstractValidator<ContactCreateDto>
{
    public ContactCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .Length(2, 200).WithMessage("Nome deve ter entre 2 e 200 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email é obrigatório")
            .EmailAddress().WithMessage("Email deve ter um formato válido")
            .MaximumLength(200).WithMessage("Email deve ter no máximo 200 caracteres");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Telefone é obrigatório")
            .Matches(@"^\(\d{2}\)\s\d{4,5}-\d{4}$|^\d{10,11}$")
            .WithMessage("Telefone deve estar no formato (xx) xxxxx-xxxx ou xxxxxxxxxx")
            .MaximumLength(20).WithMessage("Telefone deve ter no máximo 20 caracteres");

        RuleFor(x => x.Photo)
            .MaximumLength(500).WithMessage("URL da foto deve ter no máximo 500 caracteres")
            .Must(BeAValidUrl).WithMessage("URL da foto deve ser válida")
            .When(x => !string.IsNullOrWhiteSpace(x.Photo));
    }

    private static bool BeAValidUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return true;
        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
}

public class ContactUpdateDtoValidator : AbstractValidator<ContactUpdateDto>
{
    public ContactUpdateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .Length(2, 200).WithMessage("Nome deve ter entre 2 e 200 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email é obrigatório")
            .EmailAddress().WithMessage("Email deve ter um formato válido")
            .MaximumLength(200).WithMessage("Email deve ter no máximo 200 caracteres");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Telefone é obrigatório")
            .Matches(@"^\(\d{2}\)\s\d{4,5}-\d{4}$|^\d{10,11}$")
            .WithMessage("Telefone deve estar no formato (xx) xxxxx-xxxx ou xxxxxxxxxx")
            .MaximumLength(20).WithMessage("Telefone deve ter no máximo 20 caracteres");

        RuleFor(x => x.Photo)
            .MaximumLength(500).WithMessage("URL da foto deve ter no máximo 500 caracteres")
            .Must(BeAValidUrl).WithMessage("URL da foto deve ser válida")
            .When(x => !string.IsNullOrWhiteSpace(x.Photo));
    }

    private static bool BeAValidUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return true;
        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
}

public class ContactSearchDtoValidator : AbstractValidator<ContactSearchDto>
{
    public ContactSearchDtoValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Página deve ser maior que zero");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Tamanho da página deve estar entre 1 e 100");

        RuleFor(x => x.OrderBy)
            .Must(BeValidOrderBy).WithMessage("Campo de ordenação inválido. Use: Name, Email, Phone, CreatedAt");
    }

    private static bool BeValidOrderBy(string orderBy)
    {
        var validFields = new[] { "Name", "Email", "Phone", "CreatedAt" };
        return validFields.Contains(orderBy, StringComparer.OrdinalIgnoreCase);
    }
}
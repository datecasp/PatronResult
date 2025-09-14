using Ardalis.Result;
using FluentValidation;

namespace PatronResult.Models.Validators;

public class DtoEjemploValidator : AbstractValidator<DtoEjemplo>
{
    public DtoEjemploValidator()
    {
        RuleFor(x => x.NombreCompleto)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(50).WithMessage("El nombre no puede superar los 100 caracteres.");

        RuleFor(x => x.Descripcion)
            .MaximumLength(200).WithMessage("La descripción no puede superar los 200 caracteres.");
    }

    public Result<DtoEjemplo> ValidaEntidad(DtoEjemplo dto)
    {
        var result = Validate(dto);
        if (result.IsValid)
        {
            return Result<DtoEjemplo>.Success(dto);
        }
        return Result<DtoEjemplo>.Error("Error al validar la entidad");
    }
}
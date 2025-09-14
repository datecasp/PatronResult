using Ardalis.Result;
using FluentValidation;

namespace PatronResult.Models.Validators;

public class EntidadEjemploValidator : AbstractValidator<EntidadEjemplo>
{
    public EntidadEjemploValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El Id es obligatorio.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(50).WithMessage("El nombre no puede superar los 50 caracteres.");

        RuleFor(x => x.Apellido)
                    .NotEmpty().WithMessage("El apellido es obligatorio.")
                    .MaximumLength(50).WithMessage("El apellido no puede superar los 50 caracteres.");

        RuleFor(x => x.Descripcion)
            .MaximumLength(200).WithMessage("La descripción no puede superar los 200 caracteres.");
    }

    public Result<EntidadEjemplo> ValidaEntidad(EntidadEjemplo entidad) 
    {
        var result = Validate(entidad);
        if (result.IsValid)
        {
            return Result<EntidadEjemplo>.Success(entidad); 
        }
        return Result<EntidadEjemplo>.Error("Error al validar la entidad");
    }
}

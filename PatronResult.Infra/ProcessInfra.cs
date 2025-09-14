using Ardalis.Result;
using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using PatronResult.Models;
using PatronResult.Services.Interfaces;
using PatronResult.Shared.Extensions;


namespace PatronResult.Infra
{
    public class ProcessInfra : IProcessInfra
    {
        private readonly ILogger<ProcessInfra> _logger;
        private readonly IValidator<EntidadEjemplo> _validator;
        private readonly IMapper _mapper;

        public ProcessInfra(ILogger<ProcessInfra> logger, IValidator<EntidadEjemplo> validator, IMapper mapper)
        {
            _logger = logger;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<Result<DtoEjemplo>> GetEntidadEjemplo(string id)
        {
            var result = id
                .StringValidator(nameof(id))
                .MapAsync(async _ => await SupuestaConsultaBBDD(id))
                .MapAsync(entidad =>
                {
                    var validation = _validator.Validate(entidad);
                    if (!validation.IsValid)
                    {
                        _logger.LogWarning("Validación fallida para la entidad con ID {Id}: {Errors}", id, validation.Errors);
                        return Result<EntidadEjemplo>.Error("Error al validar la entidad. Revisar el log.");
                    }
                    return Result<EntidadEjemplo>.Success(entidad);
                })
                .MapAsync(entidad =>
                {
                    var dto = _mapper.Map<DtoEjemplo>(entidad);
                    return dto;
                });

            return await result;
        }

        private static async Task<EntidadEjemplo> SupuestaConsultaBBDD(string id)
        {
            return await Task.FromResult(new EntidadEjemplo(id, "Juan", "", "Se lo guisa y come todo"));
        }
    }
}

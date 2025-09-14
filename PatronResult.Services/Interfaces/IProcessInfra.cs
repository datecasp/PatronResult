using Ardalis.Result;
using PatronResult.Models;

namespace PatronResult.Services.Interfaces;

public interface IProcessInfra
{
    Task<Result<DtoEjemplo>> GetEntidadEjemplo(string id);
}

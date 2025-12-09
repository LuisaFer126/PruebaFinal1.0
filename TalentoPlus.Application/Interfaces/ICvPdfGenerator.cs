using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Application.Interfaces;

public interface ICvPdfGenerator
{
    byte[] Generate(Employee employee);
}
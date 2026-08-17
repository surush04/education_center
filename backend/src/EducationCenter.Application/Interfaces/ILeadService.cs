using EducationCenter.Application.DTOs.Leads;

namespace EducationCenter.Application.Interfaces;

public interface ILeadService
{
    Task<CustomerLeadDto> CreateAsync(CreateLeadDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CustomerLeadDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CustomerLeadDto> ReplyAsync(Guid id, ReplyLeadDto dto, CancellationToken cancellationToken = default);
    Task<int> GetNewCountAsync(CancellationToken cancellationToken = default);
}

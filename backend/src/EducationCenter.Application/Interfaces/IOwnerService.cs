using EducationCenter.Application.DTOs.Centers;

namespace EducationCenter.Application.Interfaces;

public interface IOwnerService
{
    Task<IReadOnlyList<LearningCenterDto>> GetCentersAsync(CancellationToken cancellationToken = default);
    Task<LearningCenterDto> CreateCenterAsync(CreateLearningCenterDto dto, CancellationToken cancellationToken = default);
    Task<CenterAdminDto> CreateCenterAdminAsync(Guid centerId, CreateCenterAdminDto dto, CancellationToken cancellationToken = default);
    Task<CenterAdminDto> UpdateCenterAdminCredentialsAsync(Guid centerId, Guid adminId, UpdateCenterAdminCredentialsDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CenterAdminDto>> GetCenterAdminsAsync(Guid centerId, CancellationToken cancellationToken = default);
}

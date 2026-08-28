using EducationCenter.Application.DTOs.Leads;

using EducationCenter.Application.Interfaces;

using EducationCenter.Domain.Entities;

using EducationCenter.Domain.Enums;

using EducationCenter.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;



namespace EducationCenter.Infrastructure.Services;



public class LeadService(ApplicationDbContext db, ICurrentUserService currentUser) : ILeadService

{

    public async Task<CustomerLeadDto> CreateAsync(CreateLeadDto dto, CancellationToken cancellationToken = default)

    {

        if (string.IsNullOrWhiteSpace(dto.FullName))

            throw new InvalidOperationException("Name is required.");

        if (string.IsNullOrWhiteSpace(dto.Phone))

            throw new InvalidOperationException("Phone is required.");



        var centerId = await db.LearningCenters

            .Where(c => c.IsActive)

            .OrderBy(c => c.CreatedAt)

            .Select(c => c.Id)

            .FirstOrDefaultAsync(cancellationToken);



        if (centerId == Guid.Empty)

            throw new InvalidOperationException("No active learning center configured.");



        var lead = new CustomerLead

        {

            FullName = dto.FullName.Trim(),

            Phone = dto.Phone.Trim(),

            Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),

            Message = string.IsNullOrWhiteSpace(dto.Message) ? null : dto.Message.Trim(),

            Status = LeadStatus.New,

            CenterId = centerId

        };



        db.CustomerLeads.Add(lead);

        await db.SaveChangesAsync(cancellationToken);

        return Map(lead);

    }



    public async Task<IReadOnlyList<CustomerLeadDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var centerId = CenterScope.GetFilterCenterId(currentUser);
        var leadQuery = db.CustomerLeads.AsQueryable();
        if (centerId.HasValue)
            leadQuery = leadQuery.Where(l => l.CenterId == centerId.Value);

        var leads = await leadQuery
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync(cancellationToken);
        return leads.Select(Map).ToList();
    }

    public async Task<CustomerLeadDto> ReplyAsync(Guid id, ReplyLeadDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Message))
            throw new InvalidOperationException("Message is required.");

        var centerId = CenterScope.GetFilterCenterId(currentUser);
        var leadQuery = db.CustomerLeads.Where(l => l.Id == id);
        if (centerId.HasValue)
            leadQuery = leadQuery.Where(l => l.CenterId == centerId.Value);

        var lead = await leadQuery.FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("Lead not found.");



        lead.AdminMessage = dto.Message.Trim();

        lead.Status = LeadStatus.Contacted;

        lead.ContactedAt = DateTime.UtcNow;

        lead.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return Map(lead);

    }



    public async Task<int> GetNewCountAsync(CancellationToken cancellationToken = default)
    {
        var centerId = CenterScope.GetFilterCenterId(currentUser);
        var leadQuery = db.CustomerLeads.Where(l => l.Status == LeadStatus.New);
        if (centerId.HasValue)
            leadQuery = leadQuery.Where(l => l.CenterId == centerId.Value);

        return await leadQuery.CountAsync(cancellationToken);
    }



    private static CustomerLeadDto Map(CustomerLead l) => new(

        l.Id,

        l.FullName,

        l.Phone,

        l.Email,

        l.Message,

        l.Status,

        l.AdminMessage,

        l.CreatedAt,

        l.ContactedAt);

}



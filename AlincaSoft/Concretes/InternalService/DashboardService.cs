using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

// Queries run one after another: a DbContext does not allow parallel operations.
public class DashboardService(AlincaSoftDbContext context, IMapper mapper) : IDashboardService
{
    public async Task<Response<DashboardContentStatsDTO>> GetContentStatsAsync(CancellationToken cancellationToken = default)
    {
        var dto = new DashboardContentStatsDTO
        {
            Services = await context.Services.CountAsync(cancellationToken),
            Products = await context.Products.CountAsync(cancellationToken),
            Projects = await context.Projects.CountAsync(cancellationToken),
            Partners = await context.Partners.CountAsync(cancellationToken),
            Categories = await context.Categories.CountAsync(cancellationToken),
            Users = await context.Users.CountAsync(cancellationToken)
        };

        return Response<DashboardContentStatsDTO>.GetSuccessResponse(dto, "Kontent statistikası.");
    }

    public async Task<Response<DashboardMessageStatsDTO>> GetMessageStatsAsync(CancellationToken cancellationToken = default)
    {
        var messages = context.ContactUss.AsNoTracking();

        var dto = new DashboardMessageStatsDTO
        {
            TotalMessages = await messages.CountAsync(cancellationToken),
            NewMessages = await messages.CountAsync(x => x.Status == MessageStatus.New, cancellationToken),
            Applications = await messages.CountAsync(x => x.Type == MessageType.Application, cancellationToken),
            Questions = await messages.CountAsync(x => x.Type == MessageType.Question, cancellationToken)
        };

        return Response<DashboardMessageStatsDTO>.GetSuccessResponse(dto, "Mesaj statistikası.");
    }

    public async Task<Response<List<MessageGetDTO>>> GetLatestMessagesAsync(CancellationToken cancellationToken = default)
    {
        var messages = await mapper
            .ProjectTo<MessageGetDTO>(context.ContactUss.AsNoTracking().OrderByDescending(x => x.CreatedAt).Take(5))
            .ToListAsync(cancellationToken);

        return Response<List<MessageGetDTO>>.GetSuccessResponse(messages, "Son mesajlar.");
    }
}

using AlincaSoftApi.Validators;
using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class ContactUsService(AlincaSoftDbContext context, IEmailService emailService, IMapper mapper) : IContactUsService
{
    private const string ObjectName = "Mesaj";

    #region Create

    public Task<Response<NoContent>> SendQuestionAsync(QuestionPostDTO postDTO, CancellationToken cancellationToken = default) =>
        AddAsync(new ContactUs
        {
            Type = MessageType.Question,
            Name = postDTO.FullName.Trim(),
            Email = postDTO.Email.Trim(),
            PhoneNumber = ValidationRules.NormalizePhone(postDTO.PhoneNumber),
            Message = postDTO.Message.Trim()
        }, "Sualınız göndərildi.", cancellationToken);

    public Task<Response<NoContent>> SendApplicationAsync(ApplicationPostDTO postDTO, CancellationToken cancellationToken = default) =>
        AddAsync(new ContactUs
        {
            Type = MessageType.Application,
            Name = postDTO.FullName.Trim(),
            Email = postDTO.Email.Trim(),
            PhoneNumber = ValidationRules.NormalizePhone(postDTO.PhoneNumber),
            Company = string.IsNullOrWhiteSpace(postDTO.Company) ? null : postDTO.Company.Trim(),
            Services = [.. postDTO.Services],
            Budget = string.IsNullOrWhiteSpace(postDTO.Budget) ? null : postDTO.Budget.Trim(),
            Message = postDTO.Message?.Trim() ?? string.Empty
        }, "Müraciətiniz göndərildi.", cancellationToken);

    #endregion

    #region Read

    public async Task<Response<PagedResponse<MessageGetDTO>>> GetAllAsync(
        MessageType? type, MessageStatus? status, int page, int size, CancellationToken cancellationToken = default)
    {
        size = Math.Clamp(size, 1, 100);
        // The upper bound keeps (page - 1) * size from overflowing into a negative offset.
        page = Math.Clamp(page, 1, int.MaxValue / size);

        var query = context.ContactUss.AsNoTracking();
        if (type is not null)
            query = query.Where(x => x.Type == type);
        if (status is not null)
            query = query.Where(x => x.Status == status);

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await mapper.ProjectTo<MessageGetDTO>(query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * size)
                .Take(size))
            .ToListAsync(cancellationToken);

        var pagedResponse = new PagedResponse<MessageGetDTO>
        {
            Items = items,
            Meta = new PaginationMeta
            {
                Page = page,
                PageSize = size,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)size)
            }
        };

        return Response<PagedResponse<MessageGetDTO>>.GetSuccessResponse(pagedResponse, "Mesajlar uğurla əldə edildi.");
    }

    public async Task<Response<MessageGetDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var message = await FindAsync(id, cancellationToken);

        return Response<MessageGetDTO>.GetSuccessResponse(mapper.Map<MessageGetDTO>(message), "Mesaj uğurla əldə edildi.");
    }

    #endregion

    #region Update

    public async Task<Response<NoContent>> ChangeStatusAsync(
        Guid id, MessageStatus status, CancellationToken cancellationToken = default)
    {
        var message = await FindAsync(id, cancellationToken);
        message.Status = status;
        await context.SaveChangesAsync(cancellationToken);

        return Response<NoContent>.GetSuccessResponse(null, "Mesajın statusu yeniləndi.");
    }

    #endregion

    #region Delete

    public async Task<Response<NoContent>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var message = await FindAsync(id, cancellationToken);
        context.ContactUss.Remove(message);
        await context.SaveChangesAsync(cancellationToken);

        return Response<NoContent>.GetSuccessResponse(null, "Mesaj uğurla silindi.");
    }

    #endregion

    private async Task<Response<NoContent>> AddAsync(ContactUs message, string successMessage, CancellationToken cancellationToken)
    {
        context.ContactUss.Add(message);
        await context.SaveChangesAsync(cancellationToken);

        // Sent after saving, so a mail server problem never loses a message.
        await emailService.NotifyAsync(EmailBodyMaker.GetContactMailBody(message));

        return Response<NoContent>.GetSuccessResponse(null, successMessage);
    }

    private async Task<ContactUs> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await context.ContactUss.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
        ?? throw new NotFoundException(ExceptionMessages.ObjectNotFound(ObjectName));
}

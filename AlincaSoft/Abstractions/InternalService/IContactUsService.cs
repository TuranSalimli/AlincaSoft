namespace AlincaSoftApi.Abstractions;

public interface IContactUsService
{
    Task<Response<NoContent>> SendQuestionAsync(QuestionPostDTO postDTO, CancellationToken cancellationToken = default);
    Task<Response<NoContent>> SendApplicationAsync(ApplicationPostDTO postDTO, CancellationToken cancellationToken = default);

    Task<Response<PagedResponse<MessageGetDTO>>> GetAllAsync(
        MessageType? type, MessageStatus? status, int page, int size, CancellationToken cancellationToken = default);
    Task<Response<MessageGetDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Response<NoContent>> ChangeStatusAsync(Guid id, MessageStatus status, CancellationToken cancellationToken = default);
    Task<Response<NoContent>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

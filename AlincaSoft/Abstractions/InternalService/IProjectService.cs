namespace AlincaSoftApi.Abstractions;

public interface IProjectService : ICrudService<ProjectGetDTO, ProjectPostDTO, ProjectPutDTO>
{
    Task<Response<NoContent>> DeleteImageAsync(Guid imageId, CancellationToken cancellationToken = default);
}

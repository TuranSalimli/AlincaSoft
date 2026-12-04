using AutoMapper;

namespace AlincaSoftApi.Concretes.InternalService;

public class StatService(AlincaSoftDbContext context, IMapper mapper)
    : SortableCrudService<Stat, StatGetDTO, StatPostDTO, StatPutDTO>(context, mapper), IStatService
{
    protected override string ObjectName => "Statistika";
}

using Domain.Queries;
using Framework.DbContext;
using Framework.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Framework.Queries;

public class GetAllItemsQueryHandler : IQueryHandler<GetAllItemsQuery, List<ItemDto>>
{
    private readonly AppDbContext _context;

    public GetAllItemsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ItemDto>> HandleAsync(GetAllItemsQuery query)
    {
        var items = await _context.Items
            .Select(i => new ItemDto
            {
                Id = i.Id,
                Name = i.Name,
                Description = i.Description,
                CreatedDate = i.CreatedDate
            })
            .ToListAsync();

        return items;
    }
}

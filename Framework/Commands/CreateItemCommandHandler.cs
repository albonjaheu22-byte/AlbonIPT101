using Domain.Commands;
using Domain.Models;
using Framework.DbContext;

namespace Framework.Commands;

public class CreateItemCommandHandler : ICommandHandler<CreateItemCommand>
{
    private readonly AppDbContext _context;

    public CreateItemCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync(CreateItemCommand command)
    {
        var item = new Item
        {
            Name = command.Name,
            Description = command.Description,
            CreatedDate = DateTime.Now
        };

        _context.Items.Add(item);
        await _context.SaveChangesAsync();
    }
}

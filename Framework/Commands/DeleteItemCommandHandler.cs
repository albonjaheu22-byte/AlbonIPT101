using Domain.Commands;
using Framework.DbContext;

namespace Framework.Commands;

public class DeleteItemCommandHandler : ICommandHandler<DeleteItemCommand>
{
    private readonly AppDbContext _context;

    public DeleteItemCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync(DeleteItemCommand command)
    {
        var item = await _context.Items.FindAsync(command.Id);
        if (item != null)
        {
            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}

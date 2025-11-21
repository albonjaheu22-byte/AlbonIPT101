using Domain.Commands;
using Framework.DbContext;

namespace Framework.Commands;

public class UpdateItemCommandHandler : ICommandHandler<UpdateItemCommand>
{
    private readonly AppDbContext _context;

    public UpdateItemCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteAsync(UpdateItemCommand command)
    {
        var item = await _context.Items.FindAsync(command.Id);
        if (item != null)
        {
            item.Name = command.Name;
            item.Description = command.Description;
            await _context.SaveChangesAsync();
        }
    }
}

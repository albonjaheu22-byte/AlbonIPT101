using Framework.DTOs;
using System.Collections.ObjectModel;

namespace MyWPF.Stores;

public class ItemStore
{
    private readonly ObservableCollection<ItemDto> _items = new();

    public IEnumerable<ItemDto> Items => _items;

    public event Action? ItemsChanged;

    public void LoadItems(List<ItemDto> items)
    {
        _items.Clear();
        foreach (var item in items)
        {
            _items.Add(item);
        }
        ItemsChanged?.Invoke();
    }

    public void AddItem(ItemDto item)
    {
        _items.Add(item);
        ItemsChanged?.Invoke();
    }

    public void UpdateItem(ItemDto item)
    {
        var existingItem = _items.FirstOrDefault(i => i.Id == item.Id);
        if (existingItem != null)
        {
            existingItem.Name = item.Name;
            existingItem.Description = item.Description;
        }
        ItemsChanged?.Invoke();
    }

    public void RemoveItem(int id)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item != null)
        {
            _items.Remove(item);
        }
        ItemsChanged?.Invoke();
    }
}

using Domain.Commands;
using Domain.Queries;
using Framework.Commands;
using Framework.DTOs;
using Framework.Queries;
using MyWPF.Commands;
using MyWPF.Stores;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace MyWPF.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly ICommandHandler<CreateItemCommand> _createHandler;
    private readonly ICommandHandler<UpdateItemCommand> _updateHandler;
    private readonly ICommandHandler<DeleteItemCommand> _deleteHandler;
    private readonly IQueryHandler<GetAllItemsQuery, List<ItemDto>> _getAllHandler;
    private readonly ItemStore _itemStore;

    private string _name = string.Empty;
    private string _description = string.Empty;
    private ItemDto? _selectedItem;
    private bool _isEditMode;

    public MainViewModel(
        ICommandHandler<CreateItemCommand> createHandler,
        ICommandHandler<UpdateItemCommand> updateHandler,
        ICommandHandler<DeleteItemCommand> deleteHandler,
        IQueryHandler<GetAllItemsQuery, List<ItemDto>> getAllHandler,
        ItemStore itemStore)
    {
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _getAllHandler = getAllHandler;
        _itemStore = itemStore;

        AddCommand = new AsyncRelayCommand(async _ => await AddItemAsync(), _ => CanAdd());
        UpdateCommand = new AsyncRelayCommand(async _ => await UpdateItemAsync(), _ => CanUpdate());
        DeleteCommand = new AsyncRelayCommand(async _ => await DeleteItemAsync(), _ => CanDelete());
        LoadCommand = new AsyncRelayCommand(async _ => await LoadItemsAsync());
        CancelCommand = new RelayCommand(_ => CancelEdit());

        _itemStore.ItemsChanged += OnItemsChanged;
    }

    public ObservableCollection<ItemDto> Items => new(_itemStore.Items);

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public ItemDto? SelectedItem
    {
        get => _selectedItem;
        set
        {
            SetProperty(ref _selectedItem, value);
            if (value != null && !_isEditMode)
            {
                Name = value.Name;
                Description = value.Description;
                _isEditMode = true;
            }
        }
    }

    public bool IsEditMode
    {
        get => _isEditMode;
        set => SetProperty(ref _isEditMode, value);
    }

    public ICommand AddCommand { get; }
    public ICommand UpdateCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand LoadCommand { get; }
    public ICommand CancelCommand { get; }

    private async Task LoadItemsAsync()
    {
        try
        {
            var items = await _getAllHandler.HandleAsync(new GetAllItemsQuery());
            _itemStore.LoadItems(items);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading items: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task AddItemAsync()
    {
        try
        {
            var command = new CreateItemCommand
            {
                Name = Name,
                Description = Description
            };

            await _createHandler.ExecuteAsync(command);
            await LoadItemsAsync();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error adding item: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task UpdateItemAsync()
    {
        if (SelectedItem == null) return;

        try
        {
            var command = new UpdateItemCommand
            {
                Id = SelectedItem.Id,
                Name = Name,
                Description = Description
            };

            await _updateHandler.ExecuteAsync(command);
            await LoadItemsAsync();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error updating item: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task DeleteItemAsync()
    {
        if (SelectedItem == null) return;

        try
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete '{SelectedItem.Name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var command = new DeleteItemCommand { Id = SelectedItem.Id };
                await _deleteHandler.ExecuteAsync(command);
                await LoadItemsAsync();
                ClearForm();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error deleting item: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CancelEdit()
    {
        ClearForm();
    }

    private void ClearForm()
    {
        Name = string.Empty;
        Description = string.Empty;
        SelectedItem = null;
        IsEditMode = false;
    }

    private bool CanAdd()
    {
        return !string.IsNullOrWhiteSpace(Name) && !IsEditMode;
    }

    private bool CanUpdate()
    {
        return !string.IsNullOrWhiteSpace(Name) && IsEditMode && SelectedItem != null;
    }

    private bool CanDelete()
    {
        return SelectedItem != null;
    }

    private void OnItemsChanged()
    {
        OnPropertyChanged(nameof(Items));
    }
}

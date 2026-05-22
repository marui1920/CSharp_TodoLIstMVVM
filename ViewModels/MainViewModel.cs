using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Data;
using TodoDesktop.Infrastructure;
using TodoDesktop.Models;
using TodoDesktop.Services;

namespace TodoDesktop.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly TodoStorageService _storageService;
    private string _newItemText = string.Empty;
    private FilterMode _filterMode = FilterMode.All;
    private string _statsText = string.Empty;

    public MainViewModel(TodoStorageService storageService)
    {
        _storageService = storageService;

        Items = new ObservableCollection<TodoItem>(_storageService.Load());
        ItemsView = CollectionViewSource.GetDefaultView(Items);
        ItemsView.Filter = FilterPredicate;

        AddItemCommand = new RelayCommand(AddItem, CanAddItem);
        DeleteItemCommand = new RelayCommand<TodoItem>(DeleteItem);
        ClearCompletedCommand = new RelayCommand(ClearCompleted, HasCompletedItems);

        Items.CollectionChanged += Items_CollectionChanged;
        foreach (TodoItem item in Items)
        {
            item.PropertyChanged += Item_PropertyChanged;
        }

        UpdateStats();
    }

    public ObservableCollection<TodoItem> Items { get; }

    public ICollectionView ItemsView { get; }

    public RelayCommand AddItemCommand { get; }

    public RelayCommand<TodoItem> DeleteItemCommand { get; }

    public RelayCommand ClearCompletedCommand { get; }

    public string NewItemText
    {
        get => _newItemText;
        set
        {
            if (SetProperty(ref _newItemText, value))
            {
                AddItemCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string StatsText
    {
        get => _statsText;
        private set => SetProperty(ref _statsText, value);
    }

    public bool IsAllFilterSelected
    {
        get => _filterMode == FilterMode.All;
        set
        {
            if (value)
            {
                SetFilter(FilterMode.All);
            }
        }
    }

    public bool IsActiveFilterSelected
    {
        get => _filterMode == FilterMode.Active;
        set
        {
            if (value)
            {
                SetFilter(FilterMode.Active);
            }
        }
    }

    public bool IsCompletedFilterSelected
    {
        get => _filterMode == FilterMode.Completed;
        set
        {
            if (value)
            {
                SetFilter(FilterMode.Completed);
            }
        }
    }

    private bool CanAddItem() => !string.IsNullOrWhiteSpace(NewItemText);

    private void AddItem()
    {
        string title = NewItemText.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            return;
        }

        Items.Add(new TodoItem(title));
        NewItemText = string.Empty;
        SaveItems();
    }

    private void DeleteItem(TodoItem item)
    {
        Items.Remove(item);
        SaveItems();
    }

    private bool HasCompletedItems() => Items.Any(item => item.IsCompleted);

    private void ClearCompleted()
    {
        for (int index = Items.Count - 1; index >= 0; index--)
        {
            if (Items[index].IsCompleted)
            {
                Items.RemoveAt(index);
            }
        }

        SaveItems();
    }

    private bool FilterPredicate(object item)
    {
        if (item is not TodoItem todoItem)
        {
            return false;
        }

        return _filterMode switch
        {
            FilterMode.Active => !todoItem.IsCompleted,
            FilterMode.Completed => todoItem.IsCompleted,
            _ => true
        };
    }

    private void SetFilter(FilterMode filterMode)
    {
        if (_filterMode == filterMode)
        {
            return;
        }

        _filterMode = filterMode;
        ItemsView.Refresh();
        OnPropertyChanged(nameof(IsAllFilterSelected));
        OnPropertyChanged(nameof(IsActiveFilterSelected));
        OnPropertyChanged(nameof(IsCompletedFilterSelected));
    }

    private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is not null)
        {
            foreach (TodoItem item in e.NewItems)
            {
                item.PropertyChanged += Item_PropertyChanged;
            }
        }

        if (e.OldItems is not null)
        {
            foreach (TodoItem item in e.OldItems)
            {
                item.PropertyChanged -= Item_PropertyChanged;
            }
        }

        RefreshDerivedState();
    }

    private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(TodoItem.IsCompleted) or nameof(TodoItem.Title))
        {
            RefreshDerivedState();
            SaveItems();
        }
    }

    private void RefreshDerivedState()
    {
        UpdateStats();
        ItemsView.Refresh();
        ClearCompletedCommand.RaiseCanExecuteChanged();
    }

    private void UpdateStats()
    {
        int completed = Items.Count(item => item.IsCompleted);
        int active = Items.Count - completed;

        StatsText = $"{active} active / {completed} completed";
    }

    private void SaveItems()
    {
        _storageService.Save(Items);
    }
}

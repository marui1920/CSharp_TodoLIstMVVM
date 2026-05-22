using TodoDesktop.Infrastructure;

namespace TodoDesktop.Models;

public sealed class TodoItem : ObservableObject
{
    private string _title = string.Empty;
    private bool _isCompleted;

    public TodoItem()
    {
    }

    public TodoItem(string title)
    {
        _title = title;
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public bool IsCompleted
    {
        get => _isCompleted;
        set => SetProperty(ref _isCompleted, value);
    }
}

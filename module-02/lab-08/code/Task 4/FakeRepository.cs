using System.Collections.Generic;

namespace Task4;

// 2. Implement a FakeRepository using a List<T> internally
public class FakeRepository<T> : IRepository<T>
{
    private readonly List<T> _items = new();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public IReadOnlyList<T> GetAll()
    {
        // Повертаємо копію, щоб викликач не міг змінити внутрішній список.
        return _items.ToArray();
    }
}

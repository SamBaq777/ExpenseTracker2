using System;
using System.Collections.Generic;
using System.Linq;

public class DataStore<T>
{
    private readonly List<T> items = new();

    public void Add(T item)
    {
        items.Add(item);
    }

    public void Remove(T item)
    {
        items.Remove(item);
    }

    public List<T> GetAll()
    {
        return items.ToList();
    }

    public T Find(Func<T, bool> predicate)
    {
        return items.FirstOrDefault(predicate);
    }
}

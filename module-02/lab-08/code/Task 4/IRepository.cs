using System.Collections.Generic;

namespace Task4;

// 1. Define an interface IRepository<T> with Add(T item) and GetAll()  

public interface IRepository<T>
{
    void Add(T item);
    IReadOnlyList<T> GetAll();
}

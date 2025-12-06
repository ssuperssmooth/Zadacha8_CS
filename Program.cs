using System;
using System.Collections;
using System.Collections.Generic;

public class MyArrayList<T> : IEnumerable<T>
{
    private T[] elementData;
    private int size;
    public MyArrayList()
    {
        elementData = new T[0];
        size = 0;
    }
    public MyArrayList(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        size = array.Length;
        elementData = new T[size];
        Array.Copy(array, elementData, size);
    }
    public MyArrayList(int capacity)
    {
        if (capacity < 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Емкость не может быть отрицательной");

        elementData = new T[capacity];
        size = 0;
    }
    public int Count => size;
    public void Add(T item)
    {
        EnsureCapacity(size + 1);
        elementData[size] = item;
        size++;
    }
    public void AddAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        EnsureCapacity(size + array.Length);
        Array.Copy(array, 0, elementData, size, array.Length);
        size += array.Length;
    }
    public void Clear()
    {
        Array.Clear(elementData, 0, size);
        size = 0;
    }
    public bool Contains(T item)
    {
        return IndexOf(item) >= 0;
    }
    public bool ContainsAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        foreach (var item in array)
        {
            if (!Contains(item))
                return false;
        }
        return true;
    }
    public bool IsEmpty()
    {
        return size == 0;
    }
    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index >= 0)
        {
            RemoveAt(index);
            return true;
        }
        return false;
    }
    public int RemoveAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        int removedCount = 0;
        for (int i = size - 1; i >= 0; i--)
        {
            if (Array.IndexOf(array, elementData[i]) >= 0)
            {
                RemoveAt(i);
                removedCount++;
            }
        }
        return removedCount;
    }
    public int RetainAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        int retainedCount = 0;
        for (int i = size - 1; i >= 0; i--)
        {
            if (Array.IndexOf(array, elementData[i]) < 0)
            {
                RemoveAt(i);
            }
            else
            {
                retainedCount++;
            }
        }
        return retainedCount;
    }
    public int Size()
    {
        return size;
    }
    public T[] ToArray()
    {
        T[] result = new T[size];
        Array.Copy(elementData, result, size);
        return result;
    }
    public T[] ToArray(T[] array)
    {
        if (array == null)
            return ToArray();

        if (array.Length < size)
        {
            Array.Copy(elementData, array, size);
            return array;
        }
        else
        {
            Array.Copy(elementData, array, size);
            if (array.Length > size)
                array[size] = default(T);
            return array;
        }
    }
    public void Add(int index, T item)
    {
        if (index < 0 || index > size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        EnsureCapacity(size + 1);

        if (index < size)
        {
            Array.Copy(elementData, index, elementData, index + 1, size - index);
        }

        elementData[index] = item;
        size++;
    }
    public void AddAll(int index, T[] array)
    {
        if (index < 0 || index > size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        if (array.Length == 0)
            return;

        EnsureCapacity(size + array.Length);

        if (index < size)
        {
            Array.Copy(elementData, index, elementData, index + array.Length, size - index);
        }

        Array.Copy(array, 0, elementData, index, array.Length);
        size += array.Length;
    }
    public T Get(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        return elementData[index];
    }
    public T this[int index]
    {
        get => Get(index);
        set => Set(index, value);
    }
    public int IndexOf(T item)
    {
        for (int i = 0; i < size; i++)
        {
            if (Equals(elementData[i], item))
                return i;
        }
        return -1;
    }
    public int LastIndexOf(T item)
    {
        for (int i = size - 1; i >= 0; i--)
        {
            if (Equals(elementData[i], item))
                return i;
        }
        return -1;
    }
    public T RemoveAt(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        T removedItem = elementData[index];

        int numToMove = size - index - 1;
        if (numToMove > 0)
        {
            Array.Copy(elementData, index + 1, elementData, index, numToMove);
        }

        elementData[size - 1] = default(T);
        size--;

        return removedItem;
    }
    public T Set(int index, T item)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        T oldValue = elementData[index];
        elementData[index] = item;
        return oldValue;
    }
    public MyArrayList<T> SubList(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex > size)
            throw new ArgumentOutOfRangeException(nameof(fromIndex), "Начальный индекс вне допустимого диапазона");

        if (toIndex < fromIndex || toIndex > size)
            throw new ArgumentOutOfRangeException(nameof(toIndex), "Конечный индекс вне допустимого диапазона");

        int newSize = toIndex - fromIndex;
        MyArrayList<T> subList = new MyArrayList<T>(newSize);

        for (int i = fromIndex; i < toIndex; i++)
        {
            subList.Add(elementData[i]);
        }

        return subList;
    }
    private void EnsureCapacity(int minCapacity)
    {
        if (elementData.Length < minCapacity)
        {
            int newCapacity = elementData.Length == 0 ? 4 : (int)(elementData.Length * 1.5) + 1;
            if (newCapacity < minCapacity)
                newCapacity = minCapacity;

            T[] newArray = new T[newCapacity];
            Array.Copy(elementData, newArray, size);
            elementData = newArray;
        }
    }
    public int Capacity => elementData.Length;
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < size; i++)
        {
            yield return elementData[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    public void TrimExcess()
    {
        if (size < elementData.Length * 0.9)
        {
            T[] newArray = new T[size];
            Array.Copy(elementData, newArray, size);
            elementData = newArray;
        }
    }
    public void Push(T item)
    {
        EnsureCapacity(size + 1);
        elementData[size++] = item;
    }
    public T Pop()
    {
        if (size == 0)
            throw new InvalidOperationException("Список пуст");

        T item = elementData[--size];
        elementData[size] = default(T);
        return item;
    }
}
class Program
{
    static void Main()
    {
        // Создание пустого списка
        var list1 = new MyArrayList<int>();

        // Создание списка из массива
        int[] initialArray = { 1, 2, 3, 4, 5 };
        var list2 = new MyArrayList<int>(initialArray);

        // Создание списка с начальной емкостью
        var list3 = new MyArrayList<int>(10);

        // Добавление элементов
        list1.Add(10);
        list1.Add(20);
        list1.Add(30);

        // Добавление в указанную позицию
        list1.Add(1, 15);

        // Получение элемента по индексу
        int element = list1.Get(2); // 20

        // Удаление элемента
        list1.Remove(20);

        // Проверка наличия элемента
        bool contains = list1.Contains(15); // true

        // Получение размера
        int size = list1.Size(); // 3

        // Преобразование в массив
        int[] array = list1.ToArray();

        // Использование индексатора
        list1[0] = 100;
        int value = list1[1];

        // Использование foreach
        foreach (var item in list1)
        {
            Console.WriteLine(item);
        }

        // Получение подсписка
        var subList = list2.SubList(1, 4); // элементы с индексами 1, 2, 3

        // Быстрые операции с концом списка
        list1.Push(40);
        int last = list1.Pop();
    }
}
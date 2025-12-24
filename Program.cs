using System;
using System.IO;

public class MyVector<T>
{
    private T[] elementData;
    private int elementCount;
    private int capacityIncrement;

    public MyVector(int initialCapacity, int capacityIncrement)
    {
        if (initialCapacity < 0)
            throw new ArgumentException("Начальная емкость не может быть отрицательной");

        this.elementData = new T[initialCapacity];
        this.capacityIncrement = capacityIncrement;
        this.elementCount = 0;
    }

    public MyVector(int initialCapacity) : this(initialCapacity, 0) { }

    public MyVector() : this(10, 0) { }

    public MyVector(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        this.elementData = new T[a.Length];
        Array.Copy(a, 0, elementData, 0, a.Length);
        this.elementCount = a.Length;
        this.capacityIncrement = 0;
    }

    public void Add(T e)
    {
        EnsureCapacity(elementCount + 1);
        elementData[elementCount] = e;
        elementCount++;
    }

    public void AddAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        EnsureCapacity(elementCount + a.Length);
        Array.Copy(a, 0, elementData, elementCount, a.Length);
        elementCount += a.Length;
    }

    public void Clear()
    {
        for (int i = 0; i < elementCount; i++)
        {
            elementData[i] = default(T);
        }
        elementCount = 0;
    }

    public bool Contains(object o)
    {
        for (int i = 0; i < elementCount; i++)
        {
            if (object.Equals(elementData[i], o))
                return true;
        }
        return false;
    }

    public bool ContainsAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        foreach (var item in a)
        {
            if (!Contains(item))
                return false;
        }
        return true;
    }

    public bool IsEmpty()
    {
        return elementCount == 0;
    }

    public bool RemoveElement(object o)
    {
        for (int i = 0; i < elementCount; i++)
        {
            if (object.Equals(elementData[i], o))
            {
                RemoveAtInternal(i);
                return true;
            }
        }
        return false;
    }

    public void RemoveAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        foreach (var item in a)
        {
            while (RemoveElement(item)) { }
        }
    }

    public void RetainAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        int writeIndex = 0;
        for (int i = 0; i < elementCount; i++)
        {
            bool found = false;
            foreach (var item in a)
            {
                if (object.Equals(elementData[i], item))
                {
                    found = true;
                    break;
                }
            }

            if (found)
            {
                elementData[writeIndex] = elementData[i];
                writeIndex++;
            }
        }

        for (int i = writeIndex; i < elementCount; i++)
        {
            elementData[i] = default(T);
        }
        elementCount = writeIndex;
    }

    public int Size()
    {
        return elementCount;
    }

    public T[] ToArray()
    {
        T[] result = new T[elementCount];
        Array.Copy(elementData, 0, result, 0, elementCount);
        return result;
    }

    public T[] ToArray(T[] a)
    {
        if (a == null)
            return ToArray();

        if (a.Length < elementCount)
        {
            a = new T[elementCount];
        }

        Array.Copy(elementData, 0, a, 0, elementCount);

        if (a.Length > elementCount)
        {
            for (int i = elementCount; i < a.Length; i++)
            {
                a[i] = default(T);
            }
        }

        return a;
    }

    public void Add(int index, T e)
    {
        CheckIndexForAdd(index);
        EnsureCapacity(elementCount + 1);

        Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
        elementData[index] = e;
        elementCount++;
    }

    public void AddAll(int index, T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        CheckIndexForAdd(index);
        EnsureCapacity(elementCount + a.Length);

        Array.Copy(elementData, index, elementData, index + a.Length, elementCount - index);
        Array.Copy(a, 0, elementData, index, a.Length);
        elementCount += a.Length;
    }

    public T Get(int index)
    {
        CheckIndex(index);
        return elementData[index];
    }

    public int IndexOf(object o)
    {
        for (int i = 0; i < elementCount; i++)
        {
            if (object.Equals(elementData[i], o))
                return i;
        }
        return -1;
    }

    public int LastIndexOf(object o)
    {
        for (int i = elementCount - 1; i >= 0; i--)
        {
            if (object.Equals(elementData[i], o))
                return i;
        }
        return -1;
    }

    public T Remove(int index)
    {
        CheckIndex(index);
        T removed = elementData[index];
        RemoveAtInternal(index);
        return removed;
    }

    public T Set(int index, T e)
    {
        CheckIndex(index);
        T old = elementData[index];
        elementData[index] = e;
        return old;
    }

    public MyVector<T> SubList(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || toIndex > elementCount || fromIndex > toIndex)
            throw new ArgumentException($"Некорректные индексы: fromIndex={fromIndex}, toIndex={toIndex}, size={elementCount}");

        int length = toIndex - fromIndex;
        T[] subArray = new T[length];
        Array.Copy(elementData, fromIndex, subArray, 0, length);
        return new MyVector<T>(subArray);
    }

    public T FirstElement()
    {
        if (elementCount == 0)
            throw new InvalidOperationException("Вектор пуст");
        return elementData[0];
    }

    public T LastElement()
    {
        if (elementCount == 0)
            throw new InvalidOperationException("Вектор пуст");
        return elementData[elementCount - 1];
    }

    public void RemoveElementAt(int pos)
    {
        CheckIndex(pos);
        RemoveAtInternal(pos);
    }

    public void RemoveRange(int begin, int end)
    {
        if (begin < 0 || end > elementCount || begin > end)
            throw new ArgumentException($"Некорректный диапазон: begin={begin}, end={end}, size={elementCount}");

        int length = end - begin;
        if (length > 0)
        {
            Array.Copy(elementData, end, elementData, begin, elementCount - end);
            elementCount -= length;

            for (int i = elementCount; i < elementCount + length; i++)
            {
                elementData[i] = default(T);
            }
        }
    }

    private void EnsureCapacity(int minCapacity)
    {
        if (minCapacity > elementData.Length)
        {
            int newCapacity;
            if (capacityIncrement > 0)
            {
                newCapacity = elementData.Length + capacityIncrement;
            }
            else
            {
                newCapacity = elementData.Length * 2;
            }

            if (newCapacity < minCapacity)
                newCapacity = minCapacity;

            T[] newArray = new T[newCapacity];
            Array.Copy(elementData, 0, newArray, 0, elementCount);
            elementData = newArray;
        }
    }

    private void CheckIndex(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new IndexOutOfRangeException($"Индекс {index} выходит за границы вектора [0, {elementCount - 1}]");
    }

    private void CheckIndexForAdd(int index)
    {
        if (index < 0 || index > elementCount)
            throw new IndexOutOfRangeException($"Индекс {index} выходит за границы для добавления [0, {elementCount}]");
    }

    private void RemoveAtInternal(int index)
    {
        for (int i = index; i < elementCount - 1; i++)
        {
            elementData[i] = elementData[i + 1];
        }
        elementCount--;
        elementData[elementCount] = default(T);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("Чтение файла input.txt");
            MyVector<string> linesVector = ReadLinesFromFile("C:/Users/lazar/Desktop/input.txt");

            if (linesVector.IsEmpty())
            {
                Console.WriteLine("Файл input.txt пуст или не найден.");
                return;
            }

            Console.WriteLine($"Прочитано {linesVector.Size()} строк.");

            Console.WriteLine("\nИзвлечение IP-адресов из строк");
            MyVector<string> ipVector = ExtractIPAddresses(linesVector);

            Console.WriteLine($"Найдено {ipVector.Size()} корректных IP-адресов.");

            WriteIPsToFile("C:/Users/lazar/Desktop/output.txt", ipVector);
            Console.WriteLine($"\nРезультат записан в файл output.txt");

            Console.WriteLine("\nНайденные IP-адреса:");
            for (int i = 0; i < ipVector.Size(); i++)
            {
                Console.WriteLine($"  {ipVector.Get(i)}");
            }
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    static MyVector<string> ReadLinesFromFile(string filename)
    {
        MyVector<string> vector = new MyVector<string>();

        if (!File.Exists(filename))
        {
            Console.WriteLine($"Файл {filename} не найден.");
            return vector;
        }

        using (StreamReader reader = new StreamReader(filename))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                vector.Add(line);
            }
        }

        return vector;
    }

    static MyVector<string> ExtractIPAddresses(MyVector<string> linesVector)
    {
        MyVector<string> ipVector = new MyVector<string>();

        for (int i = 0; i < linesVector.Size(); i++)
        {
            string line = linesVector.Get(i);
            FindIPsInLine(line, ipVector);
        }

        return ipVector;
    }

    static void FindIPsInLine(string line, MyVector<string> ipVector)
    {
        if (string.IsNullOrEmpty(line))
            return;

        for (int i = 0; i < line.Length; i++)
        {
            if (char.IsDigit(line[i]))
            {
                int endIndex = i;
                int dotCount = 0;
                bool isValid = true;

                while (endIndex < line.Length && (char.IsDigit(line[endIndex]) || line[endIndex] == '.'))
                {
                    if (line[endIndex] == '.')
                    {
                        dotCount++;
                        if (dotCount > 3)
                        {
                            isValid = false;
                            break;
                        }
                    }
                    endIndex++;
                }

                if (isValid && dotCount == 3)
                {
                    string potentialIP = line.Substring(i, endIndex - i);

                    if (IsValidIPv4(potentialIP))
                    {
                        if (!IsOverlapping(line, i, endIndex - i))
                        {
                            ipVector.Add(potentialIP);
                        }
                    }

                    i = endIndex - 1;
                }
            }
        }
    }

    static bool IsValidIPv4(string ip)
    {
        string[] parts = ip.Split('.');

        if (parts.Length != 4)
            return false;

        foreach (string part in parts)
        {
            if (string.IsNullOrEmpty(part))
                return false;

            foreach (char c in part)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            if (!int.TryParse(part, out int number))
                return false;
            if (number < 0 || number > 255)
                return false;

            if (part.Length > 1 && part[0] == '0')
                return false;
        }

        return true;
    }

    static bool IsOverlapping(string line, int start, int length)
    {
        int end = start + length - 1;

        if (start > 0)
        {
            char before = line[start - 1];
            if (char.IsDigit(before) || before == '.')
                return true;
        }

        if (end < line.Length - 1)
        {
            char after = line[end + 1];
            if (char.IsDigit(after) || after == '.')
                return true;
        }

        return false;
    }

    static void WriteIPsToFile(string filename, MyVector<string> ipVector)
    {
        using (StreamWriter writer = new StreamWriter(filename))
        {
            for (int i = 0; i < ipVector.Size(); i++)
            {
                writer.WriteLine(ipVector.Get(i));
            }
        }
    }
}
#nullable enable

// Задача 1
// 1.1. Строка 1 — Лук, строка 2 — 2, строка 3 — Рубин дракона.
// 1.2. where T : IItem<I> требует, чтобы предмет реализовывал IItem<I>. Поэтому в Storage доступны Id типа I и Name. Если убрать ограничение, можно будет использовать nullable-типы для I.
// where I : notnull требует ненулевой тип идентификатора. При включённом nullable-анализе нарушение ограничения даёт предупреждение компилятора. Если Id ссылочного типа окажется null, вызов Id.Equals(id) упадёт.
// 1.3. Storage<string, int> не скомпилируется, потому что string не реализует IItem<int>.

// Задача 2
// 2.1. where T : GameEffect, new()
// GameEffect даёт доступ к Apply() и Description, а new() требует публичный конструктор без параметров.
// 2.2. new T()
// 2.3. В исходном коде ничего не выведется: уже при объявлении EffectApplier<DamageEffect> возникнет ошибка, потому что у DamageEffect есть только конструктор с параметром. Добавляем DamageEffect() : this(0).
// После исправления остальных ошибок строка 1 выведет «Нанесён урон: 0».
// 2.4. С HealEffect та же ошибка конструктора. После добавления HealEffect() : this(0) и удаления строки 3 строка 2 выведет 2.
// 2.5. Строка 3 не скомпилируется: GameEffect абстрактный, а new() требует тип, экземпляр которого можно создать.

using System;
using System.Collections.Generic;

public abstract class GameEffect
{
    public abstract string Description { get; }
    public abstract void Apply();
}

public class DamageEffect : GameEffect
{
    public int Amount { get; }
    public override string Description => $"Урон {Amount}";

    public DamageEffect() : this(0) { }

    public DamageEffect(int amount)
    {
        Amount = amount;
    }

    public override void Apply()
    {
        Console.WriteLine($"Нанесён урон: {Amount}");
    }
}

public class HealEffect : GameEffect
{
    public int Amount { get; }
    public override string Description => $"Лечение {Amount}";

    public HealEffect() : this(0) { }

    public HealEffect(int amount)
    {
        Amount = amount;
    }

    public override void Apply()
    {
        Console.WriteLine($"Восстановлено: {Amount}");
    }
}

public class EffectApplier<T> where T : GameEffect, new()
{
    private readonly List<T> _effects = new List<T>();

    public T CreateAndAdd()
    {
        T effect = new T();
        _effects.Add(effect);
        return effect;
    }

    public void ApplyAll()
    {
        foreach (T effect in _effects)
            effect.Apply();
    }

    public List<string> GetDescriptions()
    {
        List<string> descriptions = new List<string>();
        foreach (T effect in _effects)
            descriptions.Add(effect.Description);

        return descriptions;
    }
}

public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList() : this(4) { }

    public MyList(int cap)
    {
        if (cap < 0)
            throw new ArgumentOutOfRangeException(nameof(cap));

        _buffer = new T[cap];
        _capacity = cap;
    }

    public int Size => _size;

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < _size)
                throw new ArgumentOutOfRangeException(nameof(value));

            if (value == _capacity)
                return;

            T[] newBuffer = new T[value];
            Array.Copy(_buffer, newBuffer, _size);
            _buffer = newBuffer;
            _capacity = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
            Capacity = _capacity == 0 ? 4 : checked(_capacity * 2);

        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        CheckIndex(idx);

        for (int i = idx; i < _size - 1; i++)
            _buffer[i] = _buffer[i + 1];

        _size--;
        _buffer[_size] = default!;
    }

    public T this[int idx]
    {
        get
        {
            CheckIndex(idx);
            return _buffer[idx];
        }
        set
        {
            CheckIndex(idx);
            _buffer[idx] = value;
        }
    }

    private void CheckIndex(int idx)
    {
        if (idx < 0 || idx >= _size)
            throw new ArgumentOutOfRangeException(nameof(idx));
    }
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Задача 2");
        var damageApplier = new EffectApplier<DamageEffect>();
        damageApplier.CreateAndAdd();
        damageApplier.ApplyAll();

        var healApplier = new EffectApplier<HealEffect>();
        healApplier.CreateAndAdd();
        healApplier.CreateAndAdd();
        Console.WriteLine(healApplier.GetDescriptions().Count);

        Console.WriteLine("Задача 3");
        var numbers = new MyList<int>(2);
        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);
        numbers.Erase(1);
        Console.WriteLine($"Элементы: {numbers[0]}, {numbers[1]}");
        Console.WriteLine($"Size = {numbers.Size}, Capacity = {numbers.Capacity}");
    }
}

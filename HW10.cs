/*4
using System;
public class GameTimer
{
    private int seconds;

    public event Action? TimeUp;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }

    public void Tick()
    {
        if (seconds<= 0) return;

        seconds--;
        Console.WriteLine($"Осталось сек: {seconds}");

        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }
}

class Program
{
    static void Main()
    {
        GameTimer timer = new GameTimer(3);

        timer.TimeUp += () => Console.WriteLine("Время вышло!");

        timer.Tick();
        timer.Tick();
        timer.Tick(); 
    }
}
*/
/*5
using System;

public class Weapon
{
    public Func<int, int>? DamageModifier;

    public int Attack(int baseDamage)
    {
        
        return DamageModifier != null ? DamageModifier(baseDamage) : baseDamage;

    }
}

class Program
{
    static void Main()
    {
        Weapon sword = new Weapon();
        sword.DamageModifier = dmg => dmg * 2;
        Console.WriteLine($"Урон (x2): {sword.Attack(10)}");

        sword.DamageModifier = dmg => dmg + 5;
        Console.WriteLine($"Урон (+5): {sword.Attack(10)}"); 
    }
}
*/
/*6
using System;

public class Monster
{
    public string Name;
    public int HP;

    public event Action<string>? Died;

    public Monster(string name, int hp)
    {
        Name = name;
        HP = hp;
    }

    public void TakeDamage(int damage)
    {
        if (HP <= 0) return;

        HP -= damage;
        if (HP < 0) HP = 0;

        Console.WriteLine($"{Name} получил {damage} урона. Осталось HP: {HP}");

        if (HP == 0)
        {
            Died?.Invoke(Name);
        }
    }
}

class Program
{
    static void Main()
    {
        Monster goblin = new Monster("Гоблин", 30);

        goblin.Died += name => Console.WriteLine($"[Лог] Монстр {name} убит");
        goblin.Died += name => Console.WriteLine($"[Опыт] +50 за {name}");

        goblin.TakeDamage(15); // hp станет 15 (жив)
        goblin.TakeDamage(20); // hp станет 0
        goblin.TakeDamage(10); // события больше не сработают
    }
}
*/
//7
using System;
using System.Collections.Generic;

class Program
{
    static List<int> Filter(List <int> numbers, Predicate<int> condition)
    {
        List<int> result = new List<int>();

        foreach (int number in numbers)
        {
            if (condition(number))
            {
                result.Add(number);
            }
        }

        return result;
    }
    static void Main()
    {
        List<int> numbers = new List<int> { 1,2,3, 4,5, 6, 7, 8,9, 10 };

        //четные
        List<int> evenNumbers = Filter(numbers, n => n % 2 == 0);
        Console.WriteLine("Чётные числа: " + string.Join(", ", evenNumbers));

        //больше 5
        List<int> greaterThanFive = Filter(numbers, n => n > 5);
        Console.WriteLine("Числа больше 5: " + string.Join(", ", greaterThanFive));
    }
}

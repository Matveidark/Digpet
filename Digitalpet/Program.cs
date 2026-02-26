
using System;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Collections.Generic;
using System.IO;
public class Pet
{ 
    public string Name { get; set; }
    public int Hunger { get; set; }
    public int Energy { get; set; }
    public int Happiness { get; set; }
    public List<string> LastActions { get; set; } = new List<string>();

    public Pet() { }
    public Pet(string name)
    {
        Name = name;
        Hunger = 50;
        Energy = 50;
        Happiness = 50;
        LastActions = new List<string>();
    }
    private void AddAction(string action)
    {
        LastActions.Add(action);
        if (LastActions.Count > 3)
            LastActions.RemoveAt(0);
    }
    private bool ThreeSameActInROw()
    {
        if (LastActions.Count < 3) return false;
        return LastActions[0] == LastActions[1] && LastActions[1] == LastActions[2];
    }
    public void Feed()
    {
        if (Hunger >= 90)
        {
            Console.WriteLine($"{Name} сыт и ворочит нос");
            AddAction("Feed");
            return;
        }
        if (ThreeSameActInROw() && LastActions[0] == "Feed")
        {
            Console.WriteLine($"{Name} обижается : 'Зачем вы меня опять кормите? (Грустный смайлик) Я же не свинка... Вы расстроили меня ( счастье понизилось на 10)' ");
            Happiness = Math.Max(0, Happiness - 10);
        }
        Hunger = Math.Min(100, Hunger + 20);
        Energy = Math.Max(0, Energy - 5);
        Happiness = Math.Min(100, Happiness + 5);
        Console.WriteLine($"{Name} потрапезничал(а) и довольный(ая) легла спать.");
        AddAction("Feed");

    }
    public void Play()
    {
        if (Energy < 20)
        {
            Console.WriteLine($"{Name} слишком устал(а) и не хочет играть");
            AddAction("Play");
            return;
        }
        if (ThreeSameActInROw() && LastActions[0] == "Play")
        {
            Console.WriteLine($"{Name} зевает : 'Достало одно и то же!' (Счастье упало на 10)");
            Happiness = Math.Max(0, Happiness - 10);
        }
        Energy = Math.Max(0, Energy - 15);
        Hunger = Math.Max(0, Hunger - 15);
        Happiness = Math.Min(100, Happiness + 15);
        Console.WriteLine($"{Name} весело играет и радуется");
        AddAction("Play");
    }
    public void Sleep()
    {
        if (Energy >= 80)
        {
            Console.WriteLine($"{Name} не хочет спать! Он(а) полон(на) энергии!");
            AddAction("Sleep");
            return;
        }
        if (ThreeSameActInROw() && LastActions[0] == "Sleep")
        {
            Console.WriteLine($"{Name} ворчит : 'Хватит меня укладывать! Я не младенец!' (Счастье упало на 10)");
            Happiness = Math.Max(0, Happiness - 10);
        }
        Energy = Math.Min(100, Energy + 30);
        Hunger = Math.Max(0, Hunger - 5);
        Happiness = Math.Min(100, Happiness + 5);
        Console.WriteLine($"{Name} сладко спит");
        AddAction("Sleep");
    }
    public void Save(string filePath)
    {
        string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true});
        File.WriteAllText(filePath, json);    
    }
    public static Pet Load(string filePath)
    {
        if (!File.Exists(filePath))
            return null;
        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<Pet>(json);

    }

}

class Program
{
    static void Main(string[] args)
    {
        const string filePath = "Pet.json";
        Pet pet = Pet.Load(filePath);
        if (pet == null)
        {
            Console.WriteLine("Привет, у тебя еще нет питомца. Давай создадим!");
            Console.Write("Как назовем питомца?");
            string name = Console.ReadLine();
            pet = new Pet(name);
            Console.WriteLine($"Питомец {name} появился! Заботься о нем");
        }
        else
        {
            Console.WriteLine($"Рад видеть тебя в добром здравии! {pet.Name} ждал тебя.");
        }
        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\nЧто делаем? ");
            Console.WriteLine("1 - Покормить");
            Console.WriteLine("2 - Поиграть");
            Console.WriteLine("3 - Уложить спать");
            Console.WriteLine("4 - Посмотреть состояние");
            Console.WriteLine("5 - Выйти");
            Console.Write("Выберим действие (1-5) : ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    pet.Feed();
                    pet.Save(filePath);
                    break;
                case "2":
                    pet.Play();
                    pet.Save(filePath);
                    break;
                case "3":
                    pet.Sleep();
                    pet.Save(filePath);
                    break;
                case "4":
                    ShowStatus(pet);
                    pet.Save(filePath);
                    break;
                case "5":
                    exit = true;
                    pet.Save(filePath);
                    Console.WriteLine($"Пока! Твой(ая) любимый {pet.Name} будет ждать тебя");
                    break;
                default:
                    Console.WriteLine("Мой дорогой друг, ты ошибся и сбился с истинного пути, попробуй еще раз и тогда приходи сюда");
                    break;
            }
        }
    }
    static void ShowStatus(Pet pet)
    {
        Console.WriteLine($"\nИмя: {pet.Name}");
        Console.WriteLine($"Сытость: {pet.Hunger}");
        Console.WriteLine($"Энергия {pet.Energy}");
        Console.WriteLine($"Счастье {pet.Happiness}");
        Console.WriteLine($"Последние действия : " + string.Join(",", pet.LastActions));
        if (pet.Happiness < 20)
            Console.WriteLine($"{pet.Name} грустит... Погладь его!");
        else if (pet.Happiness > 80)
            Console.WriteLine($"{pet.Name} очень счастлив(а)");
        if (pet.Hunger < 20)
            Console.WriteLine($"{pet.Name} сильно голоден!");
        else if (pet.Hunger > 80)
            Console.WriteLine($"{pet.Name} Сыт и доволен");
        if (pet.Energy < 20)
            Console.WriteLine($"{pet.Name} спит на ходу");
        else if (pet.Energy > 80)
            Console.WriteLine($"{pet.Name} полон энергии!");
    }
}
using System;

Food[] foods =
{
    new Food("Trawa (głód -20, energia +5)", 20, 5),
    new Food("Marchewka (głód -25, energia +5)", 25, 5),
    new Food("Arbuz (głód -30, energia +10)", 30, 10)
};

Toy[] toys =
{
    new Toy("Piłka (zabawa +20, energia -10, głód +5)", 20, 10),
    new Toy("Błoto (zabawa +15, energia -5, głód +5)", 15, 5),
    new Toy("Patyk (zabawa +10, energia -5, głód +5)", 10, 5)
};

Console.WriteLine("CapyGotchi");
Console.WriteLine("Jak chcesz nazwać swoją kapibarę?");
Console.Write("Imię: ");
string? petName = Console.ReadLine();

if (petName == null || petName == "")
{
    petName = "Kapibara";
}

Pet pet = new Pet(petName);

while (pet.Alive)
{
    ShowMenu();
    Console.Write("Wybierz akcję: ");
    string? choice = Console.ReadLine();
    bool exitGame = false;
    bool timeShouldPass = false;

    switch (choice)
    {
        case "1":
            pet.ShowStatus();
            break;
        case "2":
            Food food = ChooseFood(foods);
            pet.Eat(food);
            Console.WriteLine("Kapibara zjadła: " + food.Name);
            timeShouldPass = true;
            break;
        case "3":
            Toy toy = ChooseToy(toys);
            pet.Play(toy);
            Console.WriteLine("Kapibara pobawiła się: " + toy.Name);
            timeShouldPass = true;
            break;
        case "4":
            pet.Rest();
            Console.WriteLine("Kapibara odpoczywa.");
            timeShouldPass = true;
            break;
        case "5":
            Console.WriteLine("Koniec programu.");
            exitGame = true;
            break;
        default:
            Console.WriteLine("Nie ma takiej opcji.");
            break;
    }

    if (exitGame)
    {
        break;
    }

    if (timeShouldPass)
    {
        pet.PassTime();
        pet.CheckAlive();
    }
}

if (!pet.Alive)
{
    Console.WriteLine();
    Console.WriteLine("Koniec gry. Kapibara umarła.");
    pet.ShowStatus();
}

static void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("MENU");
    Console.WriteLine("1 - Pokaż status");
    Console.WriteLine("2 - Nakarm kapibarę");
    Console.WriteLine("3 - Pobaw się");
    Console.WriteLine("4 - Odpoczynek");
    Console.WriteLine("5 - Wyjście");
}

static Food ChooseFood(Food[] foods)
{
    Console.WriteLine();
    Console.WriteLine("Wybierz jedzenie:");

    for (int i = 0; i < foods.Length; i++)
    {
        Console.WriteLine((i + 1) + " - " + foods[i].Name);
    }

    Console.Write("Twój wybór: ");
    string? choice = Console.ReadLine();

    int number;

    if (int.TryParse(choice, out number))
    {
        if (number >= 1 && number <= foods.Length)
        {
            return foods[number - 1];
        }
    }

    Console.WriteLine("Nie ma takiej opcji. Wybrano pierwsze jedzenie.");
    return foods[0];
}

static Toy ChooseToy(Toy[] toys)
{
    Console.WriteLine();
    Console.WriteLine("Wybierz zabawkę:");

    for (int i = 0; i < toys.Length; i++)
    {
        Console.WriteLine((i + 1) + " - " + toys[i].Name);
    }

    Console.Write("Twój wybór: ");
    string? choice = Console.ReadLine();

    int number;

    if (int.TryParse(choice, out number))
    {
        if (number >= 1 && number <= toys.Length)
        {
            return toys[number - 1];
        }
    }

    Console.WriteLine("Nie ma takiej opcji. Wybrano pierwszą zabawkę.");
    return toys[0];
}

class Status
{
    public int Hunger;
    public int Fun;
    public int Energy;

    public Status(int hunger, int fun, int energy)
    {
        Hunger = hunger;
        Fun = fun;
        Energy = energy;
        Clamp();
    }

    public void Clamp()
    {
        Hunger = Math.Max(0, Math.Min(100, Hunger));
        Fun = Math.Max(0, Math.Min(100, Fun));
        Energy = Math.Max(0, Math.Min(100, Energy));
    }
}

class Food
{
    public string Name;
    public int HungerReduction;
    public int EnergyBoost;

    public Food(string name, int hungerReduction, int energyBoost)
    {
        Name = name;
        HungerReduction = hungerReduction;
        EnergyBoost = energyBoost;
    }
}

class Toy
{
    public string Name;
    public int FunValue;
    public int EnergyCost;

    public Toy(string name, int funValue, int energyCost)
    {
        Name = name;
        FunValue = funValue;
        EnergyCost = energyCost;
    }
}

class Pet
{
    public string Name;
    public Status Status;
    public bool Alive;

    public Pet(string name)
    {
        Name = name;
        Status = new Status(40, 60, 70);
        Alive = true;
    }

    public void Eat(Food food)
    {
        Status.Hunger -= food.HungerReduction;
        Status.Energy += food.EnergyBoost;
        Status.Clamp();
    }

    public void Play(Toy toy)
    {
        Status.Fun += toy.FunValue;
        Status.Energy -= toy.EnergyCost;
        Status.Hunger += 5;
        Status.Clamp();
    }

    public void Rest()
    {
        Status.Energy += 20;
        Status.Hunger += 10;
        Status.Fun -= 5;
        Status.Clamp();
    }

    public void PassTime()
    {
        Status.Hunger += 5;
        Status.Fun -= 5;
        Status.Energy -= 5;
        Status.Clamp();
    }

    public void ShowStatus()
    {
        Console.WriteLine();
        Console.WriteLine("Status: " + Name);
        Console.WriteLine("Głód: " + Status.Hunger);
        Console.WriteLine("Zabawa: " + Status.Fun);
        Console.WriteLine("Energia: " + Status.Energy);
    }

    public void CheckAlive()
    {
        if (Status.Hunger >= 100 || Status.Energy <= 0)
        {
            Alive = false;
        }
    }
}

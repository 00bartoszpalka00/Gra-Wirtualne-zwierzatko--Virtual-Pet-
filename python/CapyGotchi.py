class Status:
    def __init__(self, hunger, fun, energy):
        self.hunger = hunger
        self.fun = fun
        self.energy = energy
        self.clamp()

    def clamp(self):
        self.hunger = max(0, min(100, self.hunger))
        self.fun = max(0, min(100, self.fun))
        self.energy = max(0, min(100, self.energy))


class Food:
    def __init__(self, name, hungerReduction, energyBoost):
        self.name = name
        self.hungerReduction = hungerReduction
        self.energyBoost = energyBoost


class Toy:
    def __init__(self, name, funValue, energyCost):
        self.name = name
        self.funValue = funValue
        self.energyCost = energyCost


class Pet:
    def __init__(self, name):
        self.name = name
        self.status = Status(40, 60, 70)
        self.alive = True

    def eat(self, food):
        self.status.hunger -= food.hungerReduction
        self.status.energy += food.energyBoost
        self.status.clamp()

    def play(self, toy):
        self.status.fun += toy.funValue
        self.status.energy -= toy.energyCost
        self.status.hunger += 5
        self.status.clamp()

    def rest(self):
        self.status.energy += 20
        self.status.hunger += 10
        self.status.fun -= 5
        self.status.clamp()

    def passTime(self):
        self.status.hunger += 5
        self.status.fun -= 5
        self.status.energy -= 5
        self.status.clamp()

    def showStatus(self):
        print()
        print("Status:", self.name)
        print("Głód:", self.status.hunger)
        print("Zabawa:", self.status.fun)
        print("Energia:", self.status.energy)

    def checkAlive(self):
        if self.status.hunger >= 100 or self.status.energy <= 0:
            self.alive = False


def chooseFood(foods):
    print()
    print("Wybierz jedzenie:")
    for i in range(len(foods)):
        print(str(i + 1) + " - " + foods[i].name)

    choice = input("Twój wybór: ")

    if choice.isdigit():
        number = int(choice)

        if number >= 1 and number <= len(foods):
            return foods[number - 1]

    print("Nie ma takiej opcji. Wybrano pierwsze jedzenie.")
    return foods[0]


def chooseToy(toys):
    print()
    print("Wybierz zabawkę:")
    for i in range(len(toys)):
        print(str(i + 1) + " - " + toys[i].name)

    choice = input("Twój wybór: ")

    if choice.isdigit():
        number = int(choice)

        if number >= 1 and number <= len(toys):
            return toys[number - 1]

    print("Nie ma takiej opcji. Wybrano pierwszą zabawkę.")
    return toys[0]


def showMenu():
    print()
    print("MENU")
    print("1 - Pokaż status")
    print("2 - Nakarm kapibarę")
    print("3 - Pobaw się")
    print("4 - Odpoczynek")
    print("5 - Wyjście")


def main():
    foods = [
        Food("Trawa (głód -20, energia +5)", 20, 5),
        Food("Marchewka (głód -25, energia +5)", 25, 5),
        Food("Arbuz (głód -30, energia +10)", 30, 10)
    ]

    toys = [
        Toy("Piłka (zabawa +20, energia -10, głód +5)", 20, 10),
        Toy("Błoto (zabawa +15, energia -5, głód +5)", 15, 5),
        Toy("Patyk (zabawa +10, energia -5, głód +5)", 10, 5)
    ]

    print("CapyGotchi")
    print("Jak chcesz nazwać swoją kapibarę?")
    petName = input("Imię: ")

    if petName == "":
        petName = "Kapibara"

    pet = Pet(petName)

    while pet.alive:
        showMenu()
        choice = input("Wybierz akcję: ")
        exitGame = False
        timeShouldPass = False

        if choice == "1":
            pet.showStatus()
        elif choice == "2":
            food = chooseFood(foods)
            pet.eat(food)
            print("Kapibara zjadła:", food.name)
            timeShouldPass = True
        elif choice == "3":
            toy = chooseToy(toys)
            pet.play(toy)
            print("Kapibara pobawiła się:", toy.name)
            timeShouldPass = True
        elif choice == "4":
            pet.rest()
            print("Kapibara odpoczywa.")
            timeShouldPass = True
        elif choice == "5":
            print("Koniec programu.")
            exitGame = True
        else:
            print("Nie ma takiej opcji.")

        if exitGame:
            break

        if timeShouldPass:
            pet.passTime()
            pet.checkAlive()

    if not pet.alive:
        print()
        print("Koniec gry. Kapibara umarła.")
        pet.showStatus()


if __name__ == "__main__":
    main()
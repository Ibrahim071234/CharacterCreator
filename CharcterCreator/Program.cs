using System.Text.Json.Serialization;

Console.WriteLine("=== Create your character ===");

Console.Write("What is your character's name? ");
string name = (Console.ReadLine() ?? "").Trim();

Console.Write($"What class do you want to play {name}? ");
string characterClass = (Console.ReadLine() ?? "").Trim();

Console.Write($"What starting weapon do you want {name}? ");
string weapon = (Console.ReadLine() ?? "").Trim();

int startingGold = 50;
const int potionPrice = 10;



int startingWeaponCost = 20;
Console.WriteLine($"Do you want to sell your starting Weapon to the shady Nugget for 20 Gold {name}? Yes or No");
string sellWeapon = (Console.ReadLine() ?? "").Trim().ToLower();
if (sellWeapon == "yes")
{
   startingGold += startingWeaponCost;
    weapon = "No Weapon";
}

int potionCount;
while (true)
{

   
    Console.Write($"How many health potions do you want to buy {name}? (0-{startingGold / potionPrice}): ");



    

    if (!int.TryParse(Console.ReadLine(), out potionCount) || potionCount < 0 || potionCount > startingGold / potionPrice)
    {
        Console.WriteLine($"No {name} you nugget, you don´t have enough gold");
        continue;
    }


    break;
}

int remainingGold = startingGold  - potionCount * potionPrice;

Console.WriteLine();
Console.WriteLine("* === Character Card === *");
Console.WriteLine($"*Name: {name} *");
Console.WriteLine($"*Class: {characterClass}*");
Console.WriteLine($"*Weapon: {weapon} *");
Console.WriteLine($"*Health Potions: {potionCount} *");
Console.WriteLine($"*Gold Remaining: {remainingGold}g*");

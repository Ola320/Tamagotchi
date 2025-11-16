using Tamagotch.Controllers;
using Tamagotch.Views;

class Program
{
    static void Main()
    {
        PetView.Welcome();
        var pet = PetController.SelectPet();
        PetController.RunGame(pet);

    }
}

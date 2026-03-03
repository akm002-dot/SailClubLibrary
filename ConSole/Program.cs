// See https://aka.ms/new-console-template for more information

using SailClubLibrary.Models;
using SailClubLibrary.Services;

Boat boat1 = new Boat(1, BoatType.TERA, "model1", "22222", "engineInfo", 123, 423, 124, "1990");
BoatRepository boatRepo = new BoatRepository();
boatRepo.AddBoat(boat1);
Boat boat2 = new Boat(2, BoatType.EUROPAJOLLE, "model2", "22222", "engineinfo2", 124, 312, 132, "1999");
boatRepo.UpdateBoat(boat2);
Console.WriteLine(boat1);
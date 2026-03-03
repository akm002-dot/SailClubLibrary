using SailClubLibrary.Exceptions;
using SailClubLibrary.Models;
using SailClubLibrary.Services;

namespace TestProject
{
    [TestClass]
    public sealed class BoatRepoTests
    {
        [TestMethod]
        public void BoatAddedTest()
        {
            Boat boat1 = new Boat(1, BoatType.TERA, "model", "11111", "engineinfo", 132, 234, 423, "1997");
            BoatRepository boatRepo = new BoatRepository();
            int beforeCount = boatRepo.Count;
            boatRepo.AddBoat(boat1);
            int afterCount = boatRepo.Count;
            Assert.AreEqual(beforeCount + 1, afterCount);
        }
        [TestMethod]
        public void AddBoatExceptionTest()
        {
            Boat boat1 = new Boat(1, BoatType.TERA, "model1", "22222", "engineInfo", 123, 423, 124, "1990");
            Boat boat2 = new Boat(2, BoatType.EUROPAJOLLE, "model2", "22222", "engineinfo2", 123, 312, 132, "1999");
            BoatRepository boatRepo = new BoatRepository();
            boatRepo.AddBoat(boat1);
            Assert.ThrowsException<BoatSailnumberExistsException>(() => { boatRepo.AddBoat(boat2); });
        }
        [TestMethod]
        public void BoatRemovedTest()
        {
            Boat boat1 = new Boat(1, BoatType.TERA, "model1", "22222", "engineInfo", 123, 423, 124, "1990");
            BoatRepository boatRepo = new BoatRepository();
            boatRepo.AddBoat(boat1);
            int beforeCount = boatRepo.Count;
            boatRepo.RemoveBoat("22222");
            int afterCount = boatRepo.Count;
            Assert.AreEqual(beforeCount - 1, afterCount);
        }
        [TestMethod]
        public void BoatUpdatedTest()
        {
            Boat boat1 = new Boat(1, BoatType.TERA, "model1", "22222", "engineInfo", 123, 423, 124, "1990");
            BoatRepository boatRepo = new BoatRepository();
            boatRepo.AddBoat(boat1);
            Boat boat2 = new Boat(2, BoatType.EUROPAJOLLE, "model2", "22222", "engineinfo2", 124, 312, 132, "1999");
            boatRepo.UpdateBoat(boat2);
            Boat updatedBoat = boatRepo.SearchBoat("22222");
            Assert.AreEqual(boat1.SailNumber, updatedBoat.SailNumber);
            Assert.AreEqual(boat1.Id, updatedBoat.Id);
            Assert.AreEqual(boat1.TheBoatType, updatedBoat.TheBoatType);
            Assert.AreEqual(boat1.Model, updatedBoat.Model);
            Assert.AreEqual(boat1.EngineInfo, updatedBoat.EngineInfo);
            Assert.AreEqual(boat1.Draft, updatedBoat.Draft);
            Assert.AreEqual(boat1.Width, updatedBoat.Width);
            Assert.AreEqual(boat1.Length, updatedBoat.Length);
            Assert.AreEqual(boat1.YearOfConstruction, updatedBoat.YearOfConstruction);
        }

        [TestMethod]

        public void FilterBoatsTest()
        {
            Boat boat1 = new Boat(1, BoatType.TERA, "model1", "22222", "engineInfo", 123, 423, 124, "1990");
            Boat boat2 = new Boat(2, BoatType.EUROPAJOLLE, "AR2", "13265789", "engineinfo2", 124, 312, 132, "1999");
            BoatRepository boatRepo = new BoatRepository();
            boatRepo.AddBoat(boat1);
            boatRepo.AddBoat(boat2);
            List<Boat> filteredList = boatRepo.FilterBoats("a");
            foreach (Boat boat in filteredList)
            {
                Assert.AreEqual(boat2, boat);
            }
        }

        [TestMethod]

        public void SearchBoatTest()
        {
            Boat boat1 = new Boat(1, BoatType.TERA, "model1", "22222", "engineInfo", 123, 423, 124, "1990");
            Boat boat2 = new Boat(2, BoatType.EUROPAJOLLE, "AR2", "13265789", "engineinfo2", 124, 312, 132, "1999");
            BoatRepository boatRepo = new BoatRepository();
            boatRepo.AddBoat(boat1);
            boatRepo.AddBoat(boat2);
            Boat searchBoat = boatRepo.SearchBoat("22222");
            Assert.AreEqual(boat1, searchBoat);
            Boat searchBoatForNull = boatRepo.SearchBoat("3464237952");
            Assert.AreEqual(null, searchBoatForNull);
        }

        //[TestMethod]

        //public void PrintAllBoatsTest()
        //{
        //    Boat boat1 = new Boat(1, BoatType.TERA, "model1", "22222", "engineInfo", 123, 423, 124, "1990");
        //    Boat boat2 = new Boat(2, BoatType.EUROPAJOLLE, "AR2", "13265789", "engineinfo2", 124, 312, 132, "1999");
        //    BoatRepository boatRepo = new BoatRepository();
        //    boatRepo.GetAllBoats();

        //}
    }
}

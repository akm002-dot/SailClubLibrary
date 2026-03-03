using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SailClubLibrary.Helpers.Filter.Sorting;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System.Collections.Immutable;

namespace RazorBoatApp2026InClass.Pages.Boats
{
    public class IndexModel : PageModel
    {
        private IBoatRepository bRepo;
        public List<Boat> Boats { get; set; }

        [BindProperty(SupportsGet = true)]

        public string SortBy { get; set; }

        [BindProperty(SupportsGet = true)]
        public string FilterCriteria { get; set; }

        public IndexModel(IBoatRepository boatRepository)
        {
            bRepo = boatRepository;
        }
        public void OnGet()
        {
            if (!string.IsNullOrEmpty(FilterCriteria))
            {
                Boats = bRepo.FilterBoats(FilterCriteria);
            }
            else
            {
                Boats = bRepo.GetAllBoats();
            }
            Sorts();
        }
        private void Sorts()
        {
            switch (SortBy)
            {
                case "ID":
                    Boats.Sort();
                    break;
                case "SailNumber":
                    Boats.Sort(new BoatCompareBySailNumber());
                    break;
                case "YearOfConstruction":
                    Boats.Sort(new BoatCompareByYear());
                    break;
            }

        }
    }
}

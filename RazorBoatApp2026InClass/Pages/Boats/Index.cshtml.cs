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
        private IBoatRepoAsync bRepo;
        public List<Boat> Boats { get; set; }

        [BindProperty(SupportsGet = true)]

        public string SortBy { get; set; }

        [BindProperty(SupportsGet = true)]
        public string FilterCriteria { get; set; }

        public IndexModel(IBoatRepoAsync boatRepository)
        {
            bRepo = boatRepository;
        }
        public async Task OnGetAsync()
        {
            if (!string.IsNullOrEmpty(FilterCriteria))
            {
                Boats = await bRepo.FilterBoatsAsync(FilterCriteria);
            }
            else
            {
                Boats = await bRepo.GetAllBoatsAsync();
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

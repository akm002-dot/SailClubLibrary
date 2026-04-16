using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;

namespace RazorBoatApp2026InClass.Pages.Boats
{
    public class DeleteBoatModel : PageModel
    {
        private IBoatRepoAsync _repo;
        //private IBoatRepository _repo;
        public Boat DeleteBoat { get; set; }
        public DeleteBoatModel(IBoatRepoAsync boatRepository)
        {
            _repo = boatRepository;
        }

        public async Task<IActionResult> OnGet(string sailNumber)
        {
            DeleteBoat =  await _repo.SearchBoatAsync(sailNumber);
            return Page();
        }
        public async Task<IActionResult> OnPostDelete(string sailNumber)
        {
            await _repo.RemoveBoatAsync(sailNumber);
            return RedirectToPage("Index");
        }
        public IActionResult OnPost()
        {

            return RedirectToPage("Index");
        }
    }
}

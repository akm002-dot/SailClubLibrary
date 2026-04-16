using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;

namespace RazorBoatApp2026InClass.Pages.Boats
{
    public class EditBoatModel : PageModel
    {
        private IBoatRepoAsync _repo;
        [BindProperty]
        public Boat BoatToUpdate { get; set; }
        public EditBoatModel(IBoatRepoAsync boatRepository)
        {
            _repo = boatRepository;
        }
        public async Task OnGetAsync(string sailNumber)
        {
            BoatToUpdate = await _repo.SearchBoatAsync(sailNumber);
        }
        public async Task<IActionResult> OnPostUpdate()
        {
            await _repo.UpdateBoatAsync(BoatToUpdate);
            return RedirectToPage("Index");
        }
        public async Task<IActionResult> OnPostDelete()
        {
            await _repo.RemoveBoatAsync(BoatToUpdate.SailNumber);
            return RedirectToPage("Index");
        }
    }
}

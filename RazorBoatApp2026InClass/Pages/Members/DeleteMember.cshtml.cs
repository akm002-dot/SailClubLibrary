using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;

namespace RazorBoatApp2026InClass.Pages.Members
{
    public class DeleteMemberModel : PageModel
    {
        private IMemberRepository _repo;

        [BindProperty]
        public string PhoneNumber { get; set; }

    
        public DeleteMemberModel(IMemberRepository memberRepository)
        {
            _repo = memberRepository;
        }
        public void OnGet(int phoneNumber)
        {
            
        }
        public IActionResult OnPost()
        {
            Member member = _repo.SearchMember(PhoneNumber);
            _repo.RemoveMember(member);
            return RedirectToPage("Index");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;

namespace RazorBoatApp2026InClass.Pages.Members
{
    public class UpdateMemberModel : PageModel
    {
        private IMemberRepository _repo;
        [BindProperty]
        public Member MemberToUpdate { get; set; }
        public UpdateMemberModel(IMemberRepository memberRepository)
        {
            _repo = memberRepository;
        }
        public void OnGet(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                MemberToUpdate = null;
                return;
            }
            MemberToUpdate = _repo.SearchMember(phoneNumber);
        }
        public IActionResult OnPostUpdate()
        {
            _repo.UpdateMember(MemberToUpdate);
            return RedirectToPage("Index");
        }
    }
}
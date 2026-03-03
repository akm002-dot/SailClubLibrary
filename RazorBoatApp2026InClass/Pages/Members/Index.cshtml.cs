using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SailClubLibrary.Helpers.Filter;
using SailClubLibrary.Helpers.Filter.Sorting;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
namespace RazorBoatApp2026InClass.Pages.Members
{
    public class IndexModel : PageModel
    {
        private IMemberRepository mRepo;
        public List<Member> Members { get; set; }
        [BindProperty(SupportsGet = true)]
        public MemberType? SelectedMemberType { get; set; }

        [BindProperty(SupportsGet = true)]
        public string FilterCriteria { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SortBy { get; set; }
        [BindProperty(SupportsGet = true)]
        public string FilterBy { get; set; } = "All";
        public IndexModel(IMemberRepository memberRepository)
        {
            mRepo = memberRepository;
        }

        public void OnGet()
        {
            if (!string.IsNullOrEmpty(FilterCriteria))
            {
                Members = mRepo.FilterMembers(FilterCriteria);
            }
            else
            {
                Members = mRepo.GetAllMembers();
            }
                Sorts2();
                //Members = FilterFunctions.ConditionalMulti(Members, sortingFilter);

        }
        //List<Func<Member, object>> sortingFilter = new List<Func<Member, object>>();

        private void Sorts2()
        {
            IEnumerable<Member> filter = Members;
            if (SelectedMemberType != null)
            {
                filter = filter.Where(m => m.TheMemberType == SelectedMemberType).ToList();
            }
            switch (SortBy)
            {
                case "ID":
                        filter = filter.OrderBy(m => m.Id);
                    //sortingFilter.Add(m => m.Id);                   
                    break;
                case "FirstName":
                        filter = filter.OrderBy(m => m.FirstName, StringComparer.OrdinalIgnoreCase);
                    //sortingFilter.Add(m => m.FirstName);                                     
                    break;
                case "SurName":
                        filter = filter.OrderBy(m => m.SurName, StringComparer.OrdinalIgnoreCase);
                    //sortingFilter.Add(m => m.SurName);
                    break;
                case "PhoneNumber":
                        filter = filter.OrderBy(m => m.PhoneNumber);
                    //sortingFilter.Add(m => m.PhoneNumber);
                    break;
                case "City":
                        filter = filter.OrderBy(m => m.City, StringComparer.OrdinalIgnoreCase);
                    //sortingFilter.Add(m => m.City);
                    break;
                case "Mail":
                        filter = filter.OrderBy(m => m.Mail, StringComparer.OrdinalIgnoreCase);
                    //sortingFilter.Add(m => m.Mail);
                    break;

            } 
                Members = filter.ToList();  
        }
    }
}

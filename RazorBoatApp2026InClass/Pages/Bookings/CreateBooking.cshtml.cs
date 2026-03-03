using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SailClubLibrary.Exceptions;
using SailClubLibrary.Interfaces;
using SailClubLibrary.Models;

namespace RazorBoatApp2026InClass.Pages.Bookings
{
    public class CreateBookingModel : PageModel
    {
        private IBoatRepository _repo;
        private IMemberRepository _memberRepo;
        private IBookingRepository _bookingRepo;
        [BindProperty]
        public Boat TheBookedBoat { get; set; }
        [BindProperty]
        public string PhoneNumber { get; set; }
        [BindProperty]
        public DateTime StartDate { get; set; }
        [BindProperty]
        public DateTime EndDate { get; set; }
        [BindProperty]

        public int ID { get; set; }
        [BindProperty]

        public string Destination { get; set; }

        public CreateBookingModel(IBoatRepository boatRepository, IMemberRepository memberRepository, IBookingRepository bookingRepository)
        {
            _repo = boatRepository;
            _memberRepo = memberRepository;
            _bookingRepo = bookingRepository;
        }
        public void OnGet(string sailNumber)
        {
            TheBookedBoat = _repo.SearchBoat(sailNumber);
        }
        public IActionResult OnPost(string sailNumber)
        {
            
            try
            {
                TheBookedBoat = _repo.SearchBoat(sailNumber);
                Member theMember = _memberRepo.SearchMember(PhoneNumber);
                Booking booking = new Booking(ID, StartDate, EndDate, Destination, theMember, TheBookedBoat);
                _bookingRepo.AddBooking(booking);
            }
            catch (NullReferenceException nex)
            {
                ViewData["ErrorMessage"] = nex.Message;
                return Page();
            }
            catch (InvalidDateException idex)
            {
                ViewData["ErrorMessage"] = idex.Message;
                return Page();
            }
            catch (OverlappingDateException oex)
            {
                ViewData["ErrorMessage"] = oex.Message;
                return Page();
            }
            catch(Exception ex)
            {
                ViewData["ErrorMessage"] = ex.Message;
                return Page();
            }
            return RedirectToPage("Index");
        }

    }
}

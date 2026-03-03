using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SailClubLibrary.Helpers.Filter.Sorting
{
    public class MemberComparerByPhoneNumber : IComparer<Member>
    {
        public int Compare(Member? x, Member? y)
        {
            if (x == null && y == null)
            {
                return 0;
            }
            if (x != null && y == null)
            {
                return 1;
            }
            if (x == null && y != null)
            {
                return -1;
            }
            return x.PhoneNumber.CompareTo(y.PhoneNumber);
        }
    }
}

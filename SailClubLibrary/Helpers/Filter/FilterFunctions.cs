using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SailClubLibrary.Helpers.Filter
{
    public class FilterFunctions
    {
        public static List<T> ConditionalMulti<T>(List<T> objects, List<Predicate<T>> predicates)
        {
            return objects.FindAll(o => predicates.All(p => p(o)));
            

        }
    }
}

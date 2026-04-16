using SailClubLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SailClubLibrary.Interfaces
{
    public interface IBoatRepoAsync
    {
        Task <int> Count { get; }

        Task<List<Boat>> GetAllBoatsAsync();
        Task<bool> AddBoatAsync(Boat boat);
        Task RemoveBoatAsync(string sailNumber);
        Task UpdateBoatAsync(Boat boat);
        Task<Boat?> SearchBoatAsync(string sailNumber);
        Task<List<Boat>> FilterBoatsAsync(string filterCriteria);
    }
}

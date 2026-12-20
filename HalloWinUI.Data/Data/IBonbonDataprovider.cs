using HalloWinUI.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HalloWinUI.Data.Data
{
    public interface IBonbonDataprovider
    {
        public List<Bonbon> GetBonbonsParMaison(int maisonId);

        public void SupprimerBonbon(int bonbonId);
    }
}

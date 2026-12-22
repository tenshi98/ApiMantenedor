using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class BranchOfficeDTO
    {
        public int capacity { get; set; }
        public int delivery { get; set; }
        public List<BranchHoursDTO> hours { get; set; }
        public int idBranch { get; set; }
        public int idCommerce { get; set; }
        public string image { get; set; }
        public string imagexBranch { get; set; }
        public string nameBranch { get; set; }
        public int ownParking { get; set; }
        public int paymentMethodts { get; set; }
        public int petFriendly { get; set; }
        public int specialDiets { get; set; }
        public int stateInPlatform { get; set; }
        public int tables { get; set; }
        public int terrace { get; set; }
        public int takeAway { get; set; }
        public int trace { get; set; }
        public int tipRepartition { get; set; }

    }
}

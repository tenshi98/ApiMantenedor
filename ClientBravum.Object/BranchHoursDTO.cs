using System;
using System.Collections.Generic;

namespace ClientBravum.Objects
{
    public class BranchHoursDTO
    {
        public List<DaysDTO> days { get; set; }
        public int index { get; set; }
        public string timeEnd { get; set; }
        public string timeStart { get; set; }
    }
}

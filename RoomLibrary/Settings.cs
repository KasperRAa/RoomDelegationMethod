using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary
{
    public class Settings
    {
        public bool TryAllPossiblePlacementsForStandardBlueprints { get; set; }
        public bool WeightsLessThan1AreLegal { get; set; }

        public Settings()
        {
            TryAllPossiblePlacementsForStandardBlueprints = true;
            WeightsLessThan1AreLegal = false;
        }
    }
}

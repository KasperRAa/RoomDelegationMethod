using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary
{
    /// <summary>
    /// A class for various settings used in the construction of Buildings
    /// </summary>
    public class Settings
    {
        /// <summary>
        /// Will try all available points for placing rooms if 'true', else will only try 1 point selected at random
        /// <para>
        /// Default is 'true', but this is much slower than 'false'
        /// </para>
        /// </summary>
        public bool TryAllPossiblePlacementsForStandardBlueprints { get; set; }
        /// <summary>
        /// If 'true', then Placements with a weight less than 1 will have their weight sat to 1, else they'll be illegal
        /// </summary>
        public bool WeightsLessThan1AreLegal { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Settings()
        {
            TryAllPossiblePlacementsForStandardBlueprints = true;
            WeightsLessThan1AreLegal = false;
        }
    }
}

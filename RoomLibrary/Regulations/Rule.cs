using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Regulations
{
    /// <summary>
    /// A class used to get the legality of a Placement in a Building
    /// </summary>
    /// <typeparam name="Blueprint">The class of RoomBlueprint used</typeparam>
    /// <typeparam name="Placement">The class of RoomPlacement used</typeparam>
    /// <typeparam name="Building">The class of Floor used</typeparam>
    public abstract class Rule<Blueprint, Placement, Building>
        where Blueprint : RoomBlueprint
        where Placement : RoomPlacement<Blueprint>
        where Building : Floor<Blueprint, Placement, Building>
    {
        /// <summary>
        /// Get whether the Placement is legal
        /// </summary>
        /// <param name="placement">The Placement being judged</param>
        /// <param name="building">The Building the Placement is put in</param>
        /// <returns>True, if the placement is legal</returns>
        public abstract bool CheckLegality(Placement placement, Building building);
    }
}

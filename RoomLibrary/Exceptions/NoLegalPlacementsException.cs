using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Exceptions
{
    /// <summary>
    /// Exception for when no legal placements could be found
    /// </summary>
    public class NoLegalPlacementsException : RoomLibraryException
    {
        /// <summary>
        /// Parameterless constructor
        /// </summary>
        public NoLegalPlacementsException() : base("No legal placements were found with the given blueprints")
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Exceptions
{
    public class NoLegalPlacementsException : RoomLibraryException
    {
        public NoLegalPlacementsException() : base("No legal placements were found with the given blueprints")
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.InternalOnly
{
    internal sealed class PriorityBlueprint<Blueprint> : IComparable<PriorityBlueprint<Blueprint>> where Blueprint : RoomBlueprint
    {

        public Blueprint TheBlueprint { get; }
        public int ThePriority { get; set; }

        public PriorityBlueprint(Blueprint blueprint, int priority)
        {
            TheBlueprint = blueprint;
            ThePriority = priority;
        }

        public int CompareTo(PriorityBlueprint<Blueprint>? other) => other?.ThePriority.CompareTo(ThePriority) ?? 0;
    }
}

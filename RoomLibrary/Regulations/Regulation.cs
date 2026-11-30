using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Regulations
{
    /// <summary>
    /// A set of scales and rules used to regulate the Placement of Blueprints in a Building
    /// </summary>
    /// <typeparam name="Blueprint">The class of RoomBlueprint used</typeparam>
    /// <typeparam name="Placement">The class of RoomPlacement used</typeparam>
    /// <typeparam name="Building">The class of Floor used</typeparam>
    public class Regulation<Blueprint, Placement, Building>
        where Blueprint : RoomBlueprint
        where Placement : RoomPlacement<Blueprint>
        where Building : Floor<Blueprint, Placement, Building>
    {
        private List<Rule<Blueprint, Placement, Building>> _rules = new();
        private List<Scale<Blueprint, Placement, Building>> _scales = new();

        /// <summary>
        /// Add a rule to the Regulation
        /// </summary>
        /// <param name="rule">The rule added</param>
        public void AddRule(Rule<Blueprint, Placement, Building> rule) => _rules.Add(rule);
        /// <summary>
        /// Add a scale to the Regulation
        /// </summary>
        /// <param name="scale">The scale added</param>
        public void AddScale(Scale<Blueprint, Placement, Building> scale) => _scales.Add(scale);

        /// <summary>
        /// The function used to regulate a Placement
        /// </summary>
        /// <param name="placement">The Placement being judged</param>
        /// <param name="building">The Building the placement is placed in</param>
        /// <param name="settings">The settings of the Building</param>
        public void Regulate(Placement placement, Building building, Settings settings)
        {
            foreach (var rule in _rules)
            {
                placement.IsLegal = rule.CheckLegality(placement, building);
                if (!placement.IsLegal) return;
            }

            foreach (var scale in _scales)
            {
                placement.Weight += scale.CheckWeight(placement, building);
            }
            if (placement.Weight < 1)
            {
                if (settings.WeightsLessThan1AreLegal)
                {
                    placement.Weight = 1;
                }
                else
                {
                    placement.IsLegal = false;
                }
            }
        }
    }
}

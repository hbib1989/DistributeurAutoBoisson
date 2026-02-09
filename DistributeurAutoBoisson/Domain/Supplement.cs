using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributeurAutoBoisson.Domain
{
    public class Supplement : Produit
    {
        public override string Categorie()
        {
            return Enum.EnumCategories.supplement.ToString();
        }
    }
}

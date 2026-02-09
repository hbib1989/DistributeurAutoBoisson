using DistributeurAutoBoisson.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributeurAutoBoisson.Domain
{
    public abstract class Boisson : Produit
    {
        public EnumTypeBoisson TypeBoisson { get; protected set; }
        public override string Categorie()
        {
           return Enum.EnumCategories.Boisson.ToString();
        }
    }
}

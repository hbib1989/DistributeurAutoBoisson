using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributeurAutoBoisson.Domain
{
    public abstract class Produit
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public double Prix { get; set; }

        /// <summary>
        /// Catégorie du produit
        /// </summary>
        /// <returns></returns>
        public abstract string Categorie();
    }
}

using DistributeurAutoBoisson.Domain;
using DistributeurAutoBoisson.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributeurAutoBoisson.Application
{
    
    public class DistributeurServices
    {
        private readonly BoissonRepository _repository;

        public DistributeurServices()
        {
            _repository = new BoissonRepository();
        }

        public List<Boisson> GetBoissons()
        {
            return _repository.GetBoissons();
        }

        public List<Supplement> GetSupplements()
        {
            return _repository.GetSupplements();
        }

        public double CalculerPrixTotal(Boisson boisson, List<Supplement> supplements)
        {
            double total = boisson.Prix;

            foreach (var s in supplements)
                total += s.Prix;

            return total * 1.3; // Application d'une marge de 30%
        }
    }
}

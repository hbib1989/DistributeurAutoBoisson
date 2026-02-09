using DistributeurAutoBoisson.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistributeurAutoBoisson.Application
{
    public class RecetteService
    {
        private readonly RecetteRepository _repository;

        public RecetteService()
        {
            _repository = new RecetteRepository();
        }
    }
}

using demoApplicationLayer.Interfaces.Tract;
using demoDomainLayer.Entities;
using System.Collections.Generic;

namespace demoApplicationLayer.Tract.Services
{
    public class TractService : ITractService
    {
        /// <summary>
        /// 
        /// </summary>
        private readonly ITractRepository tractRepository;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tractRepository"></param>
        public TractService(ITractRepository tractRepository)
        {
            this.tractRepository = tractRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tract"></param>
        public void CreateTract(TractMainForm tract)
        {
            tractRepository.CreateTract(tract);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public TractMainForm EditTract(int Id)
        {
            TractMainForm tract = tractRepository.EditTract(Id);
            return tract;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<TractMainForm> GetTracts()
        {
            var tracts = tractRepository.GetTracts();
            return tracts;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tract"></param>
        public void UpdateTract(TractMainForm tract)
        {
            tractRepository.UpdateTract(tract);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace demoApplicationLayer.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        // TO DO: ADD EF CORE   
        // ALL ENTITIES WILL BE LOCATED HERE
        //DbSet<Tract> Tracts { get; set; }


        Task<int> SaveChanges(CancellationToken cancellationToken);
    }
}

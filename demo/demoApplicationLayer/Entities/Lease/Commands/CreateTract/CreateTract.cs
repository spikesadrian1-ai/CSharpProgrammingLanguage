using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace demoApplicationLayer.Entities.Lease.Commands.CreateTract
{
    public class CreateTractCommand //: IRequest<int>
    {
        public int TractId { get; set; }

        public string TractName { get; set; }
    }

    public class CreateTractCommandHandler //: IRequestHandler<CreateTractCommand, int> 
    {
        private readonly Common.Interfaces.IApplicationDbContext _context;

        public CreateTractCommandHandler(Common.Interfaces.IApplicationDbContext context)
        {
            _context = context;
        }
    }

    //public async Task<int> Handle(CreateTractCommand request, CancellationToken cancellationToken)
    ////public int Handle(CreateTractCommand request, CancellationToken cancellationToken)
    //{
    //    var entity = new CreateTractCommand
    //    {
    //        TractId = request.TractId,
    //        TractName = request.TractName
    //    };
    //}
}

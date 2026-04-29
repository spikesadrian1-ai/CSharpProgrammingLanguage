using System;
using System.Collections.Generic;
using System.Text;

namespace demoDomainLayer.Entities
{
    public class TractLeaseConnection
    {
            public int TractLeaseConnectionId { get; set; }
            public string TractId { get; set; }
            public string LeaseId { get; set; }
            public string Location { get; set; }
                    
    }
}

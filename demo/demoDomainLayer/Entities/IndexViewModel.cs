using System;
using System.Collections.Generic;
using System.Text;

namespace demoDomainLayer.Entities
{
    public class IndexViewModel
    {
        public string TractId { get; set; }
        public double TotalAcreage { get; set; }
        public bool isActive { get; set; }
        public List<TractLeaseConnection> Leases;
        public string Location { get; set; }

        public List<IndexViewModel> ConnectedTracts { get; set; } = new List<IndexViewModel>();


    }
}

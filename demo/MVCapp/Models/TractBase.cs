using demoDomainLayer.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace MVCapp.Models
{
    public partial class TractBase : ComponentBase
                                    //: PageModel
    {
        //public /*override*/ void OnGet()
        //{
        //    PopulateIndexViewModel();
        //}

        public IndexViewModel Tract;

        public int selectedGroup = 1;
        public int selectedLeaseId = 0;

        public void PopulateIndexViewModel()
        {
            Tract = new IndexViewModel
            {
                TractId = "TX001-001",
                TotalAcreage = 152.54683521,
                isActive = false,
                Location = "Texas",
                Leases = new List<TractLeaseConnection> {

                    new TractLeaseConnection {
                        TractLeaseConnectionId = 1,
                        TractId = "TX001-001-01",
                        LeaseId = "TX001-ABC-001",
                        Location = "TX"
                    },

                    new TractLeaseConnection {
                        TractLeaseConnectionId = 2,
                        TractId = "TX001-001-02",
                        LeaseId = "TX001-ABC-001",
                        Location = "TX"
                    },

                    new TractLeaseConnection {
                        TractLeaseConnectionId = 3,
                        TractId = "TX001-001-03",
                        LeaseId = "TX001-ABC-001",
                        Location = "TX"
                    }
                }
            };
        }
    }
}

using demoDomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace demoApplicationLayer.Interfaces.Tract
{
    // USED FOR USE-CASES
    public interface ITractService
    {
        // 
        void CreateTract(TractMainForm tract);


        // EDIT
        TractMainForm EditTract(int Id);


        // DELETE
        void UpdateTract(TractMainForm tract);


        // LIST OF TRACTS
        List<TractMainForm> GetTracts();

    }
}

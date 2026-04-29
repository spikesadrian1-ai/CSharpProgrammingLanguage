using System;
using System.Collections.Generic;
using System.Text;
using demoDomainLayer.Entities;

namespace demoApplicationLayer.Interfaces.Tract
{
    /// <summary>
    /// USED FOR DATA ACCESS LAYER
    /// </summary>
    public interface ITractRepository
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

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace POS.Application.Interfaces.Services
{
    public interface IReportService
    {
        Task<Dictionary<DateTime, decimal>> GetSalesByDateAsync(DateTime startDate, DateTime endDate);
    }
}

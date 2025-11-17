using POS.Application.Interfaces;
using POS.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace POS.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Dictionary<DateTime, decimal>> GetSalesByDateAsync(DateTime startDate, DateTime endDate)
        {
            var sales = await _unitOfWork.Sales.FindAsync(s => s.SaleDate >= startDate && s.SaleDate <= endDate);

            var salesByDate = sales
                .GroupBy(s => s.SaleDate.Date)
                .ToDictionary(g => g.Key, g => g.Sum(s => s.Total));

            return salesByDate;
        }
    }
}

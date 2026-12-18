using System;
using Ordlist.Core.Entities;
using Ordlist.Data.Repositories;

namespace Ordlist.Business.Services
{
    public class ReportService
    {
        private readonly ReportRepository _repo;

        public ReportService(ReportRepository repo)
        {
            _repo = repo;
        }

        public RevenueSummary GetRevenueSummary(DateTime fromDate, DateTime toDate)
        {
            if (fromDate > toDate)
                (fromDate, toDate) = (toDate, fromDate);
            return _repo.GetRevenueSummary(fromDate, toDate);
        }
    }
}

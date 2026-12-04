using BikeShop.Entities;
using BikeShop.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BikeShop.Data.Repositories
{
    public class ErrorRepository
    {
        public List<ErrorLog> GetErrors(string term, int? numericId, DateTime? start,
            DateTime? exclusiveEnd, int? minimumSeverity, int? maximumSeverity,
            bool includeUnknownSeverity)
        {
            using var db = DatabaseHelper.CreateContext();
            var query = db.ErrorLogs.AsNoTracking();
            if (start.HasValue) query = query.Where(x => x.ErrorTime >= start.Value);
            if (exclusiveEnd.HasValue) query = query.Where(x => x.ErrorTime < exclusiveEnd.Value);
            if (term.Length > 0)
                query = query.Where(x => x.ErrorMessage.Contains(term) ||
                    (numericId.HasValue && (x.ErrorLogId == numericId.Value || x.ErrorNumber == numericId.Value)));
            if (minimumSeverity.HasValue || maximumSeverity.HasValue)
                query = query.Where(x => (includeUnknownSeverity && x.ErrorSeverity == null) ||
                    (x.ErrorSeverity != null && (!minimumSeverity.HasValue || x.ErrorSeverity >= minimumSeverity.Value)
                    && (!maximumSeverity.HasValue || x.ErrorSeverity <= maximumSeverity.Value)));
            return query.OrderByDescending(x => x.ErrorTime).ThenByDescending(x => x.ErrorLogId).ToList();
        }

        public ErrorLog? GetError(int id)
        {
            using var db = DatabaseHelper.CreateContext();
            return db.ErrorLogs.AsNoTracking().FirstOrDefault(x => x.ErrorLogId == id);
        }

        public void AddError(ErrorLog error)
        {
            using var db = DatabaseHelper.CreateContext();
            db.ErrorLogs.Add(error);
            db.SaveChanges();
        }
    }
}

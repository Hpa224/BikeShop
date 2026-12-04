using BikeShop.Data.Repositories;
using BikeShop.Entities;
using Microsoft.Data.SqlClient;

namespace BikeShop.Business.Services
{
    public class ErrorService
    {
        private readonly ErrorRepository repository = new ErrorRepository();
        private static DateTime Minute(DateTime value) => new DateTime(value.Year, value.Month,
            value.Day, value.Hour, value.Minute, 0);

        public bool IsValidDateRange(DateTime start, DateTime end) => Minute(start) <= Minute(end);

        public List<ErrorLog> GetErrors(string search, int severity, DateTime? start, DateTime? end)
        {
            if (start.HasValue && end.HasValue && !IsValidDateRange(start.Value, end.Value))
                throw new ArgumentException("Start date cannot be after the end date.");
            string term = search.Trim();
            int? id = int.TryParse(term, out int number) ? number : null;
            int? min = severity switch { 1 => 11, 2 => 1, 3 => 0, _ => null };
            int? max = severity switch { 2 => 10, 3 => 0, _ => null };
            return repository.GetErrors(term, id, start.HasValue ? Minute(start.Value) : null,
                end.HasValue ? Minute(end.Value).AddMinutes(1) : null, min, max, severity == 1);
        }

        public ErrorLog? GetError(int id) => repository.GetError(id);

        public void Log(Exception ex)
        {
            Exception baseException = ex.GetBaseException();

            var error = new ErrorLog
            {
                ErrorTime = DateTime.Now,
                UserName = Environment.UserName,
                ErrorNumber = baseException.HResult,
                ErrorProcedure = ex.TargetSite?.Name,
                ErrorMessage = baseException.Message
            };
            if (baseException is SqlException sqlEx)
            {
                error.ErrorNumber = sqlEx.Number;
                error.ErrorSeverity = sqlEx.Class;
                error.ErrorState = sqlEx.State;
                error.ErrorProcedure = sqlEx.Procedure;
                error.ErrorLine = sqlEx.LineNumber;
            }
            if (error.ErrorMessage.Length > 4000) error.ErrorMessage = error.ErrorMessage.Substring(0, 4000);
            if (error.ErrorProcedure?.Length > 126) error.ErrorProcedure = error.ErrorProcedure.Substring(0, 126);
            repository.AddError(error);
        }
    }
}

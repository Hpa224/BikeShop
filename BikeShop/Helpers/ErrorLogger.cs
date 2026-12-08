using BikeShop.Business.Services;

namespace BikeShop.Helpers
{
    internal static class ErrorLogger
    {
        internal static void Log(Exception ex)
        {
            try { new ErrorService().Log(ex); }
            catch (Exception logException)
            {
                MessageBox.Show("Unable to log error: " + logException.Message);
            }
        }
    }
}

using System;
using System.Web;
using EmployeeService.Data;

namespace EmployeeService
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            DbInitializer.EnsureInitialized();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Services
{
    public class AuditLogger
    {
        private readonly string logFile = "Data/audit.log";

        public void Log(string action, string details)
        {
            string log =
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {action} | {details}";

            File.AppendAllText(logFile, log + Environment.NewLine);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ClinicAppointmentSystem.Models;

namespace ClinicAppointmentSystem.Services
{
    public class ReportGenerator
    {
        public void Generate(List<Appointment> appointments)
        {
            string path =
                $"Data/reports/report_{DateTime.Now:yyyyMMddHHmmss}.txt";

            using StreamWriter sw = new StreamWriter(path);

            var active =
                appointments.Where(x => x.IsActive).ToList();

            sw.WriteLine("===== CLINIC APPOINTMENT REPORT =====");
            sw.WriteLine($"Generated: {DateTime.Now}");
            sw.WriteLine();

            sw.WriteLine($"Total Active Appointments: {active.Count}");

            sw.WriteLine();
            sw.WriteLine("TODAY'S APPOINTMENTS");

            foreach (var item in active.Where(x =>
                         x.AppointmentDate.Date == DateTime.Today))
            {
                sw.WriteLine(
                    $"{item.PatientName} | " +
                    $"{item.DoctorName} | " +
                    $"{item.AppointmentDate}");
            }
        }
    }
}

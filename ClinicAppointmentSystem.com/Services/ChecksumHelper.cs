using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Security.Cryptography;
using System.Text;
using ClinicAppointmentSystem.Models;

namespace ClinicAppointmentSystem.Services
{
    public static class ChecksumHelper
    {
        public static string Generate(Appointment appointment)
        {
            string raw =
                $"{appointment.PatientName}" +
                $"{appointment.DoctorName}" +
                $"{appointment.AppointmentDate}" +
                $"{appointment.Reason}";

            using SHA256 sha = SHA256.Create();

            byte[] bytes =
                sha.ComputeHash(Encoding.UTF8.GetBytes(raw));

            return Convert.ToHexString(bytes);
        }
    }
}
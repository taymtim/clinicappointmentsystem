using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ClinicAppointmentSystem.Models;

namespace ClinicAppointmentSystem.Services
{
    public class ValidationService
    {
        public void Validate(Appointment appointment)
        {
            if (string.IsNullOrWhiteSpace(appointment.PatientName))
                throw new Exception("Patient name is required.");

            if (string.IsNullOrWhiteSpace(appointment.DoctorName))
                throw new Exception("Doctor name is required.");

            if (appointment.AppointmentDate < DateTime.Now)
                throw new Exception("Appointment date cannot be in the past.");

            if (string.IsNullOrWhiteSpace(appointment.Reason))
                throw new Exception("Reason is required.");
        }
    }
}
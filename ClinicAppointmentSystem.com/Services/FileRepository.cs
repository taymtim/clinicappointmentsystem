using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json;
using ClinicAppointmentSystem.Models;

namespace ClinicAppointmentSystem.Services
{
    public class FileRepository
    {
        private readonly string dataFolder = "Data";
        private readonly string dataFile;

        public FileRepository()
        {
            dataFile = Path.Combine(dataFolder, "appointments.json");
        }

        public void InitializeStorage()
        {
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            if (!File.Exists(dataFile))
                File.WriteAllText(dataFile, "[]");

            if (!Directory.Exists("Data/reports"))
                Directory.CreateDirectory("Data/reports");
        }

        public List<Appointment> GetAll()
        {
            string json = File.ReadAllText(dataFile);

            return JsonSerializer.Deserialize<List<Appointment>>(json)
                   ?? new List<Appointment>();
        }

        public List<Appointment> GetAllActive()
        {
            return GetAll()
                .Where(x => x.IsActive)
                .ToList();
        }

        public void Save(List<Appointment> records)
        {
            string json = JsonSerializer.Serialize(
                records,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(dataFile, json);
        }

        public void Add(Appointment appointment)
        {
            var records = GetAll();

            appointment.RecordId = $"APP-{DateTime.Now.Ticks}";
            appointment.CreatedAt = DateTime.Now;
            appointment.UpdatedAt = DateTime.Now;
            appointment.IsActive = true;

            appointment.Checksum =
                ChecksumHelper.Generate(appointment);

            records.Add(appointment);

            Save(records);
        }

        public Appointment GetById(string id)
        {
            return GetAll()
                .FirstOrDefault(x => x.RecordId == id);
        }

        public void Update(Appointment appointment)
        {
            var records = GetAll();

            int index =
                records.FindIndex(x => x.RecordId == appointment.RecordId);

            appointment.UpdatedAt = DateTime.Now;

            appointment.Checksum =
                ChecksumHelper.Generate(appointment);

            records[index] = appointment;

            Save(records);
        }

        public void SoftDelete(string id)
        {
            var records = GetAll();

            var record =
                records.FirstOrDefault(x => x.RecordId == id);

            if (record != null)
            {
                record.IsActive = false;
                Save(records);
            }
        }

        public void HardDelete(string id)
        {
            var records = GetAll();

            records.RemoveAll(x => x.RecordId == id);

            Save(records);
        }

        public List<Appointment> Search(string patientName)
        {
            return GetAllActive()
                .Where(x =>
                    x.PatientName.Contains(
                        patientName,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}

using ClinicAppointmentSystem.Models;
using ClinicAppointmentSystem.Services;

namespace ClinicAppointmentSystem
{
    class Program
    {
        static FileRepository repository = new FileRepository();
        static ValidationService validator = new ValidationService();
        static AuditLogger logger = new AuditLogger();
        static ReportGenerator reportGenerator = new ReportGenerator();

        static void Main(string[] args)
        {
            repository.InitializeStorage();

            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("===== CLINIC APPOINTMENT SYSTEM =====");
                Console.WriteLine("1. Add Appointment");
                Console.WriteLine("2. View Appointments");
                Console.WriteLine("3. Search Appointment");
                Console.WriteLine("4. Update Appointment");
                Console.WriteLine("5. Soft Delete");
                Console.WriteLine("6. Hard Delete");
                Console.WriteLine("7. Generate Report");
                Console.WriteLine("8. Exit");

                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddAppointment();
                            break;

                        case "2":
                            ViewAppointments();
                            break;

                        case "3":
                            SearchAppointments();
                            break;

                        case "4":
                            UpdateAppointment();
                            break;

                        case "5":
                            SoftDelete();
                            break;

                        case "6":
                            HardDelete();
                            break;

                        case "7":
                            GenerateReport();
                            break;

                        case "8":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.Log("ERROR", ex.Message);
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine("\nPress any key...");
                Console.ReadKey();
            }
        }

        static void AddAppointment()
        {
            Appointment appointment = new Appointment();

            Console.Write("Patient Name: ");
            appointment.PatientName = Console.ReadLine();

            Console.Write("Doctor Name: ");
            appointment.DoctorName = Console.ReadLine();

            Console.Write("Appointment Date (yyyy-mm-dd hh:mm): ");
            appointment.AppointmentDate =
                DateTime.Parse(Console.ReadLine());

            Console.Write("Reason: ");
            appointment.Reason = Console.ReadLine();

            validator.Validate(appointment);

            repository.Add(appointment);

            logger.Log("ADD",
                $"Added appointment {appointment.RecordId}");

            Console.WriteLine("Appointment added.");
        }

        static void ViewAppointments()
        {
            var records = repository.GetAllActive();

            foreach (var r in records)
            {
                Console.WriteLine("------------------------");
                Console.WriteLine($"ID: {r.RecordId}");
                Console.WriteLine($"Patient: {r.PatientName}");
                Console.WriteLine($"Doctor: {r.DoctorName}");
                Console.WriteLine($"Date: {r.AppointmentDate}");
                Console.WriteLine($"Reason: {r.Reason}");
            }

            logger.Log("READ", "Viewed appointments");
        }

        static void SearchAppointments()
        {
            Console.Write("Search patient name: ");

            string keyword = Console.ReadLine();

            var results = repository.Search(keyword);

            foreach (var r in results)
            {
                Console.WriteLine(
                    $"{r.RecordId} - {r.PatientName}");
            }

            logger.Log("READ", $"Search {keyword}");
        }

        static void UpdateAppointment()
        {
            Console.Write("Enter Record ID: ");

            string id = Console.ReadLine();

            var appointment = repository.GetById(id);

            if (appointment == null)
            {
                Console.WriteLine("Appointment not found.");
                return;
            }

            Console.Write("New Reason: ");

            appointment.Reason = Console.ReadLine();

            repository.Update(appointment);

            logger.Log("UPDATE",
                $"Updated appointment {id}");

            Console.WriteLine("Appointment updated.");
        }

        static void SoftDelete()
        {
            Console.Write("Enter Record ID: ");

            string id = Console.ReadLine();

            repository.SoftDelete(id);

            logger.Log("DELETE",
                $"Soft delete {id}");

            Console.WriteLine("Appointment deactivated.");
        }

        static void HardDelete()
        {
            Console.Write("Enter Record ID: ");

            string id = Console.ReadLine();

            repository.HardDelete(id);

            logger.Log("DELETE",
                $"Hard delete {id}");

            Console.WriteLine("Appointment permanently removed.");
        }

        static void GenerateReport()
        {
            reportGenerator.Generate(repository.GetAll());

            logger.Log("REPORT", "Generated report");

            Console.WriteLine("Report generated.");
        }
    }
}
using System;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace HospitalManagementSystem
{
    class Program
    {
        static string connectionString = "Server=localhost;Database=hospital_db;Uid=root;Pwd=;";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== HOSPITAL MANAGEMENT SYSTEM ===");
                Console.WriteLine("1. Patient Management");
                Console.WriteLine("2. Doctor Management");
                Console.WriteLine("3. Appointment Management");
                Console.WriteLine("4. Medical Records");
                Console.WriteLine("5. Reports");
                Console.WriteLine("6. Exit");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PatientMenu();
                        break;
                    case "2":
                        DoctorMenu();
                        break;
                    case "3":
                        AppointmentMenu();
                        break;
                    case "4":
                        MedicalRecordMenu();
                        break;
                    case "5":
                        ReportsMenu();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void PatientMenu()
        {
            Console.Clear();
            Console.WriteLine("=== PATIENT MANAGEMENT ===");
            Console.WriteLine("1. Add Patient");
            Console.WriteLine("2. View All Patients");
            Console.WriteLine("3. Search Patient");
            Console.WriteLine("4. Update Patient");
            Console.WriteLine("5. Delete Patient");
            Console.WriteLine("6. Back");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddPatient();
                    break;
                case "2":
                    ViewAllPatients();
                    break;
                case "3":
                    SearchPatient();
                    break;
                case "4":
                    UpdatePatient();
                    break;
                case "5":
                    DeletePatient();
                    break;
                case "6":
                    return;
            }
        }

        static void AddPatient()
        {
            Console.Clear();
            Console.WriteLine("=== ADD PATIENT ===");
            Console.Write("First Name: ");
            string firstName = Console.ReadLine();
            Console.Write("Last Name: ");
            string lastName = Console.ReadLine();
            Console.Write("Date of Birth (YYYY-MM-DD): ");
            string dob = Console.ReadLine();
            Console.Write("Gender (M/F): ");
            string gender = Console.ReadLine();
            Console.Write("Phone: ");
            string phone = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Address: ");
            string address = Console.ReadLine();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"INSERT INTO patients (first_name, last_name, date_of_birth, gender, phone, email, address) 
                                   VALUES (@fn, @ln, @dob, @gender, @phone, @email, @address)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fn", firstName);
                    cmd.Parameters.AddWithValue("@ln", lastName);
                    cmd.Parameters.AddWithValue("@dob", dob);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@address", address);

                    cmd.ExecuteNonQuery();
                    Console.WriteLine("\nPatient added successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        static void ViewAllPatients()
        {
            Console.Clear();
            Console.WriteLine("=== ALL PATIENTS ===");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM patients ORDER BY patient_id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    Console.WriteLine($"{"ID",-5} {"Name",-25} {"DOB",-12} {"Gender",-8} {"Phone",-15}");
                    Console.WriteLine(new string('-', 70));

                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["patient_id"],-5} {reader["first_name"] + " " + reader["last_name"],-25} {Convert.ToDateTime(reader["date_of_birth"]).ToString("yyyy-MM-dd"),-12} {reader["gender"],-8} {reader["phone"],-15}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        static void SearchPatient()
        {
            Console.Clear();
            Console.WriteLine("=== SEARCH PATIENT ===");
            Console.Write("Enter patient ID or last name: ");
            string search = Console.ReadLine();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM patients WHERE patient_id = @search OR last_name LIKE @searchLike";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", search);
                    cmd.Parameters.AddWithValue("@searchLike", $"%{search}%");
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Console.WriteLine($"\nID: {reader["patient_id"]}");
                        Console.WriteLine($"Name: {reader["first_name"]} {reader["last_name"]}");
                        Console.WriteLine($"DOB: {Convert.ToDateTime(reader["date_of_birth"]).ToString("yyyy-MM-dd")}");
                        Console.WriteLine($"Gender: {reader["gender"]}");
                        Console.WriteLine($"Phone: {reader["phone"]}");
                        Console.WriteLine($"Email: {reader["email"]}");
                        Console.WriteLine($"Address: {reader["address"]}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        static void UpdatePatient()
        {
            Console.Clear();
            Console.WriteLine("=== UPDATE PATIENT ===");
            Console.Write("Enter patient ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("New Phone: ");
            string phone = Console.ReadLine();
            Console.Write("New Email: ");
            string email = Console.ReadLine();
            Console.Write("New Address: ");
            string address = Console.ReadLine();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE patients SET phone=@phone, email=@email, address=@address WHERE patient_id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine(rows > 0 ? "\nPatient updated!" : "\nPatient not found!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        static void DeletePatient()
        {
            Console.Clear();
            Console.WriteLine("=== DELETE PATIENT ===");
            Console.Write("Enter patient ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Confirm deletion (yes/no): ");
            string confirm = Console.ReadLine();

            if (confirm.ToLower() != "yes")
            {
                Console.WriteLine("Deletion cancelled.");
                Console.ReadKey();
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM patients WHERE patient_id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine(rows > 0 ? "\nPatient deleted!" : "\nPatient not found!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        static void DoctorMenu()
        {
            Console.Clear();
            Console.WriteLine("=== DOCTOR MANAGEMENT ===");
            Console.WriteLine("1. Add Doctor");
            Console.WriteLine("2. View All Doctors");
            Console.WriteLine("3. Back");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddDoctor();
                    break;
                case "2":
                    ViewAllDoctors();
                    break;
                case "3":
                    return;
            }
        }

        static void AddDoctor()
        {
            Console.Clear();
            Console.WriteLine("=== ADD DOCTOR ===");
            Console.Write("First Name: ");
            string firstName = Console.ReadLine();
            Console.Write("Last Name: ");
            string lastName = Console.ReadLine();
            Console.Write("Specialization: ");
            string specialization = Console.ReadLine();
            Console.Write("Phone: ");
            string phone = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"INSERT INTO doctors (first_name, last_name, specialization, phone, email) 
                                   VALUES (@fn, @ln, @spec, @phone, @email)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fn", firstName);
                    cmd.Parameters.AddWithValue("@ln", lastName);
                    cmd.Parameters.AddWithValue("@spec", specialization);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@email", email);

                    cmd.ExecuteNonQuery();
                    Console.WriteLine("\nDoctor added successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        static void ViewAllDoctors()
        {
            Console.Clear();
            Console.WriteLine("=== ALL DOCTORS ===");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM doctors ORDER BY doctor_id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    Console.WriteLine($"{"ID",-5} {"Name",-25} {"Specialization",-20} {"Phone",-15}");
                    Console.WriteLine(new string('-', 70));

                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["doctor_id"],-5} {reader["first_name"] + " " + reader["last_name"],-25} {reader["specialization"],-20} {reader["phone"],-15}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        static void AppointmentMenu()
        {
            Console.Clear();
            Console.WriteLine("=== APPOINTMENT MANAGEMENT ===");
            Console.WriteLine("1. Book Appointment");
            Console.WriteLine("2. View Appointments");
            Console.WriteLine("3. Cancel Appointment");
            Console.WriteLine("4. Back");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BookAppointment();
                    break;
                case "2":
                    ViewAppointments();
                    break;
                case "3":
                    CancelAppointment();
                    break;
                case "4":
                    return;
            }
        }

        static void BookAppointment()
        {
            Console.Clear();
            Console.WriteLine("=== BOOK APPOINTMENT ===");
            Console.Write("Patient ID: ");
            int patientId = int.Parse(Console.ReadLine());
            Console.Write("Doctor ID: ");
            int doctorId = int.Parse(Console.ReadLine());
            Console.Write("Appointment Date (YYYY-MM-DD): ");
            string date = Console.ReadLine();
            Console.Write("Appointment Time (HH:MM): ");
            string time = Console.ReadLine();
            Console.Write("Reason: ");
            string reason = Console.ReadLine();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"INSERT INTO appointments (patient_id, doctor_id, appointment_date, appointment_time, reason, status) 
                                   VALUES (@pid, @did, @date, @time, @reason, 'Scheduled')";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@pid", patientId);
                    cmd.Parameters.AddWithValue("@did", doctorId);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@time", time);
                    cmd.Parameters.AddWithValue("@reason", reason);

                    cmd.ExecuteNonQuery();
                    Console.WriteLine("\nAppointment booked successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        static void ViewAppointments()
        {
            Console.Clear();
            Console.WriteLine("=== VIEW APPOINTMENTS ===");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT a.appointment_id, 
                                   CONCAT(p.first_name, ' ', p.last_name) AS patient_name,
                                   CONCAT(d.first_name, ' ', d.last_name) AS doctor_name,
                                   a.appointment_date, a.appointment_time, a.status
                                   FROM appointments a
                                   JOIN patients p ON a.patient_id = p.patient_id
                                   JOIN doctors d ON a.doctor_id = d.doctor_id
                                   ORDER BY a.appointment_date DESC, a.appointment_time DESC";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    Console.WriteLine($"{"ID",-5} {"Patient",-20} {"Doctor",-20} {"Date",-12} {"Time",-8} {"Status",-12}");
                    Console.WriteLine(new string('-', 85));

                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["appointment_id"],-5} {reader["patient_name"],-20} {reader["doctor_name"],-20} {Convert.ToDateTime(reader["appointment_date"]).ToString("yyyy-MM-dd"),-12} {reader["appointment_time"],-8} {reader["status"],-12}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        static void CancelAppointment()
        {
            Console.Clear();
            Console.WriteLine("=== CANCEL APPOINTMENT ===");
            Console.Write("Enter appointment ID: ");
            int id = int.Parse(Console.ReadLine());

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE appointments SET status='Cancelled' WHERE appointment_id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine(rows > 0 ? "\nAppointment cancelled!" : "\nAppointment not found!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        static void MedicalRecordMenu()
        {
            Console.Clear();
            Console.WriteLine("=== MEDICAL RECORDS ===");
            Console.WriteLine("1. Add Medical Record");
            Console.WriteLine("2. View Patient Records");
            Console.WriteLine("3. Back");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddMedicalRecord();
                    break;
                case "2":
                    ViewMedicalRecords();
                    break;
                case "3":
                    return;
            }
        }

        static void AddMedicalRecord()
        {
            Console.Clear();
            Console.WriteLine("=== ADD MEDICAL RECORD ===");
            Console.Write("Patient ID: ");
            int patientId = int.Parse(Console.ReadLine());
            Console.Write("Doctor ID: ");
            int doctorId = int.Parse(Console.ReadLine());
            Console.Write("Diagnosis: ");
            string diagnosis = Console.ReadLine();
            Console.Write("Prescription: ");
            string prescription = Console.ReadLine();
            Console.Write("Notes: ");
            string notes = Console.ReadLine();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"INSERT INTO medical_records (patient_id, doctor_id, diagnosis, prescription, notes) 
                                   VALUES (@pid, @did, @diag, @presc, @notes)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@pid", patientId);
                    cmd.Parameters.AddWithValue("@did", doctorId);
                    cmd.Parameters.AddWithValue("@diag", diagnosis);
                    cmd.Parameters.AddWithValue("@presc", prescription);
                    cmd.Parameters.AddWithValue("@notes", notes);

                    cmd.ExecuteNonQuery();
                    Console.WriteLine("\nMedical record added successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        static void ViewMedicalRecords()
        {
            Console.Clear();
            Console.WriteLine("=== VIEW MEDICAL RECORDS ===");
            Console.Write("Enter patient ID: ");
            int patientId = int.Parse(Console.ReadLine());

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT mr.record_id, mr.record_date,
                                   CONCAT(d.first_name, ' ', d.last_name) AS doctor_name,
                                   mr.diagnosis, mr.prescription, mr.notes
                                   FROM medical_records mr
                                   JOIN doctors d ON mr.doctor_id = d.doctor_id
                                   WHERE mr.patient_id = @pid
                                   ORDER BY mr.record_date DESC";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@pid", patientId);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Console.WriteLine($"\n--- Record ID: {reader["record_id"]} ---");
                        Console.WriteLine($"Date: {Convert.ToDateTime(reader["record_date"]).ToString("yyyy-MM-dd HH:mm")}");
                        Console.WriteLine($"Doctor: {reader["doctor_name"]}");
                        Console.WriteLine($"Diagnosis: {reader["diagnosis"]}");
                        Console.WriteLine($"Prescription: {reader["prescription"]}");
                        Console.WriteLine($"Notes: {reader["notes"]}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        static void ReportsMenu()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTS ===");
            Console.WriteLine("1. Total Patients");
            Console.WriteLine("2. Total Doctors by Specialization");
            Console.WriteLine("3. Appointments This Month");
            Console.WriteLine("4. Back");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    TotalPatients();
                    break;
                case "2":
                    DoctorsBySpecialization();
                    break;
                case "3":
                    AppointmentsThisMonth();
                    break;
                case "4":
                    return;
            }
        }

        static void TotalPatients()
        {
            Console.Clear();
            Console.WriteLine("=== TOTAL PATIENTS ===");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM patients";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    Console.WriteLine($"\nTotal Patients: {count}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        static void DoctorsBySpecialization()
        {
            Console.Clear();
            Console.WriteLine("=== DOCTORS BY SPECIALIZATION ===");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT specialization, COUNT(*) as count FROM doctors GROUP BY specialization";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    Console.WriteLine($"{"Specialization",-25} {"Count",-10}");
                    Console.WriteLine(new string('-', 35));

                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["specialization"],-25} {reader["count"],-10}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }

        static void AppointmentsThisMonth()
        {
            Console.Clear();
            Console.WriteLine("=== APPOINTMENTS THIS MONTH ===");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT COUNT(*) FROM appointments 
                                   WHERE MONTH(appointment_date) = MONTH(CURDATE()) 
                                   AND YEAR(appointment_date) = YEAR(CURDATE())";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    Console.WriteLine($"\nAppointments This Month: {count}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }
            }
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }
    }
}

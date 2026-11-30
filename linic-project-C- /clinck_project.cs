using System;
using System.Linq;

namespace ClinicProject
{
    class Program
    {
        static void Main(string[] args)
        {
            int max_patients = 100;
            string[] patient_names = new string[max_patients];
            int[] VisitTypes = new int[max_patients];
            int[] VisitCategories = new int[max_patients];
            double[] patient_fees = new double[max_patients];
            string[] appointment_dates = new string[max_patients];

            int patient_counter = Register_Patient(patient_names, VisitTypes, VisitCategories, patient_fees, appointment_dates);

            Show_Patients(patient_names, VisitTypes, VisitCategories, patient_counter, appointment_dates);

            Show_Clinic_Profits(VisitCategories, patient_fees, patient_counter);
        }

        static int Register_Patient(string[] patient_names, int[] VisitTypes, int[] VisitCategories, double[] patient_fees, string[] appointment_dates)
        {
            string register_end = "";
            int patient_counter = 0;

            string[] VisitCategories_options =
            {
                "1. Ophthalmology: Eyes and Vision.",
                "2. Otolaryngology (ENT): Nose, Ears, and Throat.",
                "3. Dermatology: Skin, Hair, and Nails.",
                "4. Cardiology: Heart and Blood Vessels.",
                "5. Orthopedics: Bones, Joints, and Muscles.",
                "6. Gastroenterology: Stomach, Digestion, and Liver.",
                "7. Urology: Kidneys and Bladder.",
                "8. Neurology: Brain and Nervous System.",
                "9. Pulmonology: Lungs and Breathing.",
                "10. Dentistry: Teeth and Gums."
            };

            string[] VisitTypes_options =
            {
                "1. Preventive/Well-Care: A routine visit to monitor health and provide immunizations or screenings.",
                "2. Acute Care: For a sudden symptom (e.g. a sore throat or injury).",
                "3. Chronic Disease: For the ongoing monitoring of long-term conditions, such as diabetes.",
                "4. Consultation: To request an expert's opinion regarding a specific patient issue."
            };

            while (register_end.ToLower().Replace(".", "") != "y")
            {
                bool valid_name = false;
                bool valid_visit_type = false;
                bool valid_Category = false;

                Console.WriteLine("Patient Registration Form.\nEnter Essential Patient Data");

                while (!valid_name)
                {
                    Console.Write("\nFull Name (Maximum of 50 Characters): ");
                    patient_names[patient_counter] = Console.ReadLine()!;

                    if (!string.IsNullOrWhiteSpace(patient_names[patient_counter]) &&
                        patient_names[patient_counter].Length <= 50 &&
                        patient_names[patient_counter].All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                    {
                        valid_name = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Input.");
                    }
                }

                Console.WriteLine("\nVisit Classification");
                for (int i = 0; i < VisitTypes_options.Length; i++)
                {
                    Console.WriteLine(VisitTypes_options[i]);
                }

                while (!valid_visit_type)
                {
                    Console.Write("\nEnter Visit Type (By number): ");
                    string Visit_input = Console.ReadLine()!;

                    if (int.TryParse(Visit_input, out VisitTypes[patient_counter]))
                    {
                        if (VisitTypes[patient_counter] < 5 && VisitTypes[patient_counter] > 0)
                        {
                            valid_visit_type = true;
                        }
                        else
                        {
                            Console.WriteLine("Invalid Input.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Input.");
                    }
                }

                Console.WriteLine("\nClinical Category");
                for (int i = 0; i < VisitCategories_options.Length; i++)
                {
                    Console.WriteLine(VisitCategories_options[i]);
                }

                while (!valid_Category)
                {
                    Console.Write("\nEnter Category (By Number): ");
                    string visit_category_input = Console.ReadLine()!;

                    if (int.TryParse(visit_category_input, out VisitCategories[patient_counter]))
                    {
                        if (VisitCategories[patient_counter] <= 10 && VisitCategories[patient_counter] > 0)
                        {
                            valid_Category = true;
                        }
                        else
                        {
                            Console.WriteLine("Invalid Input.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Input.");
                    }
                }

                Console.Write("Enter Appointment Date (e.g. 12-03-2026 14:30): ");
                appointment_dates[patient_counter] = Console.ReadLine()!;

                ++patient_counter;

                double fees = calculatefees();
                patient_fees[patient_counter - 1] = fees;

                Console.WriteLine("Patient Fees = " + fees);
                Console.WriteLine($"Patient #{patient_counter} registered successfully!");

                Console.Write("End registrations? (y/n): ");
                register_end = Console.ReadLine()!;
            }

            return patient_counter;
        }

        static double calculatefees()
        {
            Console.WriteLine("\nSelect appointment type:");
            Console.WriteLine("1: Check-up");
            Console.WriteLine("2: Consultation");
            Console.WriteLine("3: Urgent");

            int appointmenttype = int.Parse(Console.ReadLine()!);
            double fees = 0;

            if (appointmenttype == 1)
            {
                fees = 200;
            }
            else if (appointmenttype == 2)
            {
                fees = 300;
            }
            else if (appointmenttype == 3)
            {
                fees = 500;
            }

            Console.WriteLine("VIP check (yes or no):");
            string vip = Console.ReadLine()!;

            if (vip.ToLower() == "yes")
            {
                fees = fees * 0.5;
                Console.WriteLine("There is a discount");
            }

            return fees;
        }

        static void Show_Patients(string[] patient_names, int[] VisitTypes, int[] VisitCategories, int patient_counter, string[] appointment_dates)
        {
            Console.WriteLine("\nThe patients list =");
            for (int i = 0; i < patient_counter; i++)
            {
                Console.WriteLine("Patient #" + (i + 1));
                Console.WriteLine("Name: " + patient_names[i]);
                Console.WriteLine("Visit Type: " + VisitTypes[i]);
                Console.WriteLine("Category: " + VisitCategories[i]);
                Console.WriteLine("Appointment Date: " + appointment_dates[i]);
                Console.WriteLine("--------------------------------");
            }
        }

        static void Show_Clinic_Profits(int[] VisitCategories, double[] patient_fees, int patient_counter)
        {
            double total_profit = 0;
            double[] category_profits = new double[10];

            for (int i = 0; i < patient_counter; i++)
            {
                int category_index = VisitCategories[i] - 1;
                category_profits[category_index] += patient_fees[i];
                total_profit += patient_fees[i];
            }

            Console.WriteLine("\nClinic Total Profit = " + total_profit + " EGP");

            string[] category_names =
            {
                "Ophthalmology",
                "ENT",
                "Dermatology",
                "Cardiology",
                "Orthopedics",
                "Gastroenterology",
                "Urology",
                "Neurology",
                "Pulmonology",
                "Dentistry"
            };

            for (int i = 0; i < category_profits.Length; i++)
            {
                Console.WriteLine($"{category_names[i]} Profit = {category_profits[i]} EGP");
            }
        }
    }
}

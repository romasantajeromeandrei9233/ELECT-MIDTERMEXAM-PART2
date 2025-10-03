using System;
using System.Collections.Generic;

namespace HOA_Management
{
    // Household class definition
    class Household
    {
        public string HouseNumber { get; set; }
        public string OwnerName { get; set; }
        public int NumberOfResidents { get; set; }
        public string ContactNumber { get; set; }
    }

    class Program
    {
        // List to store all households
        static List<Household> households = new List<Household>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("Homeowners Association Management System");
                Console.WriteLine("1. Add New Household");
                Console.WriteLine("2. View All Households");
                Console.WriteLine("3. Search Household by House Number");
                Console.WriteLine("4. Display Total Number of Households");
                Console.WriteLine("5. Display Total Number of Residents");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddHousehold();
                        break;
                    case "2":
                        ViewAllHouseholds();
                        break;
                    case "3":
                        SearchHouseholdByNumber();
                        break;
                    case "4":
                        DisplayTotalHouseholds();
                        break;
                    case "5":
                        DisplayTotalResidents();
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("Exiting program. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void AddHousehold()
        {
            Console.Write("Enter House Number: ");
            string houseNumber = Console.ReadLine();

            Console.Write("Enter Owner Name: ");
            string ownerName = Console.ReadLine();

            Console.Write("Enter Number of Residents: ");
            int numberOfResidents;
            while (!int.TryParse(Console.ReadLine(), out numberOfResidents) || numberOfResidents < 0)
            {
                Console.Write("Invalid input. Enter a valid number of residents: ");
            }

            string contactNumber;
            while (true)
            {
                Console.Write("Enter Contact Number (11 digits): ");
                contactNumber = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(contactNumber) &&
                    contactNumber.Length == 11 &&
                    long.TryParse(contactNumber, out _))
                {
                    break; // Valid input
                }
                else
                {
                    Console.WriteLine("Invalid phone number. It should be exactly 11 digits (e.g., 09123456789).");
                }
            }


            households.Add(new Household
            {
                HouseNumber = houseNumber,
                OwnerName = ownerName,
                NumberOfResidents = numberOfResidents,
                ContactNumber = contactNumber
            });

            Console.WriteLine("Household added successfully!");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }

        static void ViewAllHouseholds()
        {
            Console.WriteLine("\n--- All Registered Households ---");

            if (households.Count == 0)
            {
                Console.WriteLine("No households found.");
            }
            else
            {
                foreach (var household in households)
                {
                    DisplayHouseholdInfo(household);
                }
            }

            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }

        static void SearchHouseholdByNumber()
        {
            Console.Write("Enter House Number to search: ");
            string searchNumber = Console.ReadLine();

            var household = households.Find(h => h.HouseNumber.Equals(searchNumber, StringComparison.OrdinalIgnoreCase));

            if (household != null)
            {
                DisplayHouseholdInfo(household);
            }
            else
            {
                Console.WriteLine("Household not found.");
            }

            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }

        static void DisplayTotalHouseholds()
        {
            Console.WriteLine($"Total Households: {households.Count}");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }

        static void DisplayTotalResidents()
        {
            int totalResidents = 0;
            foreach (var household in households)
            {
                totalResidents += household.NumberOfResidents;
            }

            Console.WriteLine($"Total Number of Residents: {totalResidents}");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
        }

        static void DisplayHouseholdInfo(Household h)
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"House Number     : {h.HouseNumber}");
            Console.WriteLine($"Owner Name       : {h.OwnerName}");
            Console.WriteLine($"Residents        : {h.NumberOfResidents}");
            Console.WriteLine($"Contact Number   : {h.ContactNumber}");
            Console.WriteLine("-----------------------------------");
        }
    }
}

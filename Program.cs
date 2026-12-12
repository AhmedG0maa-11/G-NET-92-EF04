using Microsoft.EntityFrameworkCore;
using static EF_Assignment_04.Enums;

namespace EF_Assignment_04
{
    internal class Program
    {
        static void Main()
        {
            using var context = new AppDbContext();
            SeedInitialData(context);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("        National Bank Management        ");
                Console.WriteLine("========================================");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.Write("\nEnter choice: ");

                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        AddNewCustomer(context);
                        Pause();
                        break;
                    case "2":
                        OpenNewAccountForCustomer(context);
                        Pause();
                        break;
                    case "3":
                        UpdateAccountStatus(context);
                        Pause();
                        break;
                    case "4":
                        RemoveAccountFromCustomer(context);
                        Pause();
                        break;
                    case "5":
                        ListAllCustomersWithAccounts(context);
                        Pause();
                        break;
                    case "0":
                        Console.WriteLine("Closing connection and exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number between 0 and 5.");
                        Pause();
                        break;
                }
            }
        }

        static void SeedInitialData(AppDbContext context)
        {
            if (!context.Branches.Any())
            {
                var branches = new List<Branch>
                {
                    new()
                    {
                        Code = "CAI-01",
                        Name = "Cairo Branch",
                        Address = "Tahrir Square, Cairo",
                        PhoneNumber = "022550011"
                    },
                    new()
                    {
                        Code = "ALX-01",
                        Name = "Alexandria Branch",
                        Address = "Corniche Road, Alexandria",
                        PhoneNumber = "033880022"
                    }
                };
                context.Branches.AddRange(branches);
                context.SaveChanges();
            }

            if (!context.Managers.Any())
            {
                var managers = new List<Manager>
                {
                    new()
                    {
                        FullName = "Khaled Mansour",
                        Email = "khaled.mansour@nbg.eg",
                        PhoneNumber = "01001112223",
                        HireDate = new DateTime(2019, 3, 15),
                        BranchCode = "CAI-01"
                    },
                    new()
                    {
                        FullName = "Nadia El-Sayed",
                        Email = "nadia.elsayed@nbg.eg",
                        PhoneNumber = "01004445556",
                        HireDate = new DateTime(2020, 7, 1),
                        BranchCode = "ALX-01"
                    }
                };
                context.Managers.AddRange(managers);
                context.SaveChanges();
            }
        }

        static void AddNewCustomer(AppDbContext context)
        {
            Console.WriteLine("\n--- Add New Customer ---");

            string fullName = ReadRequiredString("Full Name        : ");
            string nationalId = ReadRequiredString("National ID      : ");

            if (context.Customers.Any(c => c.NationalId == nationalId))
            {
                Console.WriteLine($"Error: A customer with National ID '{nationalId}' already exists.");
                return;
            }

            DateTime dob = ReadDateOnly("Date of Birth (yyyy-MM-dd): ");
            string email = ReadRequiredString("Email            : ");
            string phone = ReadRequiredString("Phone            : ");
            string address = ReadRequiredString("Address          : ");

            Console.WriteLine("Customer Type:");
            Console.WriteLine("  1) Individual");
            Console.WriteLine("  2) Business");
            int typeChoice = ReadIntInRange("Choice: ", 1, 2);
            CustomerType customerType = (CustomerType)typeChoice;

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
        }

        static void OpenNewAccountForCustomer(AppDbContext context)
        {
            Console.WriteLine("\n--- Open New Account ---");

            string accountNumber = ReadRequiredString("Account Number   : ");

            Console.WriteLine("Account Type:");
            Console.WriteLine("  1) Savings");
            Console.WriteLine("  2) Current");
            Console.WriteLine("  3) Business");
            int accTypeChoice = ReadIntInRange("Choice: ", 1, 3);
            AccountType accountType = (AccountType)accTypeChoice;

            string branchCode = ReadRequiredString("Branch Code      : ").ToUpper();
            int customerId = ReadPositiveInt("Customer Id      : ");

            Console.WriteLine("Ownership Role:");
            Console.WriteLine("  1) Primary");
            Console.WriteLine("  2) CoHolder");
            int roleChoice = ReadIntInRange("Choice: ", 1, 2);
            OwnershipType ownershipRole = (OwnershipType)roleChoice;

            Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

            var branch = context.Branches.FirstOrDefault(b => b.Code == branchCode);
            if (branch is null)
            {
                Console.WriteLine($"Error: Branch '{branchCode}' does not exist.");
                return;
            }

            var customer = context.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer is null)
            {
                Console.WriteLine($"Error: Customer #{customerId} does not exist.");
                return;
            }

            var existingAccount = context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
            if (existingAccount is null)
            {
                existingAccount = new Account
                {
                    AccountNumber = accountNumber,
                    AccountType = accountType,
                    CurrentBalance = 0m,
                    OpeningDate = DateTime.Now,
                    BranchCode = branchCode
                };
                context.Accounts.Add(existingAccount);
            }
            else
            {
                bool alreadyLinked = context.CustomerAccounts
                    .Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

                if (alreadyLinked)
                {
                    Console.WriteLine($"Error: Customer #{customerId} is already linked to account '{accountNumber}'.");
                    return;
                }
            }

            var link = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = ownershipRole,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            };

            context.CustomerAccounts.Add(link);
            context.SaveChanges();

            Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {ownershipRole} owner.");
        }

        static void UpdateAccountStatus(AppDbContext context)
        {
            Console.WriteLine("\n--- Update Account Status ---");

            string accountNumber = ReadRequiredString("Account Number   : ");
            int customerId = ReadPositiveInt("Customer Id      : ");

            var link = context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (link is null)
            {
                Console.WriteLine($"Error: No link found between Customer #{customerId} and Account '{accountNumber}'.");
                return;
            }

            Console.WriteLine($"Current Status: {link.AccountStatus}");
            Console.WriteLine("New Status:");
            Console.WriteLine("  1) Active");
            Console.WriteLine("  2) Closed");
            int statusChoice = ReadIntInRange("Choice: ", 1, 2);

            link.AccountStatus = (AccountStatus)statusChoice;
            context.SaveChanges();

            Console.WriteLine($"Status updated to {link.AccountStatus}.");
        }

        static void RemoveAccountFromCustomer(AppDbContext context)
        {
            Console.WriteLine("\n--- Remove Account From Customer ---");

            string accountNumber = ReadRequiredString("Account Number   : ");
            int customerId = ReadPositiveInt("Customer Id      : ");

            var link = context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (link is null)
            {
                Console.WriteLine($"Error: Customer #{customerId} is not linked to account '{accountNumber}'.");
                return;
            }

            context.CustomerAccounts.Remove(link);
            context.SaveChanges();
            Console.WriteLine("Ownership link deleted.");

            bool hasOtherOwners = context.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber);
            if (!hasOtherOwners)
            {
                var account = context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
                if (account is not null)
                {
                    context.Accounts.Remove(account);
                    context.SaveChanges();
                    Console.WriteLine($"That was the last owner — account '{accountNumber}' was also removed.");
                }
            }
        }

        static void ListAllCustomersWithAccounts(AppDbContext context)
        {
            Console.WriteLine("\n--- All Customers ---");

            var customers = context.Customers
                .AsNoTracking()
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .OrderBy(c => c.Id)
                .ToList();

            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found.");
                return;
            }

            foreach (var customer in customers)
            {
                Console.WriteLine($"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

                if (customer.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("   (no accounts)");
                    continue;
                }

                foreach (var ca in customer.CustomerAccounts)
                {
                    var acc = ca.Account;
                    Console.WriteLine(
                        $"   {acc.AccountNumber,-10} {acc.AccountType,-9} Balance: {acc.CurrentBalance,12:N2}   {ca.OwnershipType,-8} {ca.AccountStatus,-7} @{acc.Branch.Name}");
                }
            }
        }

        static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                    return value;

                Console.WriteLine("Invalid number. Please enter a valid positive integer.");
            }
        }

        static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Invalid choice. Please enter a number between {min} and {max}.");
            }
        }

        static DateTime ReadDateOnly(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
                    return date;

                Console.WriteLine("Invalid date format. Please use yyyy-MM-dd (e.g. 2000-01-25).");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey(true);
        }
    }
}

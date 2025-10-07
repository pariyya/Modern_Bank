using System;

namespace BankProject
{
    public enum AccountType
    {
        SAVING_ACC,
        SALARY_ACC,
        NRI
    }

    public enum LoanType
    {
        BUSINESS = 7000,
        STUDENT = 2000,
        MORTGAGE = 5000,
        MARRIAGE = 4000
    }

    public class Account
    {
        private string _name;
        private string _nationalCode;
        private string _city;
        private string _branchNumber;
        private double _balance;
        private AccountType _accountType;
        private int _accountScore;

        public Account(string name, string nationalCode, string city,
                      string branchNumber, double initialBalance, AccountType accountType)
        {
            _name = name;
            _nationalCode = nationalCode;
            _city = city;
            _branchNumber = branchNumber;
            _balance = initialBalance;
            _accountType = accountType;
            _accountScore = 0;
        }

        public string CheckAccountBalance()
        {
            double fee = 0;

            if (_accountType == AccountType.SAVING_ACC)
            {
                fee = 1;
            }
            else if (_accountType == AccountType.SALARY_ACC || _accountType == AccountType.NRI)
            {
                fee = 2;
            }

            if (_balance < fee)
            {
                return "You are Very Poor";
            }

            _balance -= fee;
            _accountScore += 10;
            return $"Your bank account balance: ${_balance:F2}";
        }

        public string Withdraw(double amount)
        {
            if (amount > 10000)
            {
                return "The Withdrawal Limit is $10000";
            }

            if (amount > _balance)
            {
                return "Your Account Balance is NOT Enough";
            }

            _balance -= amount;
            _accountScore += 20;
            return "Withdrawal Completed Successfully";
        }

        public string Deposit(double amount)
        {
            if (amount > 1000)
            {
                double penalty = _balance * 0.01;
                _balance -= penalty;
                return $"The Deposit Limit is $1000\nYour bank account balance: ${_balance:F2}";
            }

            _balance += amount;
            _accountScore += 30;
            return "Deposit was Made Successfully";
        }

        public double ProfitCalculation()
        {
            if (_accountType == AccountType.SAVING_ACC)
            {
                return _balance * 0.10;
            }
            else
            {
                return _balance * 0.02;
            }
        }

        public string LoanRequest(string name, string nationalCode, double loanAmount)
        {
            if (_name != name || _nationalCode != nationalCode)
            {
                return "Account Not Found";
            }

            if (_balance < (loanAmount / 2))
            {
                return "Your Credit is not Enough for This Loan";
            }

            if (_accountScore < 100)
            {
                return "You don't Have Enough Score";
            }

            if ((_accountType == AccountType.SAVING_ACC || _accountType == AccountType.SALARY_ACC)
                && loanAmount > 500)
            {
                return "Loan amount exceeds limit for your account type";
            }

            _balance += loanAmount;
            return "Loan Application Applied Successfully";
        }

        public string LoanRequest(string name, string nationalCode, LoanType loanType)
        {
            if (_name != name || _nationalCode != nationalCode)
            {
                return "Account Not Found";
            }

            double loanAmount = (double)loanType;
            _balance += loanAmount;
            return "Loan Application Applied Successfully";
        }

        public string Name => _name;
        public string NationalCode => _nationalCode;
        public string City => _city;
        public string BranchNumber => _branchNumber;
        public double Balance => _balance;
        public AccountType AccountType => _accountType;
        public int AccountScore => _accountScore;
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter name: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Enter national code: ");
                string nationalCode = Console.ReadLine() ?? "";

                Console.Write("Enter city: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Enter branch number: ");
                string branchNumber = Console.ReadLine() ?? "";

                Console.Write("Enter initial balance: ");
                double initialBalance = double.Parse(Console.ReadLine() ?? "0");

                Console.Write("Enter account type (1-SAVING_ACC, 2-SALARY_ACC, 3-NRI): ");
                int accountTypeChoice = int.Parse(Console.ReadLine() ?? "1");

                AccountType accountType = accountTypeChoice switch
                {
                    1 => AccountType.SAVING_ACC,
                    2 => AccountType.SALARY_ACC,
                    3 => AccountType.NRI,
                    _ => AccountType.SAVING_ACC
                };

                Account account = new Account(name, nationalCode, city, branchNumber, 
                                            initialBalance, accountType);

                Console.WriteLine($"Account created successfully! Account Score: {account.AccountScore}");

                while (true)
                {
                    Console.WriteLine("\n=== Bank Menu ===");
                    Console.WriteLine("1. Check Balance");
                    Console.WriteLine("2. Withdraw");
                    Console.WriteLine("3. Deposit");
                    Console.WriteLine("4. Calculate Profit");
                    Console.WriteLine("5. Request Loan (Amount)");
                    Console.WriteLine("6. Request Loan (Type)");
                    Console.WriteLine("7. Show Account Info");
                    Console.WriteLine("8. Exit");
                    Console.Write("Choose an option: ");

                    int choice = int.Parse(Console.ReadLine() ?? "0");

                    switch (choice)
                    {
                        case 1:
                            string balanceResult = account.CheckAccountBalance();
                            Console.WriteLine(balanceResult);
                            break;

                        case 2:
                            Console.Write("Enter withdrawal amount: ");
                            double withdrawAmount = double.Parse(Console.ReadLine() ?? "0");
                            string withdrawResult = account.Withdraw(withdrawAmount);
                            Console.WriteLine(withdrawResult);
                            break;

                        case 3:
                            Console.Write("Enter deposit amount: ");
                            double depositAmount = double.Parse(Console.ReadLine() ?? "0");
                            string depositResult = account.Deposit(depositAmount);
                            Console.WriteLine(depositResult);
                            break;

                        case 4:
                            double profit = account.ProfitCalculation();
                            Console.WriteLine($"Calculated profit: ${profit:F2}");
                            break;

                        case 5:
                            Console.Write("Enter name: ");
                            string loanName = Console.ReadLine() ?? "";
                            Console.Write("Enter national code: ");
                            string loanNationalCode = Console.ReadLine() ?? "";
                            Console.Write("Enter loan amount: ");
                            double loanAmount = double.Parse(Console.ReadLine() ?? "0");
                            string loanResult1 = account.LoanRequest(loanName, loanNationalCode, loanAmount);
                            Console.WriteLine(loanResult1);
                            break;

                        case 6:
                            Console.Write("Enter name: ");
                            string loanName2 = Console.ReadLine() ?? "";
                            Console.Write("Enter national code: ");
                            string loanNationalCode2 = Console.ReadLine() ?? "";
                            Console.Write("Enter loan type (1-BUSINESS, 2-STUDENT, 3-MORTGAGE, 4-MARRIAGE): ");
                            int loanTypeChoice = int.Parse(Console.ReadLine() ?? "1");

                            LoanType loanType = loanTypeChoice switch
                            {
                                1 => LoanType.BUSINESS,
                                2 => LoanType.STUDENT,
                                3 => LoanType.MORTGAGE,
                                4 => LoanType.MARRIAGE,
                                _ => LoanType.BUSINESS
                            };

                            string loanResult2 = account.LoanRequest(loanName2, loanNationalCode2, loanType);
                            Console.WriteLine(loanResult2);
                            break;

                        case 7:
                            Console.WriteLine($"Account Information:");
                            Console.WriteLine($"Name: {account.Name}");
                            Console.WriteLine($"National Code: {account.NationalCode}");
                            Console.WriteLine($"City: {account.City}");
                            Console.WriteLine($"Branch: {account.BranchNumber}");
                            Console.WriteLine($"Balance: ${account.Balance:F2}");
                            Console.WriteLine($"Account Type: {account.AccountType}");
                            Console.WriteLine($"Account Score: {account.AccountScore}");
                            break;

                        case 8:
                            Console.WriteLine("Thank you for using our bank!");
                            return;

                        default:
                            Console.WriteLine("Invalid option! Please choose 1-8.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}
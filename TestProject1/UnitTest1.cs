using Xunit;
using System;

public class BankTests
{
    [Fact]
    public void Withdraw_InsufficientBalance()
    {
        var a = new Account("pariya", "43234563", "shahrood", "899", 100, AccountType.SALARY_ACC);
        var result = a.Withdraw(101);
        Assert.Equal("Your Account Balance is NOT Enough", result);
    }

    [Fact]
    public void Withdraw_Success()
    {
        var account = new Account("pariya", "43234563", "shahrood", "899", 1000, AccountType.SALARY_ACC);
        var result = account.Withdraw(500);
        Assert.Equal("Withdrawal Completed Successfully", result);
    }

    [Fact]
    public void Withdraw_LimitExceeded()
    {
        var account = new Account("pariya", "43234563", "shahrood", "899", 15000, AccountType.SALARY_ACC);
        var result = account.Withdraw(15000);
        Assert.Equal("The Withdrawal Limit is $10000", result);
    }

    [Fact]
    public void Deposit_Success()
    {
        var account = new Account("pariya", "43234563", "shahrood", "900", 1000, AccountType.SALARY_ACC);
        var result = account.Deposit(500);
        Assert.Equal("Deposit was Made Successfully", result);
    }

    [Fact]
    public void Deposit_LimitExceeded()
    {
        var account = new Account("pariya", "43234563", "shahrood", "899", 1000, AccountType.SALARY_ACC);
        var result = account.Deposit(1500);
        Assert.Contains("The Deposit Limit is $1000", result);
    }

    [Fact]
    public void CheckBalance_Success()
    {
        var account = new Account("pariya", "43234563", "shahrood", "899", 100, AccountType.SAVING_ACC);
        var result = account.CheckAccountBalance();
        Assert.Contains("$99.00", result);
    }

    [Fact]
    public void CheckBalance_Poor()
    {
        var account = new Account("pariya", "43234563", "shahrood", "899", 0.5, AccountType.SALARY_ACC);
        var result = account.CheckAccountBalance();
        Assert.Equal("You are Very Poor", result);
    }
}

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
    private string name;
    private string nationalCode;
    private string city;
    private string branchNumber;
    private double balance;
    private AccountType accountType;
    private int accountScore;

    public Account(string name, string nationalCode, string city,
                  string branchNumber, double initialBalance, AccountType accountType)
    {
        this.name = name;
        this.nationalCode = nationalCode;
        this.city = city;
        this.branchNumber = branchNumber;
        this.balance = initialBalance;
        this.accountType = accountType;
        this.accountScore = 0;
    }

    public string CheckAccountBalance()
    {
        double fee = 0;

        if (accountType == AccountType.SAVING_ACC)
        {
            fee = 1;
        }
        else if (accountType == AccountType.SALARY_ACC || accountType == AccountType.NRI)
        {
            fee = 2;
        }

        if (balance < fee)
        {
            return "You are Very Poor";
        }

        balance -= fee;
        accountScore += 10;
        return $"Your bank account balance: ${balance:F2}";
    }

    public string Withdraw(double amount)
    {
        if (amount > 10000)
        {
            return "The Withdrawal Limit is $10000";
        }

        if (amount > balance)
        {
            return "Your Account Balance is NOT Enough";
        }

        balance -= amount;
        accountScore += 20;
        return "Withdrawal Completed Successfully";
    }

    public string Deposit(double amount)
    {
        if (amount > 1000)
        {
            double penalty = balance * 0.01;
            balance -= penalty;
            return $"The Deposit Limit is $1000Your bank account balance: ${balance:F2}";
        }

        balance += amount;
        accountScore += 30;
        return "Deposit was Made Successfully";
    }

    public string Name => name;
    public string NationalCode => nationalCode;
    public string City => city;
    public string BranchNumber => branchNumber;
    public double Balance => balance;
    public AccountType AccountType => accountType;
    public int AccountScore => accountScore;
}
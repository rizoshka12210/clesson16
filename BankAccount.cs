public class BankAccount
{
    public int AccountNumber{get;set;}
    private decimal Balance{get;set;}
    public string? Owner{get;set;}
    public BankAccount(int accountnumber, decimal balance,string owner)
    {
        AccountNumber = accountnumber;
        Balance = balance;
        Owner = owner;
    }
    public void TopUp(decimal amount)
    {
        Balance+=amount;
    }
    public void Withdraw(decimal amount)
    {
        Balance-=amount;
    }
    public void PrintStatement()
    {
        Console.WriteLine($"Владелец: {Owner}");
        Console.WriteLine($"Номер счета: {AccountNumber}");
        Console.WriteLine($"Баланс: {Balance}");
    }
}
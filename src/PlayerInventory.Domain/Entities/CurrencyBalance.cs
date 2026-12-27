using PlayerInventory.Domain.Errors;

namespace PlayerInventory.Domain.Entities;

public class CurrencyBalance
{
    public Guid PlayerId { get; set; }
    public Guid CurrencyId { get; set; }
    public int Amount { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    
    public void Credit(int amount)
    {
        if (amount <= 0)
            throw CurrencyErrors.InvalidAmount(amount);
        
        if (amount > int.MaxValue - Amount)
            throw CurrencyErrors.MaxBalanceExceeded(int.MaxValue);
        
        Amount += amount;
    }

    public void Debit(int amount)
    {
        if (amount <= 0)
            throw CurrencyErrors.InvalidAmount(amount);

        if (amount > Amount)
            throw CurrencyErrors.InsufficientFunds(Amount, amount);
        
        Amount -= amount;
    }
}
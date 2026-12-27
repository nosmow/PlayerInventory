using PlayerInventory.Domain.Entities;
using PlayerInventory.Domain.Exceptions;

namespace PlayerInventory.UnitTests.Domain;

public class CurrencyBalanceTests
{
    private static CurrencyBalance CreateBalance(int amount = 0)
    {
        var balance = new CurrencyBalance();
        if (amount > 0)
            balance.Credit(amount);
        return balance;
    }

    [Fact]
    public void NewBalance_StartsAtZero()
        => Assert.Equal(0, new CurrencyBalance().Amount);

    [Fact]
    public void Credit_ValidAmounts_Accumulate()
    {
        var balance = CreateBalance(100);

        balance.Credit(50);

        Assert.Equal(150, balance.Amount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Credit_NonPositiveAmount_ThrowsAndKeepsBalance(int amount)
    {
        var balance = CreateBalance(100);

        var ex = Assert.Throws<DomainException>(() => balance.Credit(amount));

        Assert.Equal("CURRENCY_INVALID_AMOUNT", ex.Code);
        Assert.Equal(ErrorType.Validation, ex.ErrorType);
        Assert.Equal(100, balance.Amount);
    }

    [Fact]
    public void Credit_UpToIntMaxValue_Succeeds()
    {
        var balance = CreateBalance(int.MaxValue - 1);

        balance.Credit(1);

        Assert.Equal(int.MaxValue, balance.Amount);
    }

    [Fact]
    public void Credit_BeyondIntMaxValue_ThrowsAndKeepsBalance()
    {
        var balance = CreateBalance(int.MaxValue);

        var ex = Assert.Throws<DomainException>(() => balance.Credit(1));

        Assert.Equal("CURRENCY_MAX_BALANCE_EXCEEDED", ex.Code);
        Assert.Equal(ErrorType.Conflict, ex.ErrorType);
        Assert.Equal(int.MaxValue, balance.Amount);
    }

    [Theory]
    [InlineData(40, 60)]
    [InlineData(100, 0)]
    public void Debit_AvailableAmount_ReducesBalance(int amount, int expected)
    {
        var balance = CreateBalance(100);

        balance.Debit(amount);

        Assert.Equal(expected, balance.Amount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Debit_NonPositiveAmount_ThrowsAndKeepsBalance(int amount)
    {
        var balance = CreateBalance(100);

        var ex = Assert.Throws<DomainException>(() => balance.Debit(amount));

        Assert.Equal("CURRENCY_INVALID_AMOUNT", ex.Code);
        Assert.Equal(ErrorType.Validation, ex.ErrorType);
        Assert.Equal(100, balance.Amount);
    }

    [Fact]
    public void Debit_MoreThanAvailable_ThrowsAndKeepsBalance()
    {
        var balance = CreateBalance(100);

        var ex = Assert.Throws<DomainException>(() => balance.Debit(101));

        Assert.Equal("CURRENCY_INSUFFICIENT_FUNDS", ex.Code);
        Assert.Equal(ErrorType.Conflict, ex.ErrorType);
        Assert.Equal(100, balance.Amount);
    }
}

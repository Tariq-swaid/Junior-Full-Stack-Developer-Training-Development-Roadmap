namespace OrderAnalyticsEngine.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}

public class OrderNotFoundException : DomainException
{
    public OrderNotFoundException(int orderId)
        : base($"Order with ID #{orderId} was not found.")
    {
    }
}

public class InvalidOrderOperationException : DomainException
{
    public InvalidOrderOperationException(string message) : base(message)
    {
    }
}

public class InvalidPromoCodeException : DomainException
{
    public InvalidPromoCodeException(string promoCode)
        : base($"Invalid promo code: '{promoCode}'.")
    {
    }
}
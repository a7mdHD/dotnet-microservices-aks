namespace eCommerce.OrdersMicroservice.BusinessLogicLayer.DTO;

public record OrderResponse(Guid OrderID, Guid UserID, string? UserName, string? UserEmail, decimal TotalBill, DateTime OrderDate, List<OrderItemResponse> OrderItems)
{
  public OrderResponse() : this(default, default, default, default, default, default, default)
  {
  }
}


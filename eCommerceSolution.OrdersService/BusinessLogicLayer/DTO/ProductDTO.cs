namespace eCommerce.OrdersMicroservice.BusinessLogicLayer.DTO;

public record ProductDTO(Guid ProductID, string? ProductName, string? Category, decimal UnitPrice, int QuantityInStock);

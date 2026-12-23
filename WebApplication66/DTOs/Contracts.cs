namespace UserManagerShop.Api.DTOs;

public record CreateUserDto(string FullName, string Email, string Password, string Role = "Customer");
public record UpdateUserDto(string FullName, string Role, bool IsBlocked);

public record CreateCategoryDto(string Name);
public record CreateProductDto(string Name, decimal Price, int StockQuantity, int CategoryId);

public record OrderItemInputDto(int ProductId, int Quantity);
public record CreateOrderDto(Guid UserId, string ShippingAddress, List<OrderItemInputDto> Items);

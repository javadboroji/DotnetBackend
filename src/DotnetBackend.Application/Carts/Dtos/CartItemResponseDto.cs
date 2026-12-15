namespace DotnetBackend.Application.Carts.Dtos;

public sealed record CartItemResponseDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    bool IsProductActive)
{
    public decimal LineTotal => UnitPrice * Quantity;
}

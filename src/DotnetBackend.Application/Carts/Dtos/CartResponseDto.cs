namespace DotnetBackend.Application.Carts.Dtos;

public sealed record CartResponseDto(
    Guid Id,
    Guid UserId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    IReadOnlyList<CartItemResponseDto> Items)
{
    public decimal TotalPrice => Items.Sum(item => item.LineTotal);
}

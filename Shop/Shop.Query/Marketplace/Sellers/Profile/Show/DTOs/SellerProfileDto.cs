namespace Shop.Query.Marketplace.Sellers.Profile.Show.DTOs
{
    public sealed record SellerProfileDto(
        long Id,
        long UserId,
        string NationalCode,
        string ShopName,
        Shop.Domain.Marketplace.Sellers.Enums.SellerStatus Status);
}
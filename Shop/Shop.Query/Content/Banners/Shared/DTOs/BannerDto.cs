namespace Shop.Query.Content.Banners.Shared.DTOs
{
    public sealed record BannerDto(
        long Id,
        string ImageName,
        string Link,
        Shop.Domain.Content.Enums.BannerPosition Position);
}
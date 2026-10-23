namespace Shop.Infrastructure.Persistence
{
    public static class DatabaseTables
    {
        public static class OwnedUploads
        {
            public const string Schema = "security";
            public const string Name = "OwnedUploads";
            public static string QualifiedName => $"[{Schema}].[{Name}]";
        }

        public static class AccessSessions
        {
            public const string Schema = "security";
            public const string Name = "AccessSessions";
            public static string QualifiedName => $"[{Schema}].[{Name}]";
        }

        public static class UsedRefreshTokens
        {
            public const string Schema = "security";
            public const string Name = "UsedRefreshTokens";
            public static string QualifiedName => $"[{Schema}].[{Name}]";
        }

        public static class Addresses
        {
            public const string Schema = "user";
            public const string Name = "Addresses";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Authors
        {
            public const string Schema = "catalog";
            public const string Name = "Authors";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Banners
        {
            public const string? Schema = null;
            public const string Name = "Banners";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class BookAuthors
        {
            public const string Schema = "catalog";
            public const string Name = "BookAuthors";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class BookEditions
        {
            public const string Schema = "catalog";
            public const string Name = "BookEditions";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class BookImages
        {
            public const string Schema = "catalog";
            public const string Name = "BookImages";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class BookSpecifications
        {
            public const string Schema = "catalog";
            public const string Name = "BookSpecifications";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Books
        {
            public const string Schema = "catalog";
            public const string Name = "Books";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Categories
        {
            public const string Schema = "category";
            public const string Name = "Categories";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Cities
        {
            public const string Schema = "address";
            public const string Name = "Cities";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Comments
        {
            public const string Schema = "comment";
            public const string Name = "Comments";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Listings
        {
            public const string Schema = "seller";
            public const string Name = "Listings";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class OrderAddresses
        {
            public const string Schema = "order";
            public const string Name = "OrderAddresses";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class OrderItems
        {
            public const string Schema = "order";
            public const string Name = "OrderItems";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class OrderShipments
        {
            public const string Schema = "order";
            public const string Name = "OrderShipments";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Orders
        {
            public const string Schema = "order";
            public const string Name = "Orders";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class RolePermissions
        {
            public const string Schema = "role";
            public const string Name = "RolePermissions";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Roles
        {
            public const string Schema = "role";
            public const string Name = "Roles";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Sellers
        {
            public const string Schema = "seller";
            public const string Name = "Sellers";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Sliders
        {
            public const string? Schema = null;
            public const string Name = "Sliders";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class States
        {
            public const string Schema = "address";
            public const string Name = "States";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class StockReservations
        {
            public const string Schema = "seller";
            public const string Name = "StockReservations";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class UserRoles
        {
            public const string Schema = "user";
            public const string Name = "UserRoles";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Users
        {
            public const string Schema = "user";
            public const string Name = "Users";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class WalletAccounts
        {
            public const string Schema = "user";
            public const string Name = "WalletAccounts";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class WalletEntries
        {
            public const string Schema = "user";
            public const string Name = "WalletEntries";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class WishlistItems
        {
            public const string Schema = "user";
            public const string Name = "WishlistItems";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

        public static class Wishlists
        {
            public const string Schema = "user";
            public const string Name = "Wishlists";
            public static string QualifiedName => $"[{Schema ?? "dbo"}].[{Name}]";
        }

    }
}

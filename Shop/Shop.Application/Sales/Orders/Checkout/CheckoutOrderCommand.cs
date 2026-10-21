using Common.Application;

namespace Shop.Application.Sales.Orders.Checkout
{
    public record CheckoutOrderCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long OrderId { get; private set; }
        public long CityId { get; private set; }
        public string PostalCode { get; private set; }
        public string PostalAddress { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Name { get; private set; }
        public string Family { get; private set; }
        public string NationalCode { get; private set; }

        public CheckoutOrderCommand(
            long userId,
            long orderId,
            long cityId,
            string postalCode,
            string postalAddress,
            string phoneNumber,
            string name,
            string family,
            string nationalCode
        )
        {
            UserId = userId;
            OrderId = orderId;
            CityId = cityId;
            PostalCode = postalCode;
            PostalAddress = postalAddress;
            PhoneNumber = phoneNumber;
            Name = name;
            Family = family;
            NationalCode = nationalCode;
        }
    }
}
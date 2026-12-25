using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.ValueObjects
{
    public record ShippingAddress
    {
        public string City { get; private set; } = string.Empty;

        public string Street { get; private set; } = string.Empty;

        public string PostalCode { get; private set; } = string.Empty;

        private ShippingAddress()
        {
        }

        private ShippingAddress(string city, string street, string postalCode)
        {
            City = city;
            Street = street;
            PostalCode = postalCode;
        }

        public static ShippingAddress Create(string city, string street, string postalCode)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City is required.");

            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Street is required.");

            if (string.IsNullOrWhiteSpace(postalCode))
                throw new ArgumentException("Postal code is required.");

            return new ShippingAddress(city, street, postalCode);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.ValueObjects
{
    public record Address
    {
        public string City { get; private set; }

        public string Street { get; private set; }

        public string PostalCode { get; private set; }

        private Address()
        {
            City = string.Empty;
            Street = string.Empty;
            PostalCode = string.Empty;
        }

        private Address(string city, string street, string postalCode)
        {
            City = city;
            Street = street;
            PostalCode = postalCode;
        }

        public static Address Create(
            string city,
            string street,
            string postalCode)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City is required.");

            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Street is required.");

            if (string.IsNullOrWhiteSpace(postalCode))
                throw new ArgumentException("Postal code is required.");

            return new Address(city, street, postalCode);
        }
    }
}

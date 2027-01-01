using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Domain.Entities
{
    //چرا Propertyها private set هستند؟
    //چون نمی‌خواهیم هر قسمت از برنامه بتواند بدون رعایت قوانین تجاری، اطلاعات مشتری رو تغییر بده
    //مثلاً نمی‌خواهیم Application مستقیماً بنویسه: --> customer.Email = "new@email.com";
    public class Customer
    {
        //private readonly List<Address> _addresses = new List<Address>(); با پایینی یکیه در سی شارپ جدید اینجوریه
        private readonly List<Address> _addresses = [];
        //لیست فقط از داخل Customer قابل مدیریت است.

        public int Id { get; private set; }

        public string FirstName { get; private set; } = string.Empty;

        public string LastName { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public IReadOnlyCollection<Address> Addresses => _addresses.AsReadOnly();
        //بقیه برنامه می‌توانند آدرس‌ها را بخوانند، اما نمی‌توانند مستقیماً به آن‌ها آدرس اضافه کنند.

        private Customer()
        {
        }

        private Customer(string firstName, string lastName, string email)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
        }

        public static Customer Create(
            string firstName,
            string lastName,
            string email)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            return new Customer(firstName, lastName, email);
        }

        public void ChangeName(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required.");

            FirstName = firstName;
            LastName = lastName;
        }

        public void ChangeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            Email = email;
        }

        public void AddAddress(Address address)//تنها مسیر اضافه کردن آدرس به Customer است.
        {
            ArgumentNullException.ThrowIfNull(address);

            if (_addresses.Count >= 5)
                throw new InvalidOperationException("Maximum 5 addresses allowed.");

            _addresses.Add(address);
        }
        //این دو متد زیر واسه موقعی بود که Address را یک ValueObject گرقته بودیم
        //public void ChangeAddress(Address oldAddress, Address newAddress)
        //{
        //    ArgumentNullException.ThrowIfNull(oldAddress);
        //    ArgumentNullException.ThrowIfNull(newAddress);

        //    //var index = _addresses.IndexOf(oldAddress);

        //    //if (index == -1)
        //    //    throw new InvalidOperationException("Address not found.");

        //    //_addresses[index] = newAddress;
        //    _addresses.Remove(oldAddress);
        //    _addresses.Add(newAddress);
        //}
        //public void RemoveAddress(Address address)
        //{
        //    ArgumentNullException.ThrowIfNull(address);

        //    _addresses.Remove(address);
        //}
        public void ChangeAddress(int addressId, string city, string street, string postalCode)
        {
            var address = _addresses.FirstOrDefault(x => x.Id == addressId);

            if (address == null)
                throw new InvalidOperationException("Address not found.");

            address.Change(city, street, postalCode);
        }

        public void RemoveAddress(int addressId)
        {
            var address = _addresses.FirstOrDefault(x => x.Id == addressId);

            if (address == null)
                throw new InvalidOperationException("Address not found.");

            _addresses.Remove(address);
        }

        public Address? GetAddress(int addressId)
        {
            return _addresses.FirstOrDefault(x => x.Id == addressId);
        }
    }
}

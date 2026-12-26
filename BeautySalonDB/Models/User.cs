using BeautySalonDB.Enum;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonDB.Models
{
    public class User
    {
        public int Id { get; }
        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;
        public string PhoneNumber { get; private set; } = null!;
        public DateTime? BirthDate { get; private set; }
        public string? PasswordHash { get; private set; }
        public UserRole Role { get; private set; }

        public SalonWorker? SalonWorker { get; private set; }
        public Customer? Customer { get; private set; }

        private User() { }

        public static User CreateCustomer(string firstName, string lastName, string phoneNumber, DateTime? birthDate)
        {
            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                BirthDate = birthDate,
                Role = UserRole.Customer
            };

            user.Customer = Customer.CreateForUser(user);
            return user;
        }

        public static User CreateWorker(
            string firstName,
            string lastName,
            string phoneNumber,
            DateTime birthDate,
            int salonId,
            string position,
            IEnumerable<Service> services)
        {
            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                BirthDate = birthDate,
                Role = UserRole.Worker
            };
            user.SalonWorker = SalonWorker.CreateForUser(user, salonId, position, services);
            return user;
        }

        public void UpdateProfile(string firstName, string lastName, string phoneNumber, DateTime birthDate)
        {
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            BirthDate = birthDate;
        }

        public void SetPasswordHash(string passwordHash) => PasswordHash = passwordHash;
        public override string ToString()
        {
            return FirstName + " " + LastName;
        }
    }
}

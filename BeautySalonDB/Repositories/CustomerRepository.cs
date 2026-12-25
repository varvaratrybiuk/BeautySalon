using BeautySalonDB.Models;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonDB.Repositories;

public sealed class CustomerRepository(ApplicationConfig dbContext)
    : GenericRepository<Customer>(dbContext), ICustomerRepository
{

}

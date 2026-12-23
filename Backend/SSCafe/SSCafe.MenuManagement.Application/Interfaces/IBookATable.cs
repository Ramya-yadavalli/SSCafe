using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IBookATable
    {
        Task AddBookingAsync(BookATable booking);
    }
}

using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class BookATableService
    {
        private readonly IBookATable _bookATableRepository;

        public BookATableService(IBookATable bookATableRepository)
        {
            _bookATableRepository = bookATableRepository;
        }

        public async Task AddBookingAsync(BookATableDto bookingDto)
        {
            var booking = new BookATable
            {
                Name = bookingDto.Name,
                Email = bookingDto.Email,
                PhoneNumber = bookingDto.PhoneNumber,
                Message = bookingDto.Message
            };

            await _bookATableRepository.AddBookingAsync(booking);
        }
    }
}

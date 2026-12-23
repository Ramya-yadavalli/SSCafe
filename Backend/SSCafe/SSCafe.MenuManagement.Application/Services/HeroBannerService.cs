
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class HeroBannerService
    {
        private readonly IHeroBanner _heroBannerRepository;

        public HeroBannerService(IHeroBanner heroBannerRepository)
        {
            _heroBannerRepository = heroBannerRepository;
        }

        public async Task<List<HeroBannerDto>> GetAllHeroBannersAsync()
        {
            var banners = await _heroBannerRepository.GetAllHeroBannersAsync();

            return banners.Select(banner => new HeroBannerDto
            {
                Id = banner.Id,
                Title = banner.Title,
                Description = banner.Description,
                BgImagePath = banner.BgImagePath,
                ImagePath1 = banner.ImagePath1,
                ImagePath2 = banner.ImagePath2,
                ImagePath3 = banner.ImagePath3
            }).ToList();
        }

        public async Task<HeroBannerDto?> GetHeroBannerByIdAsync(int heroBannerId)
        {
            var banner =
                await _heroBannerRepository.GetHeroBannerByIdAsync(heroBannerId);

            if (banner == null) return null;

            return new HeroBannerDto
            {
                Id = banner.Id,
                Title = banner.Title,
                Description = banner.Description,
                BgImagePath = banner.BgImagePath,
                ImagePath1 = banner.ImagePath1,
                ImagePath2 = banner.ImagePath2,
                ImagePath3 = banner.ImagePath3
            };
        }

        public async Task AddHeroBannerAsync(HeroBannerDto bannerDto)
        {
            var banner = new HeroBanner
            {
                Title = bannerDto.Title,
                Description = bannerDto.Description,
                BgImagePath = bannerDto.BgImagePath,
                ImagePath1 = bannerDto.ImagePath1,
                ImagePath2 = bannerDto.ImagePath2,
                ImagePath3 = bannerDto.ImagePath3
            };

            await _heroBannerRepository.AddHeroBannerAsync(banner);
        }

        public async Task UpdateHeroBannerAsync(HeroBannerDto bannerDto)
        {
            var banner = new HeroBanner
            {
                Id = bannerDto.Id,
                Title = bannerDto.Title,
                Description = bannerDto.Description,
                BgImagePath = bannerDto.BgImagePath,
                ImagePath1 = bannerDto.ImagePath1,
                ImagePath2 = bannerDto.ImagePath2,
                ImagePath3 = bannerDto.ImagePath3
            };

            await _heroBannerRepository.UpdateHeroBannerAsync(banner);
        }

        public async Task DeleteHeroBannerAsync(int heroBannerId)
        {
            await _heroBannerRepository.DeleteHeroBannerAsync(heroBannerId);
        }
    }
}

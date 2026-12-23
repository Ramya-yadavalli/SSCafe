
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class AboutFeatureService
    {
        private readonly IAboutFeature _aboutFeatureRepository;

        public AboutFeatureService(IAboutFeature aboutFeatureRepository)
        {
            _aboutFeatureRepository = aboutFeatureRepository;
        }

        public async Task<List<AboutFeatureDto>> GetAllAboutFeaturesAsync()
        {
            var features =
                await _aboutFeatureRepository.GetAllAboutFeaturesAsync();

            return features.Select(feature => new AboutFeatureDto
            {
                Id = feature.Id,
                AboutId = feature.AboutId,
                ImagePath = feature.ImagePath,
                Title = feature.Title,
                Description = feature.Description
            }).ToList();
        }

        public async Task<AboutFeatureDto?> GetAboutFeatureByIdAsync(
            int aboutFeatureId)
        {
            var feature =
                await _aboutFeatureRepository.GetAboutFeatureByIdAsync(
                    aboutFeatureId);

            if (feature == null) return null;

            return new AboutFeatureDto
            {
                Id = feature.Id,
                AboutId = feature.AboutId,
                ImagePath = feature.ImagePath,
                Title = feature.Title,
                Description = feature.Description
            };
        }

        public async Task AddAboutFeatureAsync(AboutFeatureDto featureDto)
        {
            var feature = new AboutFeature
            {
                AboutId = featureDto.AboutId,
                ImagePath = featureDto.ImagePath,
                Title = featureDto.Title,
                Description = featureDto.Description
            };

            await _aboutFeatureRepository.AddAboutFeatureAsync(feature);
        }

        public async Task UpdateAboutFeatureAsync(AboutFeatureDto featureDto)
        {
            var feature = new AboutFeature
            {
                Id = featureDto.Id,
                AboutId = featureDto.AboutId,
                ImagePath = featureDto.ImagePath,
                Title = featureDto.Title,
                Description = featureDto.Description
            };

            await _aboutFeatureRepository.UpdateAboutFeatureAsync(feature);
        }

        public async Task DeleteAboutFeatureAsync(int aboutFeatureId)
        {
            await _aboutFeatureRepository.DeleteAboutFeatureAsync(
                aboutFeatureId);
        }
    }
}

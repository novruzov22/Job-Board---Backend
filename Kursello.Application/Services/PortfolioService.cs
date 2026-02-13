using AutoMapper;
using Kursello.Application.DTOs;
using Kursello.Application.Interfaces;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Common.Exceptions;

namespace Kursello.Application.Services
{
    public class PortfolioService : IPortfolioService
    {
        private readonly IMasterPortfolioRepository _portfolioRepository;
        private readonly IMasterRepository _masterRepository;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public PortfolioService(
            IMasterPortfolioRepository portfolioRepository,
            IMasterRepository masterRepository,
            IFileService fileService,
            IMapper mapper)
        {
            _portfolioRepository = portfolioRepository;
            _masterRepository = masterRepository;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<PortfolioItemDto?> GetPortfolioItemByIdAsync(int id)
        {
            var portfolioItem = await _portfolioRepository.GetByIdAsync(id);
            return _mapper.Map<PortfolioItemDto>(portfolioItem);
        }

        public async Task<IEnumerable<PortfolioItemDto>> GetMasterPortfolioAsync(int masterId)
        {
            var portfolioItems = await _portfolioRepository.GetByMasterIdAsync(masterId);
            return _mapper.Map<IEnumerable<PortfolioItemDto>>(portfolioItems);
        }

        public async Task<PortfolioItemDto> AddPortfolioItemAsync(int masterId, CreatePortfolioItemDto createPortfolioItemDto)
        {
            var master = await _masterRepository.GetByIdAsync(masterId);
            if (master == null)
                throw new NotFoundException("Master not found");

            var portfolioItem = _mapper.Map<MasterPortfolio>(createPortfolioItemDto);
            portfolioItem.MasterId = masterId;

            if (createPortfolioItemDto.Image != null)
            {
                portfolioItem.ImageUrl = await _fileService.SavePortfolioImageAsync(createPortfolioItemDto.Image);
            }

            await _portfolioRepository.AddAsync(portfolioItem);
            return _mapper.Map<PortfolioItemDto>(portfolioItem);
        }

        public async Task<PortfolioItemDto> UpdatePortfolioItemAsync(int itemId, UpdatePortfolioItemDto updatePortfolioItemDto)
        {
            var portfolioItem = await _portfolioRepository.GetByIdAsync(itemId);
            if (portfolioItem == null)
                throw new NotFoundException("Portfolio item not found");

            _mapper.Map(updatePortfolioItemDto, portfolioItem);

            if (updatePortfolioItemDto.Image != null)
            {
                // Delete old image
                if (!string.IsNullOrEmpty(portfolioItem.ImageUrl))
                {
                    await _fileService.DeleteFileAsync(portfolioItem.ImageUrl);
                }

                portfolioItem.ImageUrl = await _fileService.SavePortfolioImageAsync(updatePortfolioItemDto.Image);
            }

            await _portfolioRepository.UpdateAsync(portfolioItem);
            return _mapper.Map<PortfolioItemDto>(portfolioItem);
        }

        public async Task<bool> DeletePortfolioItemAsync(int itemId, int masterId)
        {
            var portfolioItem = await _portfolioRepository.GetByIdAsync(itemId);
            if (portfolioItem == null || portfolioItem.MasterId != masterId)
                return false;

            // Delete image file
            if (!string.IsNullOrEmpty(portfolioItem.ImageUrl))
            {
                await _fileService.DeleteFileAsync(portfolioItem.ImageUrl);
            }

            await _portfolioRepository.DeleteAsync(itemId);
            return true;
        }
    }
}
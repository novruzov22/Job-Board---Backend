using AutoMapper;
using Kursello.Application.DTOs;
using Kursello.Application.Interfaces;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Common.Exceptions;

namespace Kursello.Application.Services
{
    public class OrderResponseService : IOrderResponseService
    {
        private readonly IOrderResponseRepository _orderResponseRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;

        public OrderResponseService(
            IOrderResponseRepository orderResponseRepository,
            IOrderRepository orderRepository,
            IMapper mapper)
        {
            _orderResponseRepository = orderResponseRepository;
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<OrderResponseDto?> GetResponseByIdAsync(int id)
        {
            var response = await _orderResponseRepository.GetByIdAsync(id);
            return _mapper.Map<OrderResponseDto>(response);
        }

        public async Task<IEnumerable<OrderResponseDto>> GetOrderResponsesAsync(int orderId)
        {
            var responses = await _orderResponseRepository.GetByOrderIdAsync(orderId);
            return _mapper.Map<IEnumerable<OrderResponseDto>>(responses);
        }

        public async Task<IEnumerable<OrderResponseDto>> GetMasterResponsesAsync(int masterId)
        {
            var responses = await _orderResponseRepository.GetByMasterIdAsync(masterId);
            return _mapper.Map<IEnumerable<OrderResponseDto>>(responses);
        }

        public async Task<bool> WithdrawResponseAsync(int responseId, int masterId)
        {
            var response = await _orderResponseRepository.GetByIdAsync(responseId);
            if (response == null || response.MasterId != masterId)
                return false;

            var order = await _orderRepository.GetByIdAsync(response.OrderId);
            if (order == null || order.Status != OrderStatus.Open)
                return false;

            await _orderResponseRepository.DeleteAsync(responseId);
            return true;
        }
    }
}
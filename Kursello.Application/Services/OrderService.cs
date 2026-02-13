using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Kursello.Application.DTOs;
using Kursello.Application.Interfaces;
using Kursello.Domain.Entities;
using Kursello.Domain.Interfaces;
using Kursello.Common.Exceptions;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace Kursello.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderResponseRepository _orderResponseRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMasterRepository _masterRepository;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public OrderService(
            IOrderRepository orderRepository,
            IOrderResponseRepository orderResponseRepository,
            IUserRepository userRepository,
            IMasterRepository masterRepository,
            IFileService fileService,
            IMapper mapper)
        {
            _orderRepository = orderRepository;
            _orderResponseRepository = orderResponseRepository;
            _userRepository = userRepository;
            _masterRepository = masterRepository;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            return _mapper.Map<OrderDto>(order);
        }

        public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _orderRepository.GetByCustomerIdAsync(userId);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<IEnumerable<OrderDto>> GetOpenOrdersAsync()
        {
            var orders = await _orderRepository.GetOpenOrdersAsync();
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<IEnumerable<OrderDto>> GetMasterOrdersAsync(int masterId)
        {
            var orders = await _orderRepository.GetByMasterIdAsync(masterId);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<PagedResultDto<OrderDto>> SearchOrdersAsync(OrderSearchDto searchDto)
        {
            var orders = await _orderRepository.SearchAsync(
                searchDto.Title,
                searchDto.Status,
                searchDto.MaxBudget);

            var totalCount = orders.Count();
            var pagedOrders = orders
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToList();

            return new PagedResultDto<OrderDto>
            {
                Items = _mapper.Map<List<OrderDto>>(pagedOrders),
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<OrderDto> CreateOrderAsync(int customerId, CreateOrderDto createOrderDto)
        {
            var customer = await _userRepository.GetByIdAsync(customerId);
            if (customer == null)
                throw new NotFoundException("Customer not found");

            var order = _mapper.Map<Order>(createOrderDto);
            order.CustomerId = customerId;

            if (createOrderDto.Image != null)
            {
                order.ImageUrl = await _fileService.SaveOrderImageAsync(createOrderDto.Image);
            }

            await _orderRepository.AddAsync(order);
            return _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto> UpdateOrderAsync(int orderId, UpdateOrderDto updateOrderDto)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
                throw new NotFoundException("Order not found");

            _mapper.Map(updateOrderDto, order);
            await _orderRepository.UpdateAsync(order);

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<bool> DeleteOrderAsync(int orderId, int userId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null || order.CustomerId != userId)
                return false;

            await _orderRepository.DeleteAsync(orderId);
            return true;
        }

        public async Task<OrderResponseDto> RespondToOrderAsync(int orderId, int masterId, CreateOrderResponseDto responseDto)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
                throw new NotFoundException("Order not found");

            if (order.Status != OrderStatus.Open)
                throw new ValidationException("Cannot respond to a closed order");

            var master = await _masterRepository.GetByIdAsync(masterId);
            if (master == null)
                throw new NotFoundException("Master not found");

            var existingResponse = await _orderResponseRepository.GetByOrderAndMasterAsync(orderId, masterId);
            if (existingResponse != null)
                throw new ValidationException("You have already responded to this order");

            var response = _mapper.Map<OrderResponse>(responseDto);
            response.OrderId = orderId;
            response.MasterId = masterId;

            await _orderResponseRepository.AddAsync(response);
            return _mapper.Map<OrderResponseDto>(response);
        }

        public async Task<bool> AcceptMasterAsync(int orderId, int responseId, int customerId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null || order.CustomerId != customerId)
                throw new NotFoundException("Order not found");

            var response = await _orderResponseRepository.GetByIdAsync(responseId);
            if (response == null || response.OrderId != orderId)
                throw new NotFoundException("Response not found");

            order.AcceptedMasterId = response.MasterId;
            order.Status = OrderStatus.InProgress;
            await _orderRepository.UpdateAsync(order);

            return true;
        }

        public async Task<bool> CancelOrderAsync(int orderId, int userId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null || order.CustomerId != userId)
                return false;

            order.Status = OrderStatus.Cancelled;
            await _orderRepository.UpdateAsync(order);

            return true;
        }

        public async Task<bool> CompleteOrderAsync(int orderId, int userId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null || order.CustomerId != userId)
                return false;

            order.Status = OrderStatus.Completed;
            await _orderRepository.UpdateAsync(order);

            return true;
        }
    }
}
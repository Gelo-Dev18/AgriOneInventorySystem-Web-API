using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Application.Features.Products;
using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.StockBatches.Commands.ReceiveStock
{
    public class ReceiveStockCommandHandler : IRequestHandler<ReceiveStockCommand, StockBatchResponseDto>
    {
        private readonly IStockBatchesRepository _stockBatchesRepository;
        private readonly IStockMovementRepository _stockMovementRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ReceiveStockCommandHandler(IStockBatchesRepository stockBatchesRepository, IStockMovementRepository stockMovementRepository, IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _stockBatchesRepository = stockBatchesRepository;
            _stockMovementRepository = stockMovementRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task <StockBatchResponseDto> Handle(ReceiveStockCommand command, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var product = await _productRepository.GetByIdAsync(command.ProductId, cancellationToken)
                    ?? throw new NotFoundException("Product not found.");

                var totalKg = command.SacksReceived * product.KgPerSack;

                var stockBatches = new StockBatch
                {
                    QuantityReceived = totalKg,
                    QuantityRemaining = totalKg,
                    DateReceived = DateTime.SpecifyKind(command.DateReceived.Date, DateTimeKind.Utc),
                    ExpirationDate = DateTime.SpecifyKind(command.ExpirationDate.Date, DateTimeKind.Utc),
                    ProductId = command.ProductId
                };

                _stockBatchesRepository.Add(stockBatches);
                await _stockBatchesRepository.SaveChangesAsync(cancellationToken);

                var movement = new StockMovement
                {
                    Type = "In",
                    Quantity = totalKg,
                    Date = DateTime.UtcNow,
                    ReferenceId = null,
                    ProductId = command.ProductId,
                    StockBatchId = stockBatches.Id
                };

                _stockMovementRepository.Add(movement);
                await _stockMovementRepository.SaveChangesAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return new StockBatchResponseDto(
                    stockBatches.Id,
                    stockBatches.QuantityReceived,
                    stockBatches.QuantityRemaining,
                    stockBatches.DateReceived,
                    stockBatches.ExpirationDate,
                    command.ProductId
                );
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}

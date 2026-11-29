using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Domain.Entities;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Sale.Commands.CreateDailySales
{
    public class CreateDailySalesCommandHandler : IRequestHandler<CreateDailySalesCommand, List<SalesResponseDto>>
    {
        private readonly ISalesRepository _salesRepository;
        private readonly IStockBatchesRepository _stockBatchRepository;
        private readonly IStockMovementRepository _stockMovementRepository;
        private readonly IProductRepository _productRepository;

        private readonly IUnitOfWork _unitOfWork;

        public CreateDailySalesCommandHandler(
            ISalesRepository salesRepository,
            IStockBatchesRepository stockBatchRepository,
            IStockMovementRepository stockMovementRepository,
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _salesRepository = salesRepository;
            _stockBatchRepository = stockBatchRepository;
            _stockMovementRepository = stockMovementRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<SalesResponseDto>> Handle(CreateDailySalesCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var results = new List<SalesResponseDto>();

                foreach (var item in request.Items)
                {
                    var product = await _productRepository.GetByIdAsync(item.ProductId, cancellationToken)
                        ?? throw new NotFoundException($"Product {item.ProductId} not found.");

                    var kg = item.Unit == "Sack" ? item.Quantity * product.KgPerSack : item.Quantity;
                    var total = Math.Round(item.Quantity * item.UnitPrice, 2);

                    var batches = await _stockBatchRepository.GetAvailableBatchesByProductAsync(item.ProductId, cancellationToken);
                    var available = batches.Sum(b => b.QuantityRemaining);
                    if (available < kg)
                        throw new BadRequestException($"Not enough stock for {product.ProductName}. Available: {available:0.##} kg, requested: {kg:0.##} kg.");

                    var sale = new Sales
                    {

                        ProductId = item.ProductId,
                        QuantitySold = kg,
                        TotalAmount = total,
                        PriceAtSaleTime = Math.Round(total / kg, 4),
                        //Date = request.Date.ToUniversalTime(),
                        Date = DateTime.SpecifyKind(request.Date.Date, DateTimeKind.Utc) // Para yung date na papasok is ipipilit na UTC para hindi mag bawas ng oras.
                    };

                    _salesRepository.Add(sale);
                    await _salesRepository.SaveChangesAsync(cancellationToken);

                    //I-loop ang batches, bawasan hanggang maubos ang kailangan (FIFO)
                    decimal remainingToDeduct = kg;
                    foreach (var batch in batches)
                    {
                        if (remainingToDeduct <= 0)
                        {
                            break;
                        }

                        decimal deductFromThisBatch = Math.Min(batch.QuantityRemaining, remainingToDeduct);

                        batch.QuantityRemaining = batch.QuantityRemaining - deductFromThisBatch;
                        _stockBatchRepository.Update(batch);

                        var movement = new StockMovement
                        {
                            Type = "Out",
                            Quantity = deductFromThisBatch,
                            Date = DateTime.UtcNow,
                            ReferenceId = sale.Id,
                            ProductId = item.ProductId,
                            StockBatchId = batch.Id
                        };

                        _stockMovementRepository.Add(movement);

                        remainingToDeduct = remainingToDeduct - deductFromThisBatch;

                    }

                    results.Add(new SalesResponseDto(
                        sale.Id,
                        sale.QuantitySold,
                        sale.PriceAtSaleTime,
                        sale.TotalAmount,
                        sale.Date,
                        sale.ProductId
                    ));


                    await _stockBatchRepository.SaveChangesAsync(cancellationToken);
                    await _stockMovementRepository.SaveChangesAsync(cancellationToken); 
                }
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
                return results;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }

        }
    }
}

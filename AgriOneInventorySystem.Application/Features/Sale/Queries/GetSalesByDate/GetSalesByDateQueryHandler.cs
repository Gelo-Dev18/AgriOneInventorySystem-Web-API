using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Sale.Queries.GetSalesByDate
{
    public class GetSalesByDateQueryHandler : IRequestHandler<GetSalesByDateQuery, List<SalesByDateResponseDto>>
    {
        private readonly ISalesRepository _saleRepository;
        public GetSalesByDateQueryHandler(ISalesRepository saleRepository)
        {
            _saleRepository = saleRepository;
        }

        public async Task<List<SalesByDateResponseDto>> Handle(GetSalesByDateQuery request, CancellationToken cancellationToken)
        {
            var sales = await _saleRepository.GetSalesByDateAsync(request.Date, cancellationToken);


            return sales.Select(s => new SalesByDateResponseDto(
                    s.Product.ProductName,
                    s.QuantitySold,
                    s.TotalAmount,
                    s.Product.KgPerSack
                ))
                .ToList();
        }
    }
}

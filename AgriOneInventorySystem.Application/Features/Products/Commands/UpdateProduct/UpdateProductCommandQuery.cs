using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Application.Common.Interfaces;
using AgriOneInventorySystem.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandQuery : IRequestHandler<UpdateProductCommand, ProductResponseDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileStorageService _fileStorageService;

        public UpdateProductCommandQuery(IProductRepository productRepository, IFileStorageService fileStorageService)
        {
            _productRepository = productRepository;
            _fileStorageService = fileStorageService;


        }

        public async Task<ProductResponseDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);

            if (product == null)
            {
                throw new NotFoundException("Product");

            }

            var ProductExisted = await _productRepository.ExistsAsync(request.Id, request.ProductName, cancellationToken);

            if (ProductExisted)
            {
                throw new BadRequestException("Product Name is existed");
            }

            string? imageUrl = null;

            if (request.imageFile is not null)
            {
                imageUrl = await _fileStorageService.SaveImageAsync(request.imageFile, "ProfilePic", cancellationToken);
                product.imageFilePath = imageUrl;
            }

            product.ProductName = request.ProductName;
            product.UnitPrice = request.UnitPrice;
            product.DealerPrice = request.DealerPrice;
            product.SRP = request.SRP;
            product.KgPerSack = request.KgPerSack;
            product.PricePerKg = request.PricePerKg;
            product.ReorderLevel = request.ReOrder;
            product.CategoryId = request.CategoryId;
            product.SupplierId = request.SupplierId;

            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync(cancellationToken);

            return new ProductResponseDto(
                product.Id,
                product.ProductName,
                product.UnitPrice,
                product.DealerPrice,
                product.SRP,
                product.KgPerSack,
                product.PricePerKg,
                product.CategoryId,
                product.SupplierId,
                product.ReorderLevel,
                product.imageFilePath
            );

        }
    }
}

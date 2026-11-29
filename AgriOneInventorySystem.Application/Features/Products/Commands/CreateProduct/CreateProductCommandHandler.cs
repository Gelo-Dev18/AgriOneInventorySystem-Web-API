using AgriOneInventorySystem.Application.Common.Exceptions;
using AgriOneInventorySystem.Application.Common.Interfaces;
using AgriOneInventorySystem.Domain.Interfaces;
using AgriOneInventorySystem.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriOneInventorySystem.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductResponseDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileStorageService _fileStorageService;

        public CreateProductCommandHandler(IProductRepository productRepository, IFileStorageService fileStorageService)
        {
            _productRepository = productRepository;
            _fileStorageService = fileStorageService;
        }

        public async Task<ProductResponseDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var ProductExisted = await _productRepository.ProductExistAsync(request.ProductName, cancellationToken);

            if (ProductExisted)
            {
                throw new BadRequestException("Product Name is existed");
            }

            string? imageUrl = null;

            if (request.imageFile is not null)
            {
                imageUrl = await _fileStorageService.SaveImageAsync(request.imageFile, "ProfilePic", cancellationToken);
            }

            var product = new Product
            {
                ProductName = request.ProductName,
                imageFilePath = imageUrl,
                UnitPrice = request.UnitPrice,
                DealerPrice = request.DealerPrice,
                SRP = request.SRP,
                KgPerSack = request.KgPerSack,
                PricePerKg = request.PricePerKg,
                ReorderLevel = request.ReOrder,
                CategoryId = request.CategoryId,
                SupplierId = request.SupplierId,

            };

            _productRepository.Add(product);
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
                imageUrl
            );

        }
    }
}

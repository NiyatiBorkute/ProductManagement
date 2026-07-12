using Moq;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Application.Services;
using ProductManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ProductManagement.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repositoryMock;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _repositoryMock = new Mock<IProductRepository>();
            _service = new ProductService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    ProductName = "Laptop",
                    CreatedBy = "Admin"
                },
                new Product
                {
                    Id = 2,
                    ProductName = "Mouse",
                    CreatedBy = "Admin"
                }
            };

            _repositoryMock
                .Setup(r => r.GetAllAsync(1, 10))
                .ReturnsAsync(products);

            // Act
            var result = await _service.GetAllAsync(1, 10);

            // Assert
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnProduct_WhenExists()
        {
            // Arrange
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop",
                CreatedBy = "Admin"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(product);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Laptop", result.ProductName);
        }

        [Fact]
        public async Task CreateAsync_ShouldAddProduct()
        {
            // Arrange
            var dto = new CreateProductDto
            {
                ProductName = "Keyboard",
                CreatedBy = "Admin"
            };

            // Act
            await _service.CreateAsync(dto);

            // Assert
            _repositoryMock.Verify(r =>
                r.AddAsync(It.IsAny<Product>()),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateProduct()
        {
            // Arrange
            var product = new Product
            {
                Id = 1,
                ProductName = "Old Name",
                CreatedBy = "Admin"
            };

            var dto = new UpdateProductDto
            {
                ProductName = "New Name",
                ModifiedBy = "Admin"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(product);

            // Act
            await _service.UpdateAsync(1, dto);

            // Assert
            _repositoryMock.Verify(r =>
                r.UpdateAsync(It.IsAny<Product>()),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteProduct()
        {
            // Arrange
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop",
                CreatedBy = "Admin"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(product);

            // Act
            await _service.DeleteAsync(1);

            // Assert
            _repositoryMock.Verify(r =>
                r.DeleteAsync(It.IsAny<Product>()),
                Times.Once);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using KASHOP.DAL.Dto;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using Mapster;

namespace KASHOP.BLL.Services
{
    public class CartService: ICartService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<bool>> AddToCart(string userId, CartItemRequest request)
        {
            var product = await _unitOfWork.ProductRepository.GetOne(p => p.Id == request.ProductId);

            if (product is null) 
            {
                return Result <bool>.Fail("Product not found");
            }
            if (request.Count <= 0)
            {
                return Result<bool>.Fail("Count must be greater then zero");
            }
            if (product.Quantity < request.Count)
            {
                return Result<bool>.Fail("Not enough items available in stock");
            }

            var existingItem = await _unitOfWork.CartRepository.GetOne(
                c=>c.UserId == userId && c.ProductId == request.ProductId
                );

            if (existingItem is not null)
            {
                existingItem.Count += request.Count;
            }
            else 
            {
                var newItem = new CartItem
                {
                    UserId = userId,
                    ProductId = request.ProductId,
                    Count = request.Count
                };
                await _unitOfWork.CartRepository.CreateAsync(newItem);
            }
            
            await _unitOfWork.CompleteAsync();

            return Result<bool>.Ok(true);
        }

        public async Task<Result<List<CartItemResponse>>> GetCart(string userId)
        {
            var userCartItem = await _unitOfWork.CartRepository.GetAllAsync(
                filter : c => c.UserId == userId,
                includes: new string[] {nameof(CartItem.Product), $"{nameof(CartItem.Product)}.{nameof(Product.ProductTranslations)}"}
                );

            var response = userCartItem.Adapt<List<CartItemResponse>>();

            return Result<List<CartItemResponse>>.Ok(response);
        }
        public async Task<Result<bool>> RemoveFromCart(string userId, int productId)
        {
            var cartItem = await _unitOfWork.CartRepository.GetOne(
                c => c.UserId == userId && c.ProductId == productId
                );

            if (cartItem is null)
            {
                return Result<bool>.Fail("Cart item not found");
            }

            _unitOfWork.CartRepository.Delete( cartItem );
            var affectedRows = await _unitOfWork.CompleteAsync();

            return affectedRows > 0 ? Result<bool>.Ok(true, "Removed from cart succesfully")
                : Result<bool>.Fail("Failed to remove from cart");
        }

        public async Task<Result<bool>> UpdateQuantity(string userId, int productId, int count)
        {
            if(count < 0)
            {
                return Result<bool>.Fail("Count must be greater than zero");
            }

            var cartItem = await _unitOfWork.CartRepository.GetOne(
                filter: c => c.UserId == userId && c.ProductId == productId,
                includes: new string[] {nameof(CartItem.Product)}
                );

            if(cartItem.Product.Quantity < count)
            {
                return Result<bool>.Fail("Not enough items available in stock");
            }

            cartItem.Count = count;

            var affectedRows = await _unitOfWork.CompleteAsync();

            return affectedRows > 0 ? Result<bool>.Ok(true, "Quantity updated succesfully")
                : Result<bool>.Fail("Failed to update quantity");
        }

        public async Task<Result<bool>> ClearCart(string userId)
        {
            var cartItems = await _unitOfWork.CartRepository.GetAllAsync(
                filter: c => c.UserId == userId
            );

            if (!cartItems.Any())
            {
                return Result<bool>.Ok(true, "Cart is already empty");
            }

            foreach (var item in cartItems)
            {
                _unitOfWork.CartRepository.Delete(item);
            }

            var affectedRows = await _unitOfWork.CompleteAsync();

            return affectedRows > 0 ? Result<bool>.Ok(true, "Cart cleared successfully")
                : Result<bool>.Fail("Failed to clear cart");
        }
    }
}

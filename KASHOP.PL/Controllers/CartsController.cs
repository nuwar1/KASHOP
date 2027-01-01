using System.Security.Claims;
using Azure.Core;
using KASHOP.BLL.Services;
using KASHOP.DAL.Dto;
using KASHOP.PL.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartsController : BaseApiController
    {
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly ICartService _cartService;

        public CartsController(IStringLocalizer<SharedResources> localizer, ICartService cartService)
        {
            _localizer = localizer;
            _cartService = cartService;
        }

        [HttpPost("")]
        public async Task<IActionResult> AddToCart(CartItemRequest request)
        {
            var result = await _cartService.AddToCart(CurrentUserId, request);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetCart()
        {
            var result = await _cartService.GetCart(CurrentUserId);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem([FromRoute] int id)
        {
            var result = await _cartService.RemoveFromCart(CurrentUserId, id);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateItemQuantity([FromRoute] int id, [FromBody] UpdateCartRequest request)
        {
            var result = await _cartService.UpdateQuantity(CurrentUserId, id, request.Count);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("")]
        public async Task<IActionResult> ClearCart()
        {
            var result = await _cartService.ClearCart(CurrentUserId);

            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}

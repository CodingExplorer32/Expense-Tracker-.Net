using ExpenseTracker.Domain.Contracts;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Repository;
using ExpenseTracker.Services.ExpenseService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sieve.Models;
using System.Security.Claims;

namespace ExpenseTracker.Controllers
{
    [ApiController]
    [Route("api/expenses")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _expenseService;
        private readonly ICurrentUser _currentUser;
        private readonly IExpenseRepository _repo;

        public ExpenseController(IExpenseService expenseService, ICurrentUser currentUser, IExpenseRepository repo)
        {
            _expenseService = expenseService;
            _currentUser = currentUser;
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> AddExpense([FromBody] ExpenseDto expense)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                Console.WriteLine("❌ UserId is NULL - Token missing or invalid");
                return Unauthorized("User ID not found in token.");
            }

            Console.WriteLine("✅ UserId extracted from JWT: " + userId);
            var result = await _expenseService.AddExpenseAsync(expense, userId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = _currentUser.GetUserId();
            var result = await _expenseService.GetAllExpensesAsync(userId);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = _currentUser.GetUserId();
            var result = await _expenseService.GetExpenseByIdAsync(id, userId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExpenseDto expense)
        {
            var userId = _currentUser.GetUserId();
            var updated = await _expenseService.UpdateExpenseAsync(id, expense, userId);
            if (!updated) return NotFound();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _currentUser.GetUserId();
            var deleted = await _expenseService.DeleteExpenseAsync(id, userId);
            if (!deleted) return NotFound();
            return Ok();
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> ByCategory(ExpenseCategory category)
        {
            var userId = _currentUser.GetUserId();
            var list = await _expenseService.GetExpensesByCategoryAsync(userId, category);
            return Ok(list);
        }

        [HttpGet("total")]
        public async Task<IActionResult> Total()
        {
            var userId = _currentUser.GetUserId();
            var total = await _expenseService.GetTotalExpensesAsync(userId);
            return Ok(total);
        }
        [HttpGet("search")]
        public async Task<IActionResult> GetSearch([FromQuery] string searchName)
        {
            var userId = _currentUser.GetUserId(); 
            if (string.IsNullOrWhiteSpace(searchName))
                return BadRequest("Search term cannot be empty.");

            var searchResults = await _repo.GetSearchExpense(userId, searchName);

            if (searchResults == null || !searchResults.Any())
                return NotFound("No expenses found for the search term.");

            return Ok(searchResults);
        }

    }
}

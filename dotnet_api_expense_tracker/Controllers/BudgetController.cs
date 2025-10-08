using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace dotnet_api_expense_tracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetController : ControllerBase
    {
        private static List<Budget> Budgets = new List<Budget>();

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(Budgets);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var budget = Budgets.FirstOrDefault(b => b.Id == id);
            if (budget == null) return NotFound("Budget not found");
            return Ok(budget);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Budget newBudget)
        {
            newBudget.Id = Budgets.Count > 0 ? Budgets.Max(b => b.Id) + 1 : 1;
            Budgets.Add(newBudget);
            return CreatedAtAction(nameof(GetById), new { id = newBudget.Id }, newBudget);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Budget updatedBudget)
        {
            var budget = Budgets.FirstOrDefault(b => b.Id == id);
            if (budget == null) return NotFound("Budget not found");

            budget.Name = updatedBudget.Name;
            budget.Amount = updatedBudget.Amount;
            budget.Category = updatedBudget.Category;

            return Ok(budget);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var budget = Budgets.FirstOrDefault(b => b.Id == id);
            if (budget == null) return NotFound("Budget not found");

            Budgets.Remove(budget);
            return NoContent();
        }
    }

    public class Budget
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Amount { get; set; }
        public string? Category { get; set; }
    }
}

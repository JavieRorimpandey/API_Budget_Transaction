using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace dotnet_api_expense_tracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private static List<Transaction> Transactions = new List<Transaction>();

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(Transactions);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var transaction = Transactions.FirstOrDefault(t => t.Id == id);
            if (transaction == null) return NotFound("Transaction not found");
            return Ok(transaction);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Transaction newTransaction)
        {
            newTransaction.Id = Transactions.Count > 0 ? Transactions.Max(t => t.Id) + 1 : 1;
            Transactions.Add(newTransaction);
            return CreatedAtAction(nameof(GetById), new { id = newTransaction.Id }, newTransaction);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Transaction updatedTransaction)
        {
            var transaction = Transactions.FirstOrDefault(t => t.Id == id);
            if (transaction == null) return NotFound("Transaction not found");

            transaction.Description = updatedTransaction.Description;
            transaction.Amount = updatedTransaction.Amount;
            transaction.Type = updatedTransaction.Type;
            transaction.Date = updatedTransaction.Date;

            return Ok(transaction);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var transaction = Transactions.FirstOrDefault(t => t.Id == id);
            if (transaction == null) return NotFound("Transaction not found");

            Transactions.Remove(transaction);
            return NoContent();
        }
    }

    public class Transaction
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public string? Type { get; set; }  // "income" / "expense"
        public DateTime Date { get; set; }
    }
}

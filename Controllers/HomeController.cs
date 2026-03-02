using System.Diagnostics;
using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public readonly ExpensesDbContext _context;

        public HomeController(ILogger<HomeController> logger, ExpensesDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Expenses()
        {
            var getAll = await _context.Expenses.ToListAsync();

            ViewBag.TotalExpenses = getAll.Sum(value => value.Value);

            return View(getAll);
        }
        public IActionResult CreateEditExpense(Expense expense)
        {

            if (expense.Id != 0) 
            {
                var editExpense = _context.Expenses.Find(expense.Id);
                if (editExpense == null)
                {
                    return NotFound();
                }

                return View(editExpense);
            }
            return View();
        }
        public IActionResult DeleteExpense(Expense expense)
        {
            var deleteExpense = _context.Expenses.Find(expense.Id);

            if(deleteExpense == null)
            {
                return NotFound();
            }

            _context.Remove(deleteExpense);
            _context.SaveChanges();
            return RedirectToAction("Expenses");
        }
        public IActionResult SaveChanges(Expense expense)
        {
            if (expense.Id != 0)
            {
                _context.Update(expense);
            }
            else
            {
                _context.Add(expense);
            }
            _context.SaveChanges();
            return RedirectToAction("Expenses");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

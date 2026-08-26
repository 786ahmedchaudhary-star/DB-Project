using ExpenseApplication.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseApplication.Controllers
{
    public class AccountantController : Controller
    {
        private readonly ILogger<AccountantController> _logger;
        private readonly IAccountantRepository _accountantRepository;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountantController(ILogger<AccountantController> logger, IAccountantRepository accountantRepository, SignInManager<IdentityUser> signInManager)
        {
            _logger = logger;
            _accountantRepository = accountantRepository;
            _signInManager = signInManager;
        }

        /// <summary>
        /// Used to show the list of pending expenses
        /// Used to show the list of expenses that are searched for
        /// </summary>
        /// <param name="querySearch"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Index(string querySearch)
        {
            var result = await _accountantRepository.getAllApprovedExpenses(querySearch);
            TempData["QuerySearch"] = querySearch;
            return View(result);
        }

        //forms use post or get requests
        /// <summary>
        /// Used to Pay for the Expense
        /// </summary>
        /// <param name="employeeExpenseFormId"></param>
        /// <param name="expenseId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> PayExpense(int employeeExpenseFormId, List<int> expenseId)
        {
            string userId = _signInManager.UserManager.GetUserId(User);
            var result = await _accountantRepository.UpdateFormstatus(employeeExpenseFormId, userId, expenseId);
            TempData["PayExpense"] = "Expense Paid";
            return RedirectToAction("Index");
        }
    }
}

using ExpenseApplication.Models;
using ExpenseApplication.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Immutable;

namespace ExpenseApplication.Controllers
{
    public class ManagerController : Controller
    {
        private readonly ILogger<ManagerController> _logger;
        private readonly IManagerRepository _managerRepository;
        private readonly SignInManager<IdentityUser> _signInManager;

        public ManagerController(ILogger<ManagerController> logger, IManagerRepository managerRepository, SignInManager<IdentityUser> signInManager)
        {
            _logger = logger;
            _managerRepository = managerRepository;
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
            string userId = _signInManager.UserManager.GetUserId(User);
            var result = await _managerRepository.getAllManagerExpenses(userId,querySearch);
            TempData["QuerySearch"] = querySearch;
            return View(result);
        }

        //forms only support post or get requests
        /// <summary>
        /// Used to accept the expenses
        /// </summary>
        /// <param name="employeeExpenseFormId"></param>
        /// <param name="expenseId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AcceptExpense(int employeeExpenseFormId, List<int> expenseId)
        {
            string userId = _signInManager.UserManager.GetUserId(User);
            var result = await _managerRepository.UpdateFormstatus(employeeExpenseFormId,(int)FormStatusViewModel.Approved,null,expenseId, userId);
            TempData["ExpenseApprove"] = "Expense Approved";
            return RedirectToAction("Index");
        }

        //forms only support post or get requests
        /// <summary>
        /// Used to reject expenses
        /// </summary>
        /// <param name="employeeExpenseFormId"></param>
        /// <param name="reason"></param>
        /// <param name="expenseId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> RejectExpense(int employeeExpenseFormId, string reason, List<int> expenseId)
        {
            string userId = _signInManager.UserManager.GetUserId(User);
            var result = await _managerRepository.UpdateFormstatus(employeeExpenseFormId, (int)FormStatusViewModel.Rejected,reason, expenseId, userId);
            TempData["ExpenseReject"] = "Expense Rejected";
            return RedirectToAction("Index");

        }
    }
}

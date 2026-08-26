using Dapper;
using ExpenseApplication.Models;
using ExpenseApplication.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System.Data;

namespace ExpenseApplication.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ILogger<EmployeeController> _logger;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IErrorRepository _errorRepository;

        public EmployeeController(ILogger<EmployeeController> logger, IEmployeeRepository employeeRepository,SignInManager<IdentityUser> signInManager, IErrorRepository errorRepository)
        {
            _logger = logger;
            _employeeRepository = employeeRepository;
            _signInManager = signInManager;
            _errorRepository = errorRepository;
        }

        
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> SubmitForm(EmployeeExpenseFormModelView model, string expensesJson)
        {
            
            string userId = _signInManager.UserManager.GetUserId(User);
            model.ExpensesList = JsonConvert.DeserializeObject<List<ExpensesModelView>>(expensesJson);
            var result = await _employeeRepository.insertEmployeeExpenseForm(userId, model);
            if (result != null)
            {
                TempData["ExpenseAdded"] = "Expense Added";
            }
            else
            {
                TempData["ExpenseError"] = "Error Adding Expense";
                await _errorRepository.insertError("Error Adding Expense");
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> List(string querySearch)
        {
            string userId = _signInManager.UserManager.GetUserId(User);
            var result = await _employeeRepository.getAllExpenses(userId, querySearch);
            TempData["QuerySearch"] = querySearch;
            return View(result);
        }





        [HttpGet]
        public async Task<IActionResult> ListRoom()
        {
            
            var result = await _employeeRepository.getAllRooms();
           
            return View(result);
        }


       
        [HttpGet]
        public async Task<IActionResult> ListDevice()
        {
           
            var result = await _employeeRepository.getAllDevices();
           
            return View(result);
        }


        
        [HttpGet]
        public async Task<IActionResult> ListUserDeviceRoom(string UserId)
        {
            string userId = _signInManager.UserManager.GetUserId(User);
            var result = await _employeeRepository.getAllUserDevices(userId);
            return View(result);
        }


       
        [HttpGet]
        public async Task<IActionResult> GetDeviceList()
        {
           
            var result = await _employeeRepository.GetDeviceList();
            return View(result);
        }



        
       
        [HttpPost]
        public async Task<IActionResult> AddDevice(int r_id, int d_id)
        {
            string userId = _signInManager.UserManager.GetUserId(User);
            await _employeeRepository.AddDevice(r_id, d_id, userId);
            return RedirectToAction("ListUserDeviceRoom");
        }



        [HttpPost]
        public async Task<IActionResult> RemoveDevice(int r_d_pk, int r_id, int d_id)
        {
            string userId = _signInManager.UserManager.GetUserId(User);
            await _employeeRepository.RemoveDevice(r_d_pk,r_id,d_id,userId);
            return RedirectToAction("ListUserDeviceRoom");
        }


        
        [HttpGet]
        public async Task<IActionResult> RemoveDeviceList(string UserId)
        {
            string userId = _signInManager.UserManager.GetUserId(User);
            var result = await _employeeRepository.removeDeviceList(userId);
            return View(result);
        }


       

       
        [HttpPost]
        public async Task<IActionResult> ToggleDevice(int r_d_pk, int r_id, int d_id)
        {
            string userId = _signInManager.UserManager.GetUserId(User);
            await _employeeRepository.ToggleDevice(r_d_pk, r_id, d_id, userId);
            return RedirectToAction("ListUserDeviceRoom");
        }

       
       [HttpPost]
        public async Task<IActionResult> DeviceScheduling(RoomDeviceListModelView roomDevice)
        {
            await _employeeRepository.DeviceScheduling(
                roomDevice.r_d_pk.Value,
                roomDevice.devSchedule.start_time,
                roomDevice.devSchedule.end_time
            );

            return RedirectToAction("ListUserDeviceRoom");
        }

       







        
        [HttpPost]
        public async Task<IActionResult> EditAndUpdateStatus(int formId)
        {
            var result = await _employeeRepository.getEditAndUpdateStatus(formId);
            return View(result);
        }

       
        [HttpPost]
        public async Task<IActionResult> SubmitEditAndUpdate(EmployeeExpenseDetailViewModel list)
        {
            var result = await _employeeRepository.updateAndEditFormstatus(list);
            TempData["UpdateAndEdit"] = "Expense Edited And Updated";
            return RedirectToAction("List");
        }





    }
}

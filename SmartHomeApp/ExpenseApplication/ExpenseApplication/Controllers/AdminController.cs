using ExpenseApplication.Models;
using ExpenseApplication.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseApplication.Controllers
{
    public class AdminController : Controller
    {
        private readonly ILogger<AdminController> _logger;
        private readonly IAdminRepository _adminRepository;

        public AdminController(ILogger<AdminController> logger, IAdminRepository adminRepository)
        {
            _logger = logger;
            _adminRepository = adminRepository;
        }

        
        public async Task<IActionResult> Index(string querySearch)
        {
            var result = await _adminRepository.getAdminExpenses(querySearch);
            TempData["QuerySearch"] = querySearch;
            return View(result);
        }

        
        [HttpGet]
        public async Task<IActionResult> ViewList(AdminListViewModel model)
        {
            var result = await _adminRepository.getIndividualExpenses(model);
            return View(result);
        }

                [HttpGet]
        public async Task<IActionResult> ExpenseStatus()
        {
            List<GetAddDeviceListViewModel> result =await _adminRepository.getReportList("ExpenseStatus",null);
            return View(result);
        }

        
        [HttpGet]
        public IActionResult SignUp()
        {
            return View(); 
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(string userName, string Email, string Password, string Phonenumber, string Name, int role)
        {
            await _adminRepository.SignUp(
                userName,
                Email,
                Password,
                Phonenumber,
                Name,role
            );

            return RedirectToAction("Index", "Home");
        }


       
        [HttpGet]
        public async Task<IActionResult> Top5byPrice(string currencySign)
        {
            var result = await _adminRepository.getReportList("ByPrice", currencySign);
            TempData["SelectValue"] = currencySign;
            return View(result);
        }

       
        [HttpGet]
        public async Task<IActionResult> Top5byName()
        {
            var result = await _adminRepository.getReportList("ByName", null);
            return View(result);
        }

      

        [HttpGet]
        public async Task<IActionResult> deviceManagement()
        {
            
            var result = await _adminRepository.getAllDevices();
           
            return View(result);
        }

        [HttpGet]
        public IActionResult addDevice()
        {
            return View(); 
        }



        [HttpPost]
        public async Task<IActionResult> addDevice(string d_name, string d_type, float base_energy_rate)
        {
            await _adminRepository.addDevice(

                d_name,
                d_type,
base_energy_rate
            );

            return RedirectToAction("deviceManagement");
        }

        [HttpGet]
        public async Task<IActionResult> roomManagement()
        {

            var result = await _adminRepository.getAllRooms();

            return View(result);
        }

        [HttpGet]
        public IActionResult addRoom()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> addRoom(string r_name)
        {
            await _adminRepository.addRoom(

                r_name
                
            );

            return RedirectToAction("roomManagement");
        }


        [HttpGet]
        public async Task<IActionResult> userManagement()
        {

            var result = await _adminRepository.GetAllUsers();

            return View(result);
        }

    }
}

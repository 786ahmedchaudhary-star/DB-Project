using ExpenseApplication.Models;
using ExpenseApplication.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ExpenseApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IErrorRepository _errorRepository;

        public HomeController(ILogger<HomeController> logger, SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager, IErrorRepository errorRepository)
        {
            _logger = logger;
            _signInManager = signInManager;
            _userManager = userManager;
            _errorRepository = errorRepository;
        }

        /// <summary>
        /// Used to register a user
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email
                    
                };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    //presistent or session cookie
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("index", "home");
                }
            }

            return View(model);
        }

        /// <summary>
        /// Used to login a user
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {

                var result = await _userManager.FindByEmailAsync(model.Email);
                //var result = await _signInManager.PasswordSignInAsync(
                //    model.Email, model.Password,false, false);

                if (result != null)
                {
                    // Directly sign in user without password
                    await _signInManager.SignInAsync(result, isPersistent: false);
                    return RedirectToAction("index", "home");
                }
                else
                {
                    TempData["LoginFail"] = "Login Failed";
                    await _errorRepository.insertError("Login Failed");
                    return RedirectToAction("Index");
                }
            }
            else
            {
                TempData["LoginFail"] = "Login Failed";
                await _errorRepository.insertError("Invalid Username or Password");
                return RedirectToAction("Index");
            }

            return View(model);
        }

        /// <summary>
        /// Used to logout a user
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("index", "home");
        }


        public IActionResult Index()
        {
            return View();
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

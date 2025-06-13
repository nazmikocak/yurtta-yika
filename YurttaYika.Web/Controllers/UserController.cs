using YurttaYika.Entity.DTOs;
using YurttaYika.Service.Abstract;
using YurttaYika.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace YurttaYika.Web.Controllers
{
    public class UserController : BaseController
    {
        private readonly IServiceManager _serviceManager;


        public UserController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }


        [HttpGet]
        public async Task<IActionResult> Account()
        {
            var user = await _serviceManager.UserService.GetUserByIdAsync(CurrentUserId);
            var dormitories = await _serviceManager.DormitoryService.GetAllDormitoriesAsync();

            var viewModel = new AccountInfoViewModel
            {
                User = user,
                Dormitories = new SelectList(dormitories, "DormitoryId", "DormitoryName", user.DormitoryId)
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Account(AccountInfoViewModel viewModel)
        {
            // The page does not send these two, because they cannot be changed there.
            ModelState.Remove("User.PasswordHash");
            ModelState.Remove("User.NationalNumber");

            if (!ModelState.IsValid)
            {
                var user = await _serviceManager.UserService.GetUserByIdAsync(CurrentUserId);
                viewModel.User.NationalNumber = user.NationalNumber;
                var dormitories = await _serviceManager.DormitoryService.GetAllDormitoriesAsync();
                viewModel.Dormitories = new SelectList(dormitories, "DormitoryId", "DormitoryName", viewModel.User.DormitoryId);
                return View(viewModel);
            }
            try
            {
                await _serviceManager.UserService.UpdateUserAsync(CurrentUserId, viewModel.User);
                TempData["SuccessMessage"] = "Hesap bilgileriniz güncellendi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Bilgiler Güncellenemedi";
                TempData["ErrorDetail"] = ex.Message;
            }

            return RedirectToAction("Account");
        }


        [HttpGet]
        public async Task<IActionResult> Password()
        {
            return View();
        }
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Password(ChangePasswordDto changePasswordDto)
        {
            if (!ModelState.IsValid)
            {
                return View(changePasswordDto);
            }
            try
            {
                await _serviceManager.UserService.ChangePasswordAsync(CurrentUserId, changePasswordDto);
                TempData["SuccessMessage"] = "Şifreniz değiştirildi.";

                return RedirectToAction("Password");
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] = "Şifre Değiştirilemedi";
                ViewData["ErrorDetail"] = ex.Message;

                return View(changePasswordDto);
            }
        }
    }
}

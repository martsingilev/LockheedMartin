using System.Net;
using LockheedMartin.Models;
using LockheedMartin.Models.ViewModels.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace LockheedMartin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public UsersController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();

            // Create a list of UserViewModel to pass to the view
            var userViewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                // Get the roles for the user
                var role = await _userManager.GetRolesAsync(user);

                // Create a UserViewModel for each user
                var userViewModel = new UserViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    City = user.City,
                    Address = user.Address,
                    Role = role.FirstOrDefault()
                };

                userViewModels.Add(userViewModel);
            }

            // Pass the list of UserViewModel to the view
            return View(userViewModels);
        }

        [AllowAnonymous]
        public IActionResult LogIn()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> LogIn(UserLoginViewModel logInRequest)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(logInRequest.UserName);

                if (user != null)
                {
                    var passwordCheck = await _userManager.CheckPasswordAsync(user, logInRequest.Password);

                    if (passwordCheck)
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return RedirectToAction("Index", "Planes");
                    }
                }
            }
            return View(logInRequest);
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(UserRegisterViewModel userRegister)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser()
                {
                    UserName = userRegister.UserName,
                    FirstName = userRegister.FirstName,
                    LastName = userRegister.LastName,
                    City = userRegister.City,
                    Address = userRegister.Address
                };
                var result = await _userManager.CreateAsync(user, userRegister.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Employee");

                    return RedirectToAction("Index", "Users");
                }
            }
            return View(userRegister);
        }

        // GET: /User/Edit/{id}
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            var roles = _roleManager.Roles.ToList();
            var currentRole = await _userManager.GetRolesAsync(user);

            if (user == null)
            {
                return NotFound();
            }

            UserViewModel userViewModel = new UserViewModel()
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                City = user.City,
                Address = user.Address
            };

            ViewBag.Roles = roles;
            ViewBag.CurrentRole = currentRole.FirstOrDefault();

            return View(userViewModel);
        }

        // POST: /User/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string? newPassword, string? selectedRole, UserViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Update user properties
                user.UserName = viewModel.UserName;
                user.FirstName = viewModel.FirstName;
                user.LastName = viewModel.LastName;
                user.City = viewModel.City;
                user.Address = viewModel.Address;

                // Update the user in the database
                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    if (newPassword != null)
                    {
                        // Add the new password
                        var removePasswordResult = await _userManager.RemovePasswordAsync(user);
                        var addPasswordResult = await _userManager.AddPasswordAsync(user, newPassword);
                    }

                    if (selectedRole != null)
                    {
                        var currentRoles = await _userManager.GetRolesAsync(user);
                        if (currentRoles.Any())
                        {
                            await _userManager.RemoveFromRolesAsync(user, currentRoles);
                        }
                        await _userManager.AddToRoleAsync(user, selectedRole);
                    }

                    return RedirectToAction("Index", "Users"); // Redirect to a success page
                }
            }

            // If we got this far, something failed; redisplay the form
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            var role = await _userManager.GetRolesAsync(user);

            if (user == null)
            {
                return NotFound();
            }

            UserViewModel userViewModel = new UserViewModel()
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                City = user.City,
                Address = user.Address,
                Role = role.FirstOrDefault()
            };

            return View(userViewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Remove the user from all roles
            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Any())
            {
                await _userManager.RemoveFromRolesAsync(user, roles);
            }

            // Delete the user
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(user); // Return to the confirmation page with errors
            }

            return RedirectToAction("Index"); // Redirect to the user list
        }

        [AllowAnonymous]
        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}

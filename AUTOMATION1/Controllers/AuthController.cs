using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using AUTOMATION1.Data;
using AUTOMATION1.Models;
using AUTOMATION1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;

namespace AUTOMATION1.Controllers

    {
        public class AuthController : Controller
        {
            private readonly FakeDb _db;
            public AuthController(FakeDb db) { _db = db; }

            // Helper: current username from Session
            private string? CurrentUser => HttpContext.Session.GetString("Username");

            // Simple SHA256 (demo only; use a proper password hasher in real apps)
            private static string Hash(string input)
            {
                using var sha = SHA256.Create();
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return Convert.ToHexString(bytes);
            }

            [HttpGet]
            public IActionResult Register() => View();

            [HttpPost]
            public IActionResult Register(string username, string password)
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    ViewBag.Error = "Username and password are required.";
                    return View();
                }

                if (_db.UsernameExists(username))
                {
                    ViewBag.Error = "Username already taken.";
                    return View();
                }

                var user = new Models.UserAccount.cs.UserAccount
                {
                    Username = username.Trim(),
                    PasswordHash = Hash(password)
                };
                _db.AddUser(user);
                TempData["Msg"] = "Registration successful. Please log in.";
                return RedirectToAction("Login");
            }

            [HttpGet]
            public IActionResult Login()
            {
                if (CurrentUser != null) return RedirectToAction("Index", "Tasks");
                ViewBag.Msg = TempData["Msg"];
                return View();
            }

            [HttpPost]
            public IActionResult Login(string username, string password)
            {
                var user = _db.GetUser(username ?? "");
                if (user == null || user.PasswordHash != Hash(password ?? ""))
                {
                    ViewBag.Error = "Invalid username or password.";
                    return View();
                }

                HttpContext.Session.SetString("Username", user.Username);
                return RedirectToAction("Index", "Tasks");
            }

            [HttpPost]
            public IActionResult Logout()
            {
                HttpContext.Session.Remove("Username");
                return RedirectToAction("Login");
            }
        }
    }

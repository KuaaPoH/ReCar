using CarRental.Models;
using CarRental.Utilities;
using CarRental.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace CarRental.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrdersController : Controller
    {
        private readonly DbRenalCarContext _context;

        public OrdersController(DbRenalCarContext context)
        {
            _context = context;
        }

        private bool CheckAdmin()
        {
            return Function.IsLogin(HttpContext.Session) && Function.IsAdmin(HttpContext.Session);
        }

        public IActionResult Details(int? id)
        {
            if (!CheckAdmin())
            {
                return RedirectToAction("Index", "Login", new { area = "Admin" });
            }

            if (id == null || id == 0)
            {
                return RedirectToAction("Index");
            }

            var order = _context.CarRentalOrders
                .Include(o => o.Customer)
                .Include(o => o.Status)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Car)
                        .ThenInclude(c => c!.Owner)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View("Details", order);
        }

        public IActionResult OrderDetails(int? id)
        {
            if (id == null || id == 0) return RedirectToAction("Index");
            return RedirectToAction("Details", new { id = id });
        }

        public IActionResult Index(int? filterStatusId, string? q)
        {
            if (!CheckAdmin())
            {
                return RedirectToAction("Index", "Login", new { area = "Admin" });
            }

            var query = _context.CarRentalOrders
                .Include(o => o.Customer)
                .Include(o => o.Status)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Car)
                .OrderByDescending(o => o.OrderId)
                .AsQueryable();

            if (filterStatusId.HasValue && filterStatusId.Value > 0)
            {
                query = query.Where(o => o.StatusId == filterStatusId.Value);
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                string searchKey = q.Trim().ToLower();
                query = query.Where(o => o.OrderId.ToString().Contains(searchKey)
                                      || (o.Customer != null && o.Customer.Name != null && o.Customer.Name.ToLower().Contains(searchKey))
                                      || (o.Customer != null && o.Customer.PhoneNumber != null && o.Customer.PhoneNumber.Contains(searchKey)));
            }

            ViewBag.FilterStatusId = filterStatusId;
            ViewBag.FilterQ = q;
            ViewBag.OrderStatuses = _context.OrderStatuses.ToList();

            return View(query.ToList());
        }

        public IActionResult Edit(int? id)
        {
            if (!CheckAdmin())
            {
                return RedirectToAction("Index", "Login", new { area = "Admin" });
            }

            if (id == null || id == 0)
            {
                return RedirectToAction("Index");
            }

            // Admin chỉ đóng vai trò trung gian giám sát, chuyển hướng về trang Chi tiết Chỉ xem
            return RedirectToAction("Details", new { id = id });
        }
    }
}

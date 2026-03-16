using CargoTransport.Data;
using CargoTransport.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CargoTransport.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Orders
        public async Task<IActionResult> Index(string searchString, string sortOrder, string currentFilter, int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["IdSortParm"] = string.IsNullOrEmpty(sortOrder) ? "id_desc" : "";
            ViewData["NumberSortParm"] = sortOrder == "number" ? "number_desc" : "number";
            ViewData["ClientSortParm"] = sortOrder == "client" ? "client_desc" : "client";
            ViewData["StatusSortParm"] = sortOrder == "status" ? "status_desc" : "status";
            ViewData["DateSortParm"] = sortOrder == "date" ? "date_desc" : "date";

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            var orders = _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Driver)
                .Include(o => o.Vehicle)
                .Include(o => o.User)
                .AsQueryable();

            // Поиск
            if (!string.IsNullOrEmpty(searchString))
            {
                orders = orders.Where(o =>
                    o.OrderNumber.Contains(searchString) ||
                    o.Client.CompanyName.Contains(searchString) ||
                    o.CargoDescription.Contains(searchString) ||
                    o.Status.Contains(searchString));
            }

            // Сортировка
            orders = sortOrder switch
            {
                "id_desc" => orders.OrderByDescending(o => o.OrderId),
                "number" => orders.OrderBy(o => o.OrderNumber),
                "number_desc" => orders.OrderByDescending(o => o.OrderNumber),
                "client" => orders.OrderBy(o => o.Client.CompanyName),
                "client_desc" => orders.OrderByDescending(o => o.Client.CompanyName),
                "status" => orders.OrderBy(o => o.Status),
                "status_desc" => orders.OrderByDescending(o => o.Status),
                "date" => orders.OrderBy(o => o.OrderDate),
                "date_desc" => orders.OrderByDescending(o => o.OrderDate),
                _ => orders.OrderByDescending(o => o.OrderId),
            };

            int pageSize = 10;
            return View(await PaginatedList<Order>.CreateAsync(orders.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Driver)
                .Include(o => o.Vehicle)
                .Include(o => o.User)
                .Include(o => o.Routes)
                .FirstOrDefaultAsync(m => m.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "CompanyName");
            ViewData["DriverId"] = new SelectList(_context.Drivers.Where(d => d.Status == "Active"), "DriverId", "FullName");
            ViewData["VehicleId"] = new SelectList(_context.Vehicles.Where(v => v.Status == "Available"), "VehicleId", "FullInfo");
            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("OrderNumber,ClientId,DriverId,VehicleId,CargoDescription,CargoWeight,PickupAddress,DeliveryAddress,RequiredDeliveryDate,Status,TotalCost,Notes")] Order order)
        {
            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.Now;
                order.UserId = int.Parse(_userManager.GetUserId(User));

                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "CompanyName", order.ClientId);
            ViewData["DriverId"] = new SelectList(_context.Drivers.Where(d => d.Status == "Active"), "DriverId", "FullName", order.DriverId);
            ViewData["VehicleId"] = new SelectList(_context.Vehicles.Where(v => v.Status == "Available"), "VehicleId", "FullInfo", order.VehicleId);
            return View(order);
        }

        // GET: Orders/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "CompanyName", order.ClientId);
            ViewData["DriverId"] = new SelectList(_context.Drivers.Where(d => d.Status == "Active"), "DriverId", "FullName", order.DriverId);
            ViewData["VehicleId"] = new SelectList(_context.Vehicles.Where(v => v.Status == "Available"), "VehicleId", "FullInfo", order.VehicleId);
            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("OrderId,OrderNumber,ClientId,DriverId,VehicleId,CargoDescription,CargoWeight,PickupAddress,DeliveryAddress,OrderDate,RequiredDeliveryDate,ActualDeliveryDate,Status,TotalCost,UserId,Notes")] Order order)
        {
            if (id != order.OrderId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.OrderId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ClientId"] = new SelectList(_context.Clients, "ClientId", "CompanyName", order.ClientId);
            ViewData["DriverId"] = new SelectList(_context.Drivers.Where(d => d.Status == "Active"), "DriverId", "FullName", order.DriverId);
            ViewData["VehicleId"] = new SelectList(_context.Vehicles.Where(v => v.Status == "Available"), "VehicleId", "FullInfo", order.VehicleId);
            return View(order);
        }

        // GET: Orders/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Driver)
                .Include(o => o.Vehicle)
                .Include(o => o.User)
                .FirstOrDefaultAsync(m => m.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.OrderId == id);
        }
    }
}
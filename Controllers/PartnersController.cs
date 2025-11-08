using Microsoft.AspNetCore.Mvc;
using PartnerApp.Data.Repositories;
using PartnerApp.ViewModels;

namespace PartnerApp.Controllers
{
    public class PartnersController : Controller
    {
        private readonly PartnerRepository _partners;

        public PartnersController(PartnerRepository partners)
        {
            _partners = partners;
        }

        // Default page (list)
        public async Task<IActionResult> Index()
        {
            var model = await _partners.GetForListAsync();

            
            ViewBag.NewId = TempData["NewPartnerId"];

            
            if (Request.Cookies.TryGetValue("lastPartnerHi", out var pidStr) &&
                int.TryParse(pidStr, out var pid))
            {
                ViewBag.HighlightId = pid;
            }
            else
            {
                ViewBag.HighlightId = null;
            }

            return View(model);
        }

        // Modal details
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var dto = await _partners.GetDetailsAsync(id);
            if (dto == null) return NotFound();
            return PartialView("_Details", dto); // model is PartnerDetailsDto now
        }


        // Create partner
        [HttpGet]
        public IActionResult Create() => View(new PartnerCreateVm());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PartnerCreateVm vm)
        {
            if (await _partners.ExistsPartnerNumberAsync(vm.PartnerNumber))
                ModelState.AddModelError(nameof(vm.PartnerNumber), "PartnerNumber must be unique.");

            if (await _partners.ExistsEmailAsync(vm.CreateByUser))
                ModelState.AddModelError(nameof(vm.CreateByUser), "Email must be unique.");

            if (await _partners.ExistsExternalCodeAsync(vm.ExternalCode))
                ModelState.AddModelError(nameof(vm.ExternalCode), "ExternalCode must be unique.");

            if (await _partners.ExistsOIB(vm.CroatianPIN))
                ModelState.AddModelError(nameof(vm.CroatianPIN), "Oib must be unique.");

            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                var id = await _partners.CreateAsync(vm);

                // one-time flash for animation
                TempData["NewPartnerId"] = id;

                // persistent highlight cookie
                Response.Cookies.Append("lastPartnerHi", id.ToString(), new CookieOptions
                {
                    HttpOnly = false,
                    IsEssential = true,
                    Path = "/",
                    MaxAge = TimeSpan.FromDays(7)
                });

                return RedirectToAction(nameof(Index));
            }
            // UNIQUE / duplicate key (PartnerNumber, ExternalCode, CreateByUser)
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // 2627 = Violation of UNIQUE/PK constraint
                // 2601 = Cannot insert duplicate key row
                var msg = ex.Message;

                if (msg.Contains("UQ_Partners_PartnerNumber") || msg.Contains("UX_Partners_PartnerNumber"))
                    ModelState.AddModelError(nameof(vm.PartnerNumber), "PartnerNumber must be unique.");
                else if (msg.Contains("UQ_Partners_ExternalCode") || msg.Contains("UX_Partners_ExternalCode"))
                    ModelState.AddModelError(nameof(vm.ExternalCode), "ExternalCode must be unique.");
                else if (msg.Contains("UX_Partners_CreateByUser"))
                    ModelState.AddModelError(nameof(vm.CreateByUser), "Email must be unique.");
                else
                    ModelState.AddModelError(string.Empty, "Duplicate value detected.");

                return View(vm);
            }
            // CHECK constraint violations (email basic format, OIB validity, etc.)
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 547)
            {
                var msg = ex.Message;

                if (msg.Contains("CK_Partners_Email_Basic"))
                    ModelState.AddModelError(nameof(vm.CreateByUser), "Please enter a valid email address (example@domain.com).");
                else if (msg.Contains("CK_Partners_OibValid"))
                    ModelState.AddModelError(nameof(vm.CroatianPIN), "OIB is not valid.");
                else if (msg.Contains("CK_Partners_Gender")) // if you named one for gender
                    ModelState.AddModelError(nameof(vm.Gender), "Gender must be M, F or N.");
                else if (msg.Contains("CK_Partners_PartnerType")) // if you have 1/2 check
                    ModelState.AddModelError(nameof(vm.PartnerTypeId), "Partner type must be Personal (1) or Legal (2).");
                else
                    ModelState.AddModelError(string.Empty, "Invalid data. Please review your input.");

                return View(vm);
            }
        }


    }
}

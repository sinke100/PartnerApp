using Microsoft.AspNetCore.Mvc;
using PartnerApp.Data.Repositories;
using PartnerApp.ViewModels;
using System.Globalization;

namespace PartnerApp.Controllers
{
    public class PoliciesController : Controller
    {
        private readonly PolicyRepository _policies;

        public PoliciesController(PolicyRepository policies)
        {
            _policies = policies;
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int partnerId, PolicyCreateVm vm)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var policyId = await _policies.CreateAsync(partnerId, vm);
            var stats = await _policies.GetStatsAsync(partnerId);

            Response.Cookies.Append("lastPartnerHi", partnerId.ToString(), new CookieOptions
            {
                HttpOnly = false,   // also changed from JS
                IsEssential = true,
                Path = "/",
                MaxAge = TimeSpan.FromDays(7)
            });

            // Return aggregates so client can update the star in real-time
            return Json(new
            {
                policyId,
                partnerId,
                policyCount = stats.PolicyCount,
                policyTotalAmount = stats.PolicyTotalAmount,
                policyMaxAmount = stats.PolicyMaxAmount
            });
        }
    }
}

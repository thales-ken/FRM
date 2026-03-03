using Microsoft.AspNetCore.Mvc;
using FRM.Models;
using FRM.Business.Services;

namespace FRM.Web.Controllers
{
    public class FraudCasesController : Controller
    {
        private readonly IFraudCaseService _fraudCaseService;
        private readonly IRiskAssessmentService _riskAssessmentService;
        private readonly ILogger<FraudCasesController> _logger;

        public FraudCasesController(
            IFraudCaseService fraudCaseService,
            IRiskAssessmentService riskAssessmentService,
            ILogger<FraudCasesController> logger)
        {
            _fraudCaseService = fraudCaseService;
            _riskAssessmentService = riskAssessmentService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var cases = await _fraudCaseService.GetAllCasesAsync();
                return View(cases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving fraud cases");
                ViewBag.Error = $"Error loading fraud cases: {ex.Message}";
                return View(new List<FraudCase>());
            }
        }

        public async Task<IActionResult> OpenCases()
        {
            try
            {
                var cases = await _fraudCaseService.GetOpenCasesAsync();
                return View(cases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving open cases");
                ViewBag.Error = "Error loading open cases.";
                return View(new List<FraudCase>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var fraudCase = await _fraudCaseService.GetCaseAsync(id);
                if (fraudCase == null)
                    return NotFound();

                return View(fraudCase);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving fraud case details");
                return StatusCode(500, "Error loading case details");
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,FraudType,Priority,ReportedBy,ReportedByEmail,EstimatedAmount")] FraudCase fraudCase)
        {
            // Remove validation errors for auto-generated fields
            ModelState.Remove("CaseNumber");
            ModelState.Remove("CreatedBy");
            ModelState.Remove("ModifiedBy");
            ModelState.Remove("Evidence");
            ModelState.Remove("Investigations");
            ModelState.Remove("RiskAssessments");

            if (ModelState.IsValid)
            {
                try
                {
                    fraudCase.DateReported = DateTime.UtcNow;
                    await _fraudCaseService.CreateCaseAsync(fraudCase);
                    _logger.LogInformation($"Fraud case created: {fraudCase.CaseNumber}");
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating fraud case");
                    ViewBag.Error = $"Error creating fraud case: {ex.InnerException?.Message ?? ex.Message}";
                }
            }
            return View(fraudCase);
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var fraudCase = await _fraudCaseService.GetCaseAsync(id);
                if (fraudCase == null)
                    return NotFound();

                return View(fraudCase);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving fraud case for edit");
                return StatusCode(500);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,FraudType,Priority,Status,ReportedBy,ReportedByEmail,EstimatedAmount")] FraudCase fraudCase)
        {
            if (id != fraudCase.Id)
                return NotFound();

            // Remove validation errors for auto-generated fields
            ModelState.Remove("CaseNumber");
            ModelState.Remove("CreatedBy");
            ModelState.Remove("ModifiedBy");
            ModelState.Remove("Evidence");
            ModelState.Remove("Investigations");
            ModelState.Remove("RiskAssessments");
            ModelState.Remove("DateReported");
            ModelState.Remove("DateDiscovered");
            ModelState.Remove("CreatedDate");

            if (ModelState.IsValid)
            {
                try
                {
                    await _fraudCaseService.UpdateCaseAsync(fraudCase);
                    return RedirectToAction(nameof(Details), new { id = fraudCase.Id });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating fraud case");
                    ModelState.AddModelError("", "Error updating fraud case");
                }
            }
            return View(fraudCase);
        }

        [HttpPost]
        public async Task<IActionResult> CloseCase(int id)
        {
            try
            {
                await _fraudCaseService.CloseCaseAsync(id);
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error closing fraud case");
                return StatusCode(500, "Error closing case");
            }
        }
    }
}

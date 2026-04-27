using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.DTOs.Requests;
using WebApplication1.Core.Abstractions;

namespace WebApplication1.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IReportGenerator _reportGenerator;
        private readonly IWebHostEnvironment _env;

        public ReportController(IReportGenerator reportGenerator, IWebHostEnvironment env)
        {
            _reportGenerator = reportGenerator;
            _env = env;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateReport([FromForm] ReportRequestDto reportData)
        {
            try
            {
                var templatePath = Path.Combine(_env.ContentRootPath, "Templates", "ReportTemplate.docx");
                var reportBytes = await _reportGenerator.GenerateFromDtoAsync(reportData, templatePath);

                return File(
                    reportBytes,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.docx"
                );
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
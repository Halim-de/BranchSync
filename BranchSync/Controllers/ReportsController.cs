using Microsoft.AspNetCore.Mvc;
using BranchSync.Models;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private static readonly Dictionary<string, string> StoreApiKeys = new Dictionary<string, string>
    {
        { "1234567890", "key123" }, // مثال لمتجر برقم هاتف 1234567890
        { "0987654321", "key098" }  // مثال لمتجر آخر
    };

    [HttpGet("ping")]
    public IActionResult Ping()
    {
        var authHeader = Request.Headers["Authorization"].ToString();
        if (!authHeader.StartsWith("Bearer "))
            return Unauthorized();
        var apiKey = authHeader.Substring("Bearer ".Length);
        if (!StoreApiKeys.Values.Contains(apiKey))
            return Unauthorized();
        return Ok("Pong");
    }

    [HttpPost("daily")]
    public IActionResult PostDailyReport([FromBody] DailyReportDto report)
    {
        var authHeader = Request.Headers["Authorization"].ToString();
        if (!authHeader.StartsWith("Bearer "))
            return Unauthorized();
        var apiKey = authHeader.Substring("Bearer ".Length);
        if (!StoreApiKeys.ContainsKey(report.StoreId) || StoreApiKeys[report.StoreId] != apiKey)
            return Unauthorized();

        // هنا، حفظ التقرير في قاعدة بيانات أو ملف
        // للعرض التوضيحي، فقط طباعة
        Console.WriteLine($"تم استلام تقرير للمتجر {report.StoreId}");
        return Ok("تم استلام التقرير");
    }
}

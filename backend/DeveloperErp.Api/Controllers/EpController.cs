using DeveloperErp.Api.Data;
using DeveloperErp.Api.Models;
using DeveloperErp.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeveloperErp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EpController(AppDbContext db, RiskAnalysisService riskAnalysisService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExecutionPackage>>> GetAll()
        => Ok(await db.ExecutionPackages.AsNoTracking().ToListAsync());

    [HttpGet("dashboard")]
    public async Task<ActionResult<object>> GetDashboard()
    {
        var eps = await db.ExecutionPackages.AsNoTracking().ToListAsync();
        var risks = riskAnalysisService.Analyze(eps).ToList();

        var cashflow = eps.GroupBy(x => x.PlannedFinish.Month)
            .OrderBy(g => g.Key)
            .Select(g => new
            {
                Месяц = g.Key,
                Поток = g.Sum(x => x.ВлияниеНаДенежныйПоток)
            });

        var statusData = eps.GroupBy(x => x.Статус).Select(g => new { Статус = g.Key.ToString(), Количество = g.Count() });

        return Ok(new
        {
            ВсегоEP = eps.Count,
            ОбщийПлан = eps.Sum(x => x.ПлановаяСумма),
            ОбщийФакт = eps.Sum(x => x.ФактическаяСумма),
            Cashflow = cashflow,
            StatusData = statusData,
            TopRisks = risks.OrderByDescending(x => x.ВероятностьСрываСроков + x.ВероятностьБлокировки).Take(5)
        });
    }

    [HttpGet("architecture")]
    public async Task<ActionResult<object>> GetArchitectureLinks()
    {
        var elements = await db.ArchitectureElements.AsNoTracking().ToListAsync();
        var links = await db.ArchitectureRelationships.AsNoTracking().ToListAsync();
        return Ok(new { elements, links });
    }
}

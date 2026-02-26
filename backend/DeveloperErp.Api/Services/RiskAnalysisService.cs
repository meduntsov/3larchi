using DeveloperErp.Api.Models;

namespace DeveloperErp.Api.Services;

public record EpRiskResult(
    Guid EpId,
    string КодЕР,
    string Название,
    double ВероятностьСрываСроков,
    double ВероятностьБлокировки,
    string Обоснование,
    string УровеньРиска);

public class RiskAnalysisService
{
    public IEnumerable<EpRiskResult> Analyze(IEnumerable<ExecutionPackage> eps)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return eps.Select(ep =>
        {
            var planDuration = Math.Max(1, ep.PlannedFinish.DayNumber - ep.PlannedStart.DayNumber);
            var overdueDays = Math.Max(0, today.DayNumber - ep.PlannedFinish.DayNumber);
            var budgetOverrun = ep.ПлановаяСумма == 0 ? 0 : (double)((ep.ФактическаяСумма - ep.ПлановаяСумма) / ep.ПлановаяСумма);
            var blockedFactor = ep.Статус == EpStatus.Блокирован ? 0.35 : 0;
            var riskStatusFactor = ep.Статус == EpStatus.Риск ? 0.25 : 0;
            var overdueFactor = Math.Min(0.4, (double)overdueDays / (planDuration * 2));
            var financeFactor = ep.ТипЕР == EpType.Финансовый && ep.ПроцентнаяСтавка is > 19 ? 0.15 : 0;
            var dependencyFactor = ep.ПредшественникЕрId.HasValue ? 0.1 : 0.03;
            var varianceFactor = Math.Clamp(budgetOverrun, 0, 0.3);

            var scheduleRisk = Math.Clamp(0.1 + overdueFactor + dependencyFactor + riskStatusFactor + varianceFactor, 0.05, 0.98);
            var blockingRisk = Math.Clamp(0.05 + blockedFactor + financeFactor + varianceFactor + dependencyFactor, 0.03, 0.97);

            var total = (scheduleRisk + blockingRisk) / 2;
            var level = total switch
            {
                >= 0.66 => "Высокий",
                >= 0.4 => "Средний",
                _ => "Низкий"
            };

            var reason = $"Просрочка: {overdueDays} дн.; отклонение бюджета: {budgetOverrun:P0}; статус: {ep.Статус}";

            return new EpRiskResult(ep.Id, ep.КодЕР, ep.Название, Math.Round(scheduleRisk, 2), Math.Round(blockingRisk, 2), reason, level);
        });
    }
}

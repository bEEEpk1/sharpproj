using System.Globalization;
using System.Text;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.services;

/// <summary>
/// Сервис формирования текстового подтверждения по договору доступа.
/// </summary>
public class ReceiptService : IReceiptService
{
    public ReceiptFile BuildContractReceipt(AccessContract contract)
    {
        var sb = new StringBuilder();
        sb.AppendLine("RUT FITNESS CLUB");
        sb.AppendLine("Подтверждение договора доступа");
        sb.AppendLine("----------------------------------------");
        sb.AppendLine($"Договор: {contract.Id}");
        sb.AppendLine($"Владелец: {contract.HolderName} ({contract.HolderType})");
        sb.AppendLine($"Тариф: {contract.PlanName}");
        sb.AppendLine($"Статус: {contract.Status}");
        sb.AppendLine($"Дата начала: {contract.StartDateUtc:yyyy-MM-dd HH:mm:ss} UTC");
        sb.AppendLine($"Дата окончания: {(contract.EndDateUtc is null ? "бессрочно" : contract.EndDateUtc.Value.ToString("yyyy-MM-dd HH:mm:ss 'UTC'", CultureInfo.InvariantCulture))}");
        sb.AppendLine($"Осталось посещений: {(contract.RemainingVisits is null ? "безлимит" : contract.RemainingVisits.ToString())}");
        sb.AppendLine($"Цена: {contract.PriceSnapshot:0.00} RUB");
        sb.AppendLine("----------------------------------------");
        sb.AppendLine("Спасибо, что пользуетесь RUT Fitness Club.");

        return new ReceiptFile
        {
            Content = Encoding.UTF8.GetBytes(sb.ToString()),
            ContentType = "text/plain; charset=utf-8",
            FileName = $"contract-{contract.Id}.txt"
        };
    }
}

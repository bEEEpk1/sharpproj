namespace rut_fitness_club.net.model;

/// <summary>
/// Текстовый файл, который API отдает клиенту как подтверждение операции.
/// </summary>
public class ReceiptFile
{
    public byte[] Content { get; init; } = [];
    public string ContentType { get; init; } = "text/plain; charset=utf-8";
    public string FileName { get; init; } = "receipt.txt";
}

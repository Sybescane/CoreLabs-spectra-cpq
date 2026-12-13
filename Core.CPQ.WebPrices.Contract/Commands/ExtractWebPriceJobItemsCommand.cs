using CoreLabs.Cqrs;

namespace Core.CPQ.WebPrices.Contract.Commands;

/// <summary>
/// CQRS-команда WebPrices.
/// </summary>
public sealed record ExtractWebPriceJobItemsCommand(Guid JobId) : ICommand;

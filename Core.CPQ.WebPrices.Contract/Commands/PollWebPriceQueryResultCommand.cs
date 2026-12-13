using CoreLabs.Cqrs;

namespace Core.CPQ.WebPrices.Contract.Commands;

/// <summary>
/// CQRS-команда WebPrices.
/// </summary>
public sealed record PollWebPriceQueryResultCommand(Guid QueryResultId) : ICommand;

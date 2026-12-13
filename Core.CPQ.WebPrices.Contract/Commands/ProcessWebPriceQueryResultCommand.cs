using CoreLabs.Cqrs;

namespace Core.CPQ.WebPrices.Contract.Commands;

/// <summary>
/// CQRS-команда WebPrices для обработки уникального query result внутри задачи.
/// </summary>
public sealed record ProcessWebPriceQueryResultCommand(Guid JobId, Guid QueryResultId) : ICommand;

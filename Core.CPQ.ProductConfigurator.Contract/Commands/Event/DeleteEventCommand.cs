using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.Event;

public record DeleteEventCommand(CompanyContext Company, Guid EventId) : ICommand;

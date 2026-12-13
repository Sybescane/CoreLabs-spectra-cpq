namespace Core.CPQ.ProductConfigurator.Contract.Dto.Rules;

public sealed record TriggerExecutionResultDto(
    string CorrelationId,
    bool Changed,
    List<UiActionDto> Actions);
    
public enum UiMessageLevel { Info, Warning, Error }

public sealed record UiActionDto(
    UiMessageLevel Level,
    string Message,
    string? Code = null,
    string? EntityType = null,
    string? EntityId = null);
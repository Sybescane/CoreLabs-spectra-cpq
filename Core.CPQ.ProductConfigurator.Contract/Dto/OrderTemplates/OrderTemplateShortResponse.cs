namespace Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;

public record OrderTemplateShortResponse(
    Guid Id,
    string Name, 
    string Description,
    bool IsDefault,
    DateTime Updated,
    List <StatusShortResponse> Statuses);
    
public record StatusShortResponse(Guid Id, string Name, string Color);
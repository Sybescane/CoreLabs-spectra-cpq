
using Core.CPQ.ProductConfigurator.Contract.Models.Enums;

namespace Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;

public class CreateProductFieldRequest
{
    public required FieldLogicalType LogicalType { get; init; }
}
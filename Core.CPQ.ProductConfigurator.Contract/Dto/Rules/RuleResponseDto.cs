// using Core.CPQ.ProductConfigurator.Contract.DataAccess.Documents.Rules;
//
// namespace Core.CPQ.ProductConfigurator.Contract.Dto.Rules;
//
// public class RuleResponseDto
// {
//     public string Id { get; set; } = null!;
//     public string Name { get; set; } = null!;
//     public RuleTrigger Trigger { get; set; }
//     public RuleType Type { get; set; }
//     public RuleScopeDto Scope { get; set; } = new();
//     public List<RuleConditionDto> Conditions { get; set; } = [];
//     public List<RuleActionDto> Actions { get; set; } = [];
//     public bool Enabled { get; set; }
//
//     public static RuleResponseDto FromDocument(RuleDocument rule)
//     {
//         return new RuleResponseDto
//         {
//             Id = rule.Id,
//             Name = rule.Name,
//             Trigger = rule.Trigger,
//             Type = rule.Type,
//             Scope = new RuleScopeDto
//             {
//                 ProductTypeId = rule.Scope.ProductTypeId?.ToString(),
//                 ProductId = rule.Scope.ProductId?.ToString(),
//                 OrderTypeId = rule.Scope.OrderTypeId?.ToString(),
//                 Category = rule.Scope.Category
//             },
//             Conditions = rule.Conditions.Select(c => new RuleConditionDto
//             {
//                 Field = c.Field,
//                 Operator = c.Operator,
//                 Value = c.Value
//             }).ToList(),
//             Actions = rule.Actions.Select(a => new RuleActionDto
//             {
//                 ActionType = a.ActionType,
//                 Params = a.Params
//             }).ToList(),
//             Enabled = rule.Enabled
//         };
//     }
// }
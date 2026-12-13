// using Core.CPQ.ProductConfigurator.Contract.DataAccess.Documents.Rules;
//
// namespace Core.CPQ.ProductConfigurator.Contract.Dto.Rules;
//
// public record CreateRuleRequestDto
// {
//     public string Name { get; set; } = null!;
//     public RuleTrigger Trigger { get; set; }
//     public RuleType Type { get; set; }
//     public RuleScopeDto Scope { get; set; } = new();
//     public List<RuleConditionDto> Conditions { get; set; } = [];
//     public List<RuleActionDto> Actions { get; set; } = [];
// }
//
// public record RuleScopeDto
// {
//     public string? ProductTypeId { get; set; }
//     public string? ProductId { get; set; }
//     public string? OrderTypeId { get; set; }
//     public string? Category { get; set; }
// }
//
// public record RuleConditionDto
// {
//     public string Field { get; set; } = null!;
//     public ConditionOperator Operator { get; set; }
//     public string Value { get; set; } = null!;
// }
//
// public record RuleActionDto
// {
//     public RuleActionType ActionType { get; set; }
//     public Dictionary<string, object> Params { get; set; } = new();
// }
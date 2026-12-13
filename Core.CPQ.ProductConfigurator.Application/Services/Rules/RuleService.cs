// using Core.CPQ.Framework.Auth.Contracts;
// using Core.CPQ.Framework.Common.Exceptions;
// using Core.CPQ.ProductConfigurator.Contract.DataAccess;
// using Core.CPQ.ProductConfigurator.Contract.DataAccess.Documents.Rules;
// using Core.CPQ.ProductConfigurator.Contract.Dto.Rules;
// using Core.CPQ.ProductConfigurator.Contract.Services;
//
// namespace Core.CPQ.ProductConfigurator.Application.Services.Rules;
//
// public class RuleService : IRuleService
// {
//     private readonly IRuleWriteDbOperations _writeDbOperations;
//     private readonly IRuleGetDbOperations _getDbOperations;
//     private readonly ICurrentUserService _currentUserService;
//
//     public RuleService(
//         IRuleWriteDbOperations writeDbOperations,
//         IRuleGetDbOperations getDbOperations,
//         ICurrentUserService currentUserService)
//     {
//         _writeDbOperations = writeDbOperations;
//         _getDbOperations = getDbOperations;
//         _currentUserService = currentUserService;
//     }
//
//     public async Task<string> CreateRuleAsync(CreateRuleRequestDto dto)
//     {
//         if (dto is null) throw new ArgumentNullException(nameof(dto));
//         if (string.IsNullOrWhiteSpace(dto.Name)) throw new ArgumentException("Требуется указать Name");
//
//         var entity = new RuleDocument
//         {
//             CompanyId = _currentUserService.CompanyId!,
//             Name = dto.Name.Trim(),
//             Trigger = dto.Trigger,
//             Type = dto.Type,
//             Scope = new RuleScope
//             {
//                 ProductTypeId = dto.Scope.ProductTypeId,
//                 ProductId = dto.Scope.ProductId,
//                 OrderTypeId = dto.Scope.OrderTypeId,
//                 Category = dto.Scope.Category
//             },
//             Conditions = dto.Conditions.Select(c => new RuleCondition
//             {
//                 Field = c.Field,
//                 Operator = c.Operator,
//                 Value = c.Value
//             }).ToList(),
//             Actions = dto.Actions.Select(a => new RuleAction
//             {
//                 ActionType = a.ActionType,
//                 Params = a.Params
//             }).ToList(),
//             Enabled = true
//         };
//
//         var id = await _writeDbOperations.InsertAsync(entity);
//         return id;
//     }
//
//     public async Task<List<RuleResponseDto>> GetAllRulesAsync()
//     {
//         var filter = _getDbOperations.Filter.Eq(x => x.CompanyId, _currentUserService.CompanyId);
//         var docs = await _getDbOperations.GetAllAsync(filter);
//         return docs.Select(RuleResponseDto.FromDocument).ToList();
//     }
//
//     public async Task<RuleResponseDto?> GetRuleByIdAsync(string id)
//     {
//         if (string.IsNullOrWhiteSpace(id)) return null;
//         var doc = await _getDbOperations.GetByIdAsync(id);
//         if (doc is null) return null;
//         if (doc.CompanyId != _currentUserService.CompanyId) throw new ForbiddenAccessException();
//         return RuleResponseDto.FromDocument(doc);
//     }
//
//     public async Task<bool> UpdateRuleAsync(UpdateRuleRequestDto dto)
//     {
//         if (dto is null) throw new ArgumentNullException(nameof(dto));
//         if (string.IsNullOrWhiteSpace(dto.Id)) throw new ArgumentException("Требуется Id");
//
//         var existing = await _getDbOperations.GetByIdAsync(dto.Id);
//         if (existing is null) throw new InvalidOperationException("Rule not found");
//         if (existing.CompanyId != _currentUserService.CompanyId) throw new ForbiddenAccessException();
//
//         var updates = new List<UpdateDefinition<RuleDocument>>();
//
//         if (!string.IsNullOrWhiteSpace(dto.Name))
//             updates.Add(_writeDbOperations.U.Set(x => x.Name, dto.Name.Trim()));
//
//         if (dto.Trigger.HasValue)
//             updates.Add(_writeDbOperations.U.Set(x => x.Trigger, dto.Trigger.Value));
//
//         if (dto.Type.HasValue)
//             updates.Add(_writeDbOperations.U.Set(x => x.Type, dto.Type.Value));
//
//         if (dto.Scope is not null)
//             updates.Add(_writeDbOperations.U.Set(x => x.Scope, new RuleScope
//             {
//                 ProductTypeId = dto.Scope.ProductTypeId,
//                 ProductId = dto.Scope.ProductId,
//                 OrderTypeId = dto.Scope.OrderTypeId,
//                 Category = dto.Scope.Category
//             }));
//
//         if (dto.Conditions is not null)
//             updates.Add(_writeDbOperations.U.Set(x => x.Conditions, dto.Conditions.Select(c => new RuleCondition
//             {
//                 Field = c.Field,
//                 Operator = c.Operator,
//                 Value = c.Value
//             }).ToList()));
//
//         if (dto.Actions is not null)
//             updates.Add(_writeDbOperations.U.Set(x => x.Actions, dto.Actions.Select(a => new RuleAction
//             {
//                 ActionType = a.ActionType,
//                 Params = a.Params
//             }).ToList()));
//
//         if (dto.Enabled.HasValue)
//             updates.Add(_writeDbOperations.U.Set(x => x.Enabled, dto.Enabled.Value));
//
//         if (!updates.Any()) return true; // nothing to update
//
//         var combined = _writeDbOperations.U.Combine(updates);
//         await _writeDbOperations.UpdateAsync(existing.Id, combined);
//         return true;
//     }
//
//     public async Task<bool> DeleteRuleAsync(DeleteRuleRequestDto dto)
//     {
//         if (dto is null) throw new ArgumentNullException(nameof(dto));
//         if (string.IsNullOrWhiteSpace(dto.Id)) throw new ArgumentException("Требуется Id");
//
//         var existing = await _getDbOperations.GetByIdAsync(dto.Id);
//         if (existing is null) return true; // идемпотентно
//         if (existing.CompanyId != _currentUserService.CompanyId) throw new ForbiddenAccessException();
//
//         await _writeDbOperations.DeleteByIdAsync(existing.Id);
//         return true;
//     }
// }

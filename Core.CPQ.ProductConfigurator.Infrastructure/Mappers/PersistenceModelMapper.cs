using System.Text.Json;
using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Mappers;

internal static class PersistenceModelMapper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new FieldConfigJsonConverter() }
    };

    private sealed record ProductPriceSnapshotPackagingPersistenceItem(
        int UnitsPerPack,
        double PackPrice,
        int PacksCount);

    public static Audit ToEntity(this AuditInfo model)
    {
        return new Audit
        {
            CreatedAt = model.CreatedAt,
            CreatedBy = model.CreatedBy.ToString(),
            UpdatedAt = model.UpdatedAt,
            UpdatedBy = model.UpdatedBy.ToString()
        };
    }

    public static AuditInfo ToDomainAuditInfo(this Audit entity)
    {
        return AuditInfo.Restore(
            entity.CreatedAt,
            Guid.Parse(entity.CreatedBy),
            entity.UpdatedAt,
            Guid.Parse(entity.UpdatedBy));
    }

    private static FieldStorageType ToEntityFieldStorageType(FieldConfig config)
    {
        return config switch
        {
            NumberFieldConfig => FieldStorageType.Number,
            SwitchFieldConfig => FieldStorageType.Boolean,
            DateTimeFieldConfig => FieldStorageType.Date,
            _ => FieldStorageType.Text
        };
    }

    public static FieldValue ToModel(this FieldValueEntity entity)
    {
        return FieldValue.Restore(
            entity.Id,
            entity.CompanyId,
            entity.OwnerType,
            entity.OwnerId,
            entity.FormId,
            entity.FieldId,
            entity.ValueString,
            entity.ValueNumber,
            entity.ValueBool,
            entity.ValueDateTime,
            entity.ValueGuid,
            entity.ValueJson);
    }

    public static FieldValueEntity ToEntity(this FieldValue model)
    {
        return new FieldValueEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            OwnerType = model.OwnerType,
            OwnerId = model.OwnerId,
            FormId = model.FormId,
            FieldId = model.FieldId,
            ValueString = model.ValueString,
            ValueNumber = model.ValueNumber,
            ValueBool = model.ValueBool,
            ValueDateTime = model.ValueDateTime,
            ValueGuid = model.ValueGuid,
            ValueJson = model.ValueJson
        };
    }

    public static OrderTemplate ToModel(this OrderTemplateEntity entity)
    {
        return OrderTemplate.Restore(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Description,
            entity.Version,
            entity.IsDefault,
            entity.AuditInfo.ToDomainAuditInfo(),
            entity.Forms.Select(ToModel),
            entity.Statuses.Select(ToModel));
    }

    public static OrderTemplateEntity ToEntity(this OrderTemplate model)
    {
        return new OrderTemplateEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            Name = model.Name,
            Description = model.Description,
            Version = model.Version,
            IsDefault = model.IsDefault,
            Forms = model.Forms.Select(ToEntity).ToList(),
            Statuses = model.Statuses.Select(ToEntity).ToList(),
            AuditInfo = model.AuditInfo.ToEntity()
        };
    }

    public static OrderForm ToModel(this OrderFormEntity entity)
    {
        return OrderForm.Restore(
            entity.Id,
            entity.OrderTemplateId,
            entity.Name,
            entity.Order,
            entity.Fields.Select(ToModel));
    }

    public static OrderFormEntity ToEntity(this OrderForm model)
    {
        return new OrderFormEntity
        {
            Id = model.Id,
            OrderTemplateId = model.OrderTemplateId,
            Name = model.Name,
            Order = model.Order,
            Fields = model.Fields.Select(field => field.ToOrderFormFieldEntity(model.Id)).ToList()
        };
    }

    public static FieldDefinition ToModel(this OrderFormFieldEntity entity)
    {
        return FieldDefinition.Restore(
            entity.Id,
            entity.Key,
            entity.Name,
            entity.Description,
            entity.IsRequired,
            JsonSerializer.Deserialize<Domain.Fields.FieldConfigs.FieldConfig>(
                entity.ConfigJson,
                JsonOptions)!,
            entity.Order);
    }

    public static OrderFormFieldEntity ToOrderFormFieldEntity(this FieldDefinition model, Guid formId)
    {
        return new OrderFormFieldEntity
        {
            Id = model.Id,
            FormId = formId,
            Key = model.Key,
            Name = model.Name,
            Description = model.Description,
            IsRequired = model.IsRequired,
            Type = model.Type,
            StorageType = ToEntityFieldStorageType(model.Config),
            ConfigJson = JsonSerializer.Serialize(model.Config, JsonOptions),
            Order = model.Order
        };
    }

    public static OrderStatus ToModel(this OrderStatusEntity entity)
    {
        var status = OrderStatus.Restore(
            entity.Id,
            entity.OrderTemplateId,
            entity.CompanyId,
            entity.Name,
            entity.Color,
            entity.IsStarted,
            entity.IsFinal);

        foreach (var transition in entity.TransitionsFrom.Where(x => x.ToStatus is not null))
            status.AllowTransitionTo(transition.ToStatus.ToDomainOrderStatus());

        return status;
    }

    public static OrderStatusEntity ToEntity(this OrderStatus model)
    {
        return new OrderStatusEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            OrderTemplateId = model.OrderTemplateId,
            Name = model.Name,
            Color = model.Color,
            IsStarted = model.IsStarted,
            IsFinal = model.IsFinal,
            TransitionsFrom = model.AllowedTransitionIds.Select(toId => new OrderStatusTransitionEntity
            {
                FromStatusId = model.Id,
                ToStatusId = toId
            }).ToList()
        };
    }

    public static OrderStatusEntity ToEntityWithoutTransitions(this OrderStatus model)
    {
        return new OrderStatusEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            OrderTemplateId = model.OrderTemplateId,
            Name = model.Name,
            Color = model.Color,
            IsStarted = model.IsStarted,
            IsFinal = model.IsFinal
        };
    }

    public static Order ToModel(this OrderEntity entity)
    {
        return Order.Restore(
            entity.Id,
            entity.CompanyId,
            entity.Number,
            entity.TemplateId,
            entity.CurrentStatusId,
            entity.AuditInfo.ToDomainAuditInfo(),
            entity.CurrentStatus?.ToModel(),
            entity.Variants.Select(ToModel));
    }

    public static OrderEntity ToEntity(this Order model)
    {
        return new OrderEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            Number = model.Number,
            TemplateId = model.TemplateId,
            CurrentStatusId = model.CurrentStatusId,
            AuditInfo = model.AuditInfo.ToEntity(),
            Variants = model.Variants.Select(ToEntity).ToList()
        };
    }

    public static OrderStatus ToDomainOrderStatus(this OrderStatusEntity entity)
    {
        return OrderStatus.Restore(
            entity.Id,
            entity.OrderTemplateId,
            entity.CompanyId,
            entity.Name,
            entity.Color,
            entity.IsStarted,
            entity.IsFinal);
    }

    public static OrderComment ToModel(this OrderCommentEntity entity)
    {
        return OrderComment.Restore(
            entity.Id,
            entity.CompanyId,
            entity.OrderId,
            entity.ContentJson,
            entity.AuthorId,
            entity.AuthorName,
            entity.CreatedAt,
            entity.IsDeleted);
    }

    public static OrderCommentEntity ToEntity(this OrderComment model)
    {
        return new OrderCommentEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            OrderId = model.OrderId,
            ContentJson = model.ContentJson,
            AuthorId = model.AuthorId,
            AuthorName = model.AuthorName,
            CreatedAt = model.CreatedAt,
            IsDeleted = model.IsDeleted
        };
    }

    public static OrderVariant ToModel(this OrderVariantEntity entity)
    {
        return OrderVariant.Restore(
            entity.Id,
            entity.CompanyId,
            entity.OrderId,
            entity.IsPriority);
    }

    public static OrderVariantEntity ToEntity(this OrderVariant model)
    {
        return new OrderVariantEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            OrderId = model.OrderId,
            IsPriority = model.IsPriority
        };
    }

    public static ProductCategory ToModel(this ProductCategoryEntity entity) =>
        new(entity.Id, entity.CompanyId, entity.Name, entity.ParentCategoryId);

    public static ProductCategoryEntity ToEntity(this ProductCategory model) =>
        new()
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            Name = model.Name,
            ParentCategoryId = model.ParentCategoryId
        };

    public static Product ToModel(this ProductEntity entity) =>
        Product.Restore(
            entity.Id,
            entity.CompanyId,
            entity.OrderId,
            entity.VariantId,
            entity.ProductTemplateId,
            entity.Quantity,
            entity.AuditInfo.ToDomainAuditInfo());

    public static ProductEntity ToEntity(this Product model) =>
        new()
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            OrderId = model.OrderId,
            VariantId = model.VariantId,
            ProductTemplateId = model.ProductTemplateId,
            Quantity = model.Quantity,
            AuditInfo = model.AuditInfo.ToEntity()
        };

    public static ProductPriceSnapshot ToModel(this ProductPriceSnapshotEntity entity)
    {
        List<ProductPriceSnapshotPackagingItem> packaging = string.IsNullOrWhiteSpace(entity.PackagingJson)
            ? []
            : JsonSerializer
                .Deserialize<List<ProductPriceSnapshotPackagingPersistenceItem>>(
                    entity.PackagingJson,
                    JsonOptions)?
                .Select(x => ProductPriceSnapshotPackagingItem.Create(
                    x.UnitsPerPack,
                    x.PackPrice,
                    x.PacksCount))
                .ToList() ?? [];

        return ProductPriceSnapshot.Restore(
            entity.Id,
            entity.CompanyId,
            entity.OrderId,
            entity.VariantId,
            entity.ProductId,
            entity.ProductTemplateId,
            entity.ProductTemplateVersion,
            entity.Quantity,
            entity.Currency,
            entity.PricingMode,
            entity.CalculatedSourceType,
            entity.SelectedSourceType,
            entity.CalculatedUnitPrice,
            entity.CalculatedTotalPrice,
            entity.FinalUnitPrice,
            entity.FinalTotalPrice,
            entity.SourceName,
            entity.SourceUrl,
            entity.CalculationMessage,
            entity.IsManualOverride,
            entity.OverrideReason,
            entity.Status,
            entity.PricedAt,
            entity.SupersededAt,
            entity.SupersededBy,
            entity.AuditInfo.ToDomainAuditInfo(),
            packaging);
    }

    public static ProductPriceSnapshotEntity ToEntity(this ProductPriceSnapshot model) =>
        new()
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            OrderId = model.OrderId,
            VariantId = model.VariantId,
            ProductId = model.ProductId,
            ProductTemplateId = model.ProductTemplateId,
            ProductTemplateVersion = model.ProductTemplateVersion,
            Quantity = model.Quantity,
            Currency = model.Currency,
            PricingMode = model.PricingMode,
            CalculatedSourceType = model.CalculatedSourceType,
            SelectedSourceType = model.SelectedSourceType,
            CalculatedUnitPrice = model.CalculatedUnitPrice,
            CalculatedTotalPrice = model.CalculatedTotalPrice,
            FinalUnitPrice = model.FinalUnitPrice,
            FinalTotalPrice = model.FinalTotalPrice,
            SourceName = model.SourceName,
            SourceUrl = model.SourceUrl,
            CalculationMessage = model.CalculationMessage,
            IsManualOverride = model.IsManualOverride,
            OverrideReason = model.OverrideReason,
            Status = model.Status,
            PricedAt = model.PricedAt,
            SupersededAt = model.SupersededAt,
            SupersededBy = model.SupersededBy,
            PackagingJson = model.Packaging.Count == 0
                ? null
                : JsonSerializer.Serialize(
                    model.Packaging.Select(x => new ProductPriceSnapshotPackagingPersistenceItem(
                        x.UnitsPerPack,
                        x.PackPrice,
                        x.PacksCount)),
                    JsonOptions),
            AuditInfo = model.AuditInfo.ToEntity()
        };

    public static ProductTemplate ToModel(this ProductTemplateEntity entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.CategoryId,
            entity.Name,
            entity.Version,
            entity.Pricing.ToModel(),
            entity.Fields.Select(ToModel),
            entity.DependencyRules.Select(ToModel));

    public static ProductTemplateEntity ToEntity(this ProductTemplate model) =>
        new()
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            Name = model.Name,
            CategoryId = model.CategoryId,
            Version = model.Version,
            Fields = model.Fields.Select(field => field.ToProductTemplateFieldEntity(model.Id)).ToList(),
            DependencyRules = model.DependencyRules.Select(ToEntity).ToList(),
            Pricing = model.Pricing.ToEntity()
        };

    public static ProductTemplateEntity ToEntityWithoutRelations(this ProductTemplate model) =>
        new()
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            Name = model.Name,
            CategoryId = model.CategoryId,
            Version = model.Version
        };

    public static FieldDefinition ToModel(this ProductTemplateFieldEntity entity) =>
        FieldDefinition.Restore(
            entity.Id,
            entity.Key,
            entity.Name,
            entity.Description,
            entity.IsRequired,
            JsonSerializer.Deserialize<FieldConfig>(
                entity.ConfigJson,
                JsonOptions)!,
            entity.Order);

    public static ProductTemplateFieldEntity ToProductTemplateFieldEntity(
        this FieldDefinition model,
        Guid productTemplateId) =>
        new()
        {
            Id = model.Id,
            ProductTemplateId = productTemplateId,
            Key = model.Key,
            Name = model.Name,
            Description = model.Description,
            IsRequired = model.IsRequired,
            Type = model.Type,
            StorageType = ToEntityFieldStorageType(model.Config),
            ConfigJson = JsonSerializer.Serialize(model.Config, JsonOptions),
            Order = model.Order,
        };

    public static ProductDependencyRule ToModel(this ProductDependencyRuleEntity entity) =>
        ProductDependencyRule.Restore(
            entity.Id,
            entity.ProductTemplateId,
            entity.TargetProductTemplateId,
            entity.QuantityFormula,
            entity.ConditionFormula);

    public static ProductDependencyRuleEntity ToEntity(this ProductDependencyRule model) =>
        new()
        {
            Id = model.Id,
            ProductTemplateId = model.ProductTemplateId,
            TargetProductTemplateId = model.TargetProductTemplateId,
            QuantityFormula = model.QuantityFormula,
            ConditionFormula = model.ConditionFormula
        };

    public static ProductPricing ToModel(this ProductPricingDefinitionEntity entity) =>
        new(
            entity.BasePrice,
            entity.UnitPriceFormula,
            entity.PricingMode,
            entity.UnitOptions.Select(ToModel));

    public static ProductPricingDefinitionEntity ToEntity(this ProductPricing model) =>
        new()
        {
            BasePrice = model.BasePrice,
            UnitPriceFormula = model.UnitPriceFormula,
            PricingMode = model.PricingMode,
            UnitOptions = model.UnitOptions.Select(ToEntity).ToList()
        };

    public static ProductUnitOption ToModel(this ProductUnitOptionEntity entity) =>
        new(entity.Id, entity.UnitsPerPack, entity.PackPrice);

    public static ProductUnitOptionEntity ToEntity(this ProductUnitOption model) =>
        new()
        {
            Id = model.Id,
            UnitsPerPack = model.UnitsPerPack,
            PackPrice = model.PackPrice
        };

    public static EventTemplate ToModel(this EventTemplateEntity entity)
    {
        return EventTemplate.Restore(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Description,
            entity.Version,
            entity.IsDefault,
            entity.AuditInfo.ToDomainAuditInfo(),
            entity.Fields.Select(ToModel),
            entity.Statuses.Select(ToModel));
    }

    public static EventTemplateEntity ToEntity(this EventTemplate model)
    {
        return new EventTemplateEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            Name = model.Name,
            Description = model.Description,
            Version = model.Version,
            IsDefault = model.IsDefault,
            Fields = model.Fields.Select(field => field.ToEventTemplateFieldEntity(model.Id)).ToList(),
            Statuses = model.Statuses.Select(ToEntity).ToList(),
            AuditInfo = model.AuditInfo.ToEntity()
        };
    }

    public static FieldDefinition ToModel(this EventTemplateFieldEntity entity)
    {
        return FieldDefinition.Restore(
            entity.Id,
            entity.Key,
            entity.Name,
            entity.Description,
            entity.IsRequired,
            JsonSerializer.Deserialize<FieldConfig>(
                entity.ConfigJson,
                JsonOptions)!,
            entity.Order);
    }

    public static EventTemplateFieldEntity ToEventTemplateFieldEntity(
        this FieldDefinition model,
        Guid eventTemplateId)
    {
        return new EventTemplateFieldEntity
        {
            Id = model.Id,
            EventTemplateId = eventTemplateId,
            Key = model.Key,
            Name = model.Name,
            Description = model.Description,
            IsRequired = model.IsRequired,
            Type = model.Type,
            StorageType = ToEntityFieldStorageType(model.Config),
            ConfigJson = JsonSerializer.Serialize(model.Config, JsonOptions),
            Order = model.Order,
        };
    }

    public static EventStatus ToModel(this EventStatusEntity entity)
    {
        var status = EventStatus.Restore(
            entity.Id,
            entity.EventTemplateId,
            entity.CompanyId,
            entity.Name,
            entity.Color,
            entity.IsStarted,
            entity.IsFinal);

        foreach (var transition in entity.TransitionsFrom)
            status.AllowTransitionTo(transition.ToStatusId);

        return status;
    }

    public static EventStatusEntity ToEntity(this EventStatus model)
    {
        return new EventStatusEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            EventTemplateId = model.EventTemplateId,
            Name = model.Name,
            Color = model.Color,
            IsStarted = model.IsStarted,
            IsFinal = model.IsFinal,
            TransitionsFrom = model.AllowedTransitionIds.Select(toId => new EventStatusTransitionEntity
            {
                FromStatusId = model.Id,
                ToStatusId = toId
            }).ToList()
        };
    }

    public static Event ToModel(this EventEntity entity)
    {
        return Event.Restore(
            entity.Id,
            entity.CompanyId,
            entity.TemplateId,
            entity.CurrentStatusId,
            entity.EventName,
            entity.StartedAt,
            entity.EndsAt,
            entity.DataJson,
            entity.AuditInfo.ToDomainAuditInfo(),
            entity.CurrentStatus?.ToModel(),
            entity.ExecutorId);
    }

    public static EventEntity ToEntity(this Event model)
    {
        return new EventEntity
        {
            Id = model.Id,
            CompanyId = model.CompanyId,
            TemplateId = model.TemplateId,
            CurrentStatusId = model.CurrentStatusId,
            EventName = model.EventName,
            StartedAt = model.StartedAt,
            EndsAt = model.EndsAt,
            ExecutorId = model.ExecutorId,
            DataJson = model.DataJson,
            AuditInfo = model.AuditInfo.ToEntity()
        };
    }
}

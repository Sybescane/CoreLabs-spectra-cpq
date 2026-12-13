using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Handlers.Event;
using Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplateStatuses;
using Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplates;
using Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateFields;
using Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateStatuses;
using Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplates;
using Core.CPQ.ProductConfigurator.Application.Handlers.Orders;
using Core.CPQ.ProductConfigurator.Application.Handlers.OrderVariants;
using Core.CPQ.ProductConfigurator.Application.Handlers.ProductCategories;
using Core.CPQ.ProductConfigurator.Application.Dto.OrderVariants;
using Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateForms;
using Core.CPQ.ProductConfigurator.Application.Queries.OrderVariants;
using Core.CPQ.ProductConfigurator.Application.Helpers;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;
using Core.CPQ.ProductConfigurator.Application.Services.OrderComment;
using Core.CPQ.ProductConfigurator.Application.Services.ProductPriceSnapshots;
using Core.CPQ.ProductConfigurator.Application.Services.Products;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates.DependencyRules;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateFields;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;
using Core.CPQ.ProductConfigurator.Contract.Commands.Orders;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderVariants;
using Core.CPQ.ProductConfigurator.Contract.Commands.Event;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;
using Core.CPQ.ProductConfigurator.Contract.Commands.ProductCategories;
using Core.CPQ.ProductConfigurator.Contract.Dto.Event;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplateStatus;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateFields;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductCategories;
using Core.CPQ.ProductConfigurator.Contract.Models;
using Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplates;
using Core.CPQ.ProductConfigurator.Contract.Queries.Event;
using Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplateStatuses;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateStatuses;
using Core.CPQ.ProductConfigurator.Contract.Queries.Orders;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateForms;
using Core.CPQ.ProductConfigurator.Contract.Queries.ProductCategories;
using Core.CPQ.ProductConfigurator.Contract.Services;
using Core.CPQ.ProductConfigurator.Contract.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products.Dependencies;
using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.Application;

public static class ProductConfiguratorServiceExtension
{
    public static IServiceCollection AddProductConfiguratorService(this IServiceCollection services)
    {
        services.AddScoped<IProductTemplateService, ProductTemplateService>();
        services.AddScoped<IProductPricingService, ProductPricingService>();
        services.AddScoped<IProductTemplateDependencyService, ProductTemplateDependencyService>();

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductPriceSnapshotService, ProductPriceSnapshotService>();
        services.AddScoped<IFormulaEvaluator, FormulaEvaluator>();
        services.AddScoped<IFormulaSyntaxValidator, FormulaSyntaxValidator>();
        services.AddScoped<ProductPricingContextFactory>();
        services.AddScoped<ProductPriceCalculator>();
        services.AddScoped<OrderVariantPriceCalculator>();
        services.AddScoped<DependencyQuantityCalculator>();
        services.AddScoped<IProductPricingStrategy, SimplePricingStrategy>();
        services.AddScoped<IProductPricingStrategy, FormulaPricingStrategy>();
        services.AddScoped<IProductPricingStrategy, PackagingOptimizedPricingStrategy>();

        services.AddScoped<IOrderCommentService, OrderCommentService>();
        services.AddScoped<ICommercialOfferService, CommercialOfferService>();
        services.AddScoped<ICommercialOfferModelFactory, CommercialOfferModelFactory>();
        services.AddScoped<OrderVariantResponseBuilder>();
        services.AddScoped<CopiedProductSnapshotCreator>();

        services.AddCommandHandler<CreateOrderTemplateCommand, OrderTemplateResponse, CreateOrderTemplateCommandHandler>();
        services.AddQueryHandler<GetOrderTemplateFormsQuery, List<FormWithFieldsResponse>, GetOrderTemplateFormsQueryHandler>();
        services.AddCommandHandler<CloneOrderTemplateCommand, OrderTemplateResponse, CloneOrderTemplateCommandHandler>();
        services.AddCommandHandler<UpdateOrderTemplateInfoCommand, UpdateOrderTemplateInfoCommandHandler>();
        services.AddCommandHandler<DeleteOrderTemplateCommand, DeleteOrderTemplateCommandHandler>();
        services.AddQueryHandler<GetOrderTemplateQuery, GetOrderTemplateResult, GetOrderTemplateQueryHandler>();
        services.AddQueryHandler<GetOrderTemplateShortListQuery, List<OrderTemplateShortResponse>, GetOrderTemplateShortListQueryHandler>();
        services.AddCommandHandler<AddOrderTemplateFieldCommand, AddOrderTemplateFieldResult, AddOrderTemplateFieldCommandHandler>();
        services.AddCommandHandler<UpdateOrderTemplateFieldCommand, UpdateOrderTemplateFieldCommandHandler>();
        services.AddCommandHandler<DeleteOrderTemplateFieldCommand, DeleteOrderTemplateFieldCommandHandler>();

        services.AddCommandHandler<CreateOrderCommand, Guid, CreateOrderCommandHandler>();
        services.AddCommandHandler<UpdateOrderFieldCommand, UpdateOrderFieldCommandHandler>();
        services.AddCommandHandler<DeleteOrderCommand, DeleteOrderCommandHandler>();
        services.AddCommandHandler<UpdateOrderStatusCommand, UpdateOrderStatusCommandHandler>();
        services.AddQueryHandler<GetOrderQuery, OrderInfoResponse, GetOrderQueryHandler>();
        services.AddQueryHandler<GetOrdersQuery, List<OrderInfoResponse>, GetOrdersQueryHandler>();
        services.AddQueryHandler<GetAvailableOrderStatusTransitionsQuery, List<AvailableStatusTransitionsResponse>, GetAvailableOrderStatusTransitionsQueryHandler>();

        services.AddCommandHandler<CreateOrderVariantCommand, Guid, CreateOrderVariantCommandHandler>();
        services.AddCommandHandler<CopyOrderVariantCommand, Guid, CopyOrderVariantCommandHandler>();
        services.AddCommandHandler<DeleteOrderVariantCommand, DeleteOrderVariantCommandHandler>();
        services.AddCommandHandler<SetPriorityOrderVariantCommand, SetPriorityOrderVariantCommandHandler>();
        services.AddQueryHandler<GetOrderVariantQuery, OrderVariantResponse, GetOrderVariantQueryHandler>();
        services.AddQueryHandler<GetOrderVariantsByOrderQuery, List<OrderVariantResponse>, GetOrderVariantsByOrderQueryHandler>();

        services.AddCommandHandler<AddOrderTemplateStatusCommand, Guid, AddOrderTemplateStatusCommandHandler>();
        services.AddCommandHandler<UpdateOrderTemplateStatusCommand, UpdateOrderTemplateStatusCommandHandler>();
        services.AddCommandHandler<DeleteOrderTemplateStatusCommand, DeleteOrderTemplateStatusCommandHandler>();
        services.AddCommandHandler<DeleteOrderTemplateStatusesCommand, DeleteOrderTemplateStatusesCommandHandler>();
        services.AddCommandHandler<AddOrderTemplateStatusTransitionCommand, AddOrderTemplateStatusTransitionCommandHandler>();
        services.AddCommandHandler<RemoveOrderTemplateStatusTransitionCommand, RemoveOrderTemplateStatusTransitionCommandHandler>();
        services.AddQueryHandler<GetOrderTemplateStatusesQuery, List<StatusResponse>, GetOrderTemplateStatusesQueryHandler>();
        services.AddQueryHandler<GetOrderTemplateStatusesByTemplatesQuery, List<StatusResponse>, GetOrderTemplateStatusesByTemplatesQueryHandler>();
        services.AddQueryHandler<GetAvailableOrderTemplateStatusTransitionsQuery, List<AvailableStatusTransitionsResponse>, GetAvailableOrderTemplateStatusTransitionsQueryHandler>();

        services.AddCommandHandler<CreateProductCategoryCommand, Guid, CreateProductCategoryCommandHandler>();
        services.AddCommandHandler<UpdateProductCategoryCommand, UpdateProductCategoryCommandHandler>();
        services.AddCommandHandler<DeleteProductCategoryCommand, DeleteProductCategoryCommandHandler>();
        services.AddQueryHandler<GetProductCategoryTreeQuery, List<ProductCategoryTreeNode>, GetProductCategoryTreeQueryHandler>();

        services.AddCommandHandler<CreateEventTemplateCommand, Guid, CreateEventTemplateCommandHandler>();
        services.AddCommandHandler<UpdateEventTemplateCommand, UpdateEventTemplateCommandHandler>();
        services.AddCommandHandler<DeleteEventTemplateCommand, DeleteEventTemplateCommandHandler>();
        services.AddCommandHandler<AddEventTemplateFieldCommand, FieldDefinitionDto, AddEventTemplateFieldCommandHandler>();
        services.AddCommandHandler<UpdateEventTemplateFieldCommand, UpdateEventTemplateFieldCommandHandler>();
        services.AddCommandHandler<DeleteEventTemplateFieldCommand, DeleteEventTemplateFieldCommandHandler>();
        services.AddQueryHandler<GetAllEventTemplatesShortQuery, List<EventTemplateShortResponse>, GetAllEventTemplatesShortQueryHandler>();
        services.AddQueryHandler<GetEventTemplateQuery, EventTemplateDto, GetEventTemplateQueryHandler>();
        services.AddQueryHandler<GetEventTemplateFieldsQuery, List<FieldDefinitionDto>, GetEventTemplateFieldsQueryHandler>();

        services.AddScoped<FieldValueValidator>();
        services.AddCommandHandler<CreateEventCommand, Guid, CreateEventCommandHandler>();
        services.AddCommandHandler<AssignExecutorToEventCommand, AssignExecutorToEventCommandHandler>();
        services.AddCommandHandler<UpdateEventFieldValueCommand, UpdateEventFieldValueCommandHandler>();
        services.AddCommandHandler<UpdateEventStatusCommand, UpdateEventStatusCommandHandler>();
        services.AddCommandHandler<DeleteEventCommand, DeleteEventCommandHandler>();
        services.AddQueryHandler<GetEventsShortQuery, List<EventShortResponse>, GetEventsShortQueryHandler>();
        services.AddQueryHandler<GetEventQuery, EventResponse, GetEventQueryHandler>();
        services.AddQueryHandler<GetAvailableEventStatusTransitionsQuery, List<AvailableEventStatusTransitionResponse>, GetAvailableEventStatusTransitionsQueryHandler>();

        services.AddCommandHandler<AddEventTemplateStatusesCommand, Guid, AddEventTemplateStatusesCommandHandler>();
        services.AddCommandHandler<UpdateEventTemplateStatusCommand, UpdateEventTemplateStatusCommandHandler>();
        services.AddCommandHandler<DeleteEventTemplateStatusCommand, DeleteEventTemplateStatusCommandHandler>();
        services.AddCommandHandler<AddEventTemplateStatusTransitionCommand, AddEventTemplateStatusTransitionCommandHandler>();
        services.AddCommandHandler<RemoveEventTemplateStatusTransitionCommand, RemoveEventTemplateStatusTransitionCommandHandler>();
        services.AddQueryHandler<GetEventTemplateStatusesQuery, List<EventStatusResponse>, GetEventTemplateStatusesQueryHandler>();

        return services;
    }
}

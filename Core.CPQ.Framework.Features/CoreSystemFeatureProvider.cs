namespace Core.CPQ.Framework.Features;

internal sealed class CoreSystemFeatureProvider : ISystemFeatureProvider
{
    public IReadOnlyCollection<SystemFeatureDefinition> GetFeatures()
    {
        return
        [
            new(
                CoreSystemFeatureIds.EventManagement,
                "Core",
                "Управление событиями",
                "Типы событий и планирование"),

            new(
                CoreSystemFeatureIds.DocumentEditor,
                "Core",
                "Редактор документов",
                "Создание и настройка документов"),

            new(
                CoreSystemFeatureIds.Integrations,
                "Core",
                "Интеграции",
                "Внешние интеграции системы"),

            new(
                CoreSystemFeatureIds.Messengers,
                "Core",
                "Мессенджер",
                "Подключение мессенджеров"),

            new(
                CoreSystemFeatureIds.Import,
                "Core",
                "Импорт данных",
                "Массовый импорт данных"),

            new(
                CoreSystemFeatureIds.OrderRulesEngine,
                "Core",
                "Правила заказов",
                "Расширенная логика скидок и правил"),

            new(
                CoreSystemFeatureIds.AuditLog,
                "Core",
                "Журнал аудита",
                "Логирование действий пользователей")
        ];
    }
}

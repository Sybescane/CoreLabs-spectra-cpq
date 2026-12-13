namespace Core.CPQ.ProductConfigurator.Contract.Exceptions;

public class OrderNumberConflictException()
    : Exception("Не удалось сгенерировать уникальный номер заказа. Попробуйте повторить операцию.");
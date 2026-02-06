using System.ComponentModel.DataAnnotations;
using Employees_Control_API.Tools.Interfaces;
using MediatR;

namespace Employees_Control_API.Tools.Validators;

/// <summary>
/// Обработчик валидаторов
/// </summary>
public class ValidatorBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) 
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Метод обрабатывающий запрос
    /// </summary>
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        //Если нет валидаторов, то просто запускаем следующий запрос
        if (!validators.Any())
            return await next(ct);

        //Список ошибок для вывода
        List<string> failures = [];

        foreach (var validator in validators)
        {
            //На каждом валидаторе проверяем запросы
            var failuresInValidator = await validator.ValidateAsync(request, ct);
            //Если ответ не пуст, то в ошибки записываем все ошибки, которые были в валидаторе
            failures.AddRange(failuresInValidator);
        }
        //При ошибке/ошибках кидаем исключение валидации с сообщением в виде всех ошибок
        if (failures.Count > 0)
            throw new ValidationException(string.Join("; ", failures));
        
        //Если всё ок, то просто запускаем следующий запрос
        return await next(ct);
    }
}
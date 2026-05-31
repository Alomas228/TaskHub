using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Api.ModelBinders;


internal sealed class TaskIdModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        ArgumentNullException.ThrowIfNull(bindingContext);

        var modelName = bindingContext.ModelName;
        var valueProviderResult = bindingContext.ValueProvider.GetValue(modelName);

        if (valueProviderResult == ValueProviderResult.None
            || string.IsNullOrWhiteSpace(valueProviderResult.FirstValue))
        {
            bindingContext.ActionContext.ModelState.AddModelError(
                modelName,
                "Идентификатор задачи не задан");
            bindingContext.Result = ModelBindingResult.Failed();
            return Task.CompletedTask;
        }

        var rawValue = valueProviderResult.FirstValue;

        if (!Guid.TryParse(rawValue, out var taskId))
        {
            bindingContext.ActionContext.ModelState.AddModelError(
                modelName,
                "Идентификатор задачи имеет некорректный формат");
            bindingContext.Result = ModelBindingResult.Failed();
            return Task.CompletedTask;
        }

        bindingContext.Result = ModelBindingResult.Success(taskId);
        return Task.CompletedTask;
    }
}

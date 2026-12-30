using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace UnivManagement.Models.AccommodationManagement
{
    /// <summary>
    /// Binds decimals sent by the browser (type="number" always sends a dot, e.g. 250.00)
    /// regardless of the culture of the machine running the server (pt-PT expects a comma).
    /// It also accepts a comma. Use it with [ModelBinder(typeof(InvariantDecimalModelBinder))].
    /// </summary>
    public class InvariantDecimalModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            ArgumentNullException.ThrowIfNull(bindingContext);

            var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            if (valueResult == ValueProviderResult.None)
            {
                return Task.CompletedTask;
            }

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);

            var raw = valueResult.FirstValue;
            var isNullable = Nullable.GetUnderlyingType(bindingContext.ModelType) != null;

            if (string.IsNullOrWhiteSpace(raw))
            {
                if (isNullable)
                {
                    bindingContext.Result = ModelBindingResult.Success(null);
                }
                else
                {
                    bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Please enter a value.");
                }

                return Task.CompletedTask;
            }

            var normalized = raw.Trim().Replace(',', '.');

            if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
            {
                bindingContext.Result = ModelBindingResult.Success(value);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "The value is not a valid number.");
            }

            return Task.CompletedTask;
        }
    }
}

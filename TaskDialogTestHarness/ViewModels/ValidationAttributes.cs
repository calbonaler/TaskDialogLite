using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace TaskDialogTestHarness.ViewModels;

public class NestedValidationAttribute : ValidationAttribute
{
	public NestedValidationAttribute() : base("Nested fields validation of the field {0} generated errors.") { }
	public NestedValidationAttribute(string errorMessage) : base(errorMessage) { }
	public NestedValidationAttribute(Func<string> errorMessageAccessor) : base(errorMessageAccessor) { }

	protected override ValidationResult? IsValid(object? value, ValidationContext validationContext) => value switch
	{
		null => ValidationResult.Success,
		INotifyDataErrorInfo notifyDataErrorInfo => !notifyDataErrorInfo.HasErrors ? ValidationResult.Success : new(null),
		IReadOnlyCollection<INotifyDataErrorInfo> collection => collection.All(x => !x.HasErrors) ? ValidationResult.Success : new(null),
		_ => throw new ArgumentException($"{nameof(value)} should implement {nameof(INotifyDataErrorInfo)} or {nameof(IReadOnlyCollection<>)}<{nameof(INotifyDataErrorInfo)}> interface.", nameof(value))
	};
}

public class CollectionRequiredAttribute : ValidationAttribute
{
	public CollectionRequiredAttribute() : base("The {0} field is required.") { }
	public CollectionRequiredAttribute(string errorMessage) : base(errorMessage) { }
	public CollectionRequiredAttribute(Func<string> errorMessageAccessor) : base(errorMessageAccessor) { }

	protected override ValidationResult? IsValid(object? value, ValidationContext validationContext) => value switch
	{
		null => new(null),
		IReadOnlyCollection<object> collection => collection.Count > 0 ? ValidationResult.Success : new(null),
		ICollection nonGenericCollection => nonGenericCollection.Count > 0 ? ValidationResult.Success : new(null),
		_ => throw new ArgumentException($"{nameof(value)} should implement {nameof(IReadOnlyCollection<>)}<T> or {nameof(ICollection)} interface.", nameof(value))
	};
}

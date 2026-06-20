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

	protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
	{
		if (value == null)
			return ValidationResult.Success;
		if (value is INotifyDataErrorInfo notifyDataErrorInfo)
			return !notifyDataErrorInfo.HasErrors ? ValidationResult.Success : new(null);
		if (value is IReadOnlyCollection<INotifyDataErrorInfo> collection)
			return collection.All(x => !x.HasErrors) ? ValidationResult.Success : new(null);
		throw new ArgumentException($"{nameof(value)} should implement {nameof(INotifyDataErrorInfo)} or {nameof(IReadOnlyCollection<>)}<{nameof(INotifyDataErrorInfo)}> interface.", nameof(value));
	}
}

public class CollectionRequiredAttribute : ValidationAttribute
{
	public CollectionRequiredAttribute() : base("The {0} field is required.") { }
	public CollectionRequiredAttribute(string errorMessage) : base(errorMessage) { }
	public CollectionRequiredAttribute(Func<string> errorMessageAccessor) : base(errorMessageAccessor) { }

	protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
	{
		if (value == null)
			return new(null);
		if (value is IReadOnlyCollection<object> collection)
			return collection.Count > 0 ? ValidationResult.Success : new(null);
		if (value is ICollection nonGenericCollection)
			return nonGenericCollection.Count > 0 ? ValidationResult.Success : new(null);
		throw new ArgumentException($"{nameof(value)} should implement {nameof(IReadOnlyCollection<>)}<T> or {nameof(ICollection)} interface.", nameof(value));
	}
}

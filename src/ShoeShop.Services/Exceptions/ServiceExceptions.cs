namespace ShoeShop.Services.Exceptions;

// Base service exception
public class ServiceException : Exception
{
    public ServiceException(string message) : base(message) { }
    public ServiceException(string message, Exception innerException) : base(message, innerException) { }
}

// Business rule violations
public class BusinessRuleViolationException : ServiceException
{
    public BusinessRuleViolationException(string message) : base(message) { }
    public BusinessRuleViolationException(string message, Exception innerException) : base(message, innerException) { }
}

// Resource not found
public class NotFoundException : ServiceException
{
    public NotFoundException(string resourceName, object key) 
        : base($"{resourceName} with key '{key}' was not found") { }
    
    public NotFoundException(string message) : base(message) { }
}

// Insufficient stock
public class InsufficientStockException : ServiceException
{
    public int AvailableStock { get; }
    public int RequestedQuantity { get; }
    
    public InsufficientStockException(int availableStock, int requestedQuantity) 
        : base($"Insufficient stock. Available: {availableStock}, Requested: {requestedQuantity}")
    {
        AvailableStock = availableStock;
        RequestedQuantity = requestedQuantity;
    }
}

// Duplicate resource
public class DuplicateResourceException : ServiceException
{
    public DuplicateResourceException(string resourceName, string duplicateField) 
        : base($"Duplicate {resourceName}: {duplicateField} already exists") { }
}

// Invalid operation
public class InvalidOperationException : ServiceException
{
    public InvalidOperationException(string message) : base(message) { }
}

// Validation failed
public class ValidationException : ServiceException
{
    public Dictionary<string, string[]> Errors { get; }
    
    public ValidationException(Dictionary<string, string[]> errors) 
        : base("One or more validation errors occurred")
    {
        Errors = errors;
    }
    
    public ValidationException(string field, string error) : base($"Validation failed for {field}: {error}")
    {
        Errors = new Dictionary<string, string[]> { { field, new[] { error } } };
    }
}

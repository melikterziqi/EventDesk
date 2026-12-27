using System;
using System.Collections.Generic;
using System.Linq;

namespace EventDesk.Core.Validation
{
    /// <summary>One problem with one input field.</summary>
    public class FieldError
    {
        public string Field { get; private set; }
        public string Message { get; private set; }

        public FieldError(string field, string message)
        {
            Field = field;
            Message = message;
        }
    }

    /// <summary>Base class for problems the user can understand and fix.</summary>
    public class UserFacingException : Exception
    {
        public UserFacingException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>The typed values are not acceptable.</summary>
    public class ValidationException : UserFacingException
    {
        public IReadOnlyList<FieldError> Errors { get; private set; }

        public ValidationException(IReadOnlyList<FieldError> errors)
            : base(string.Join(Environment.NewLine, errors.Select(e => e.Message)))
        {
            Errors = errors;
        }
    }

    /// <summary>The values are fine, but the action is not allowed (for example, the event is sold out).</summary>
    public class BusinessRuleException : UserFacingException
    {
        public BusinessRuleException(string message) : base(message) { }
    }

    /// <summary>A file could not be read or written.</summary>
    public class StorageException : UserFacingException
    {
        public StorageException(string message, Exception inner) : base(message, inner) { }
    }
}

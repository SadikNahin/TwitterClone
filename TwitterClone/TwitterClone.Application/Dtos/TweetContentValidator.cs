using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TwitterClone.Application.Dtos
{
    public class TweetContentValidator
    {
        public static IEnumerable<ValidationResult> Validate(string content, string memberName)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                yield return new ValidationResult("Content cannot be empty.",
                    new[] { memberName });
            }
            else if (content.Length > 280)
            {
                yield return new ValidationResult("Content cannot exceed 280 characters.", new[] { memberName });
            }
        }
    }
}

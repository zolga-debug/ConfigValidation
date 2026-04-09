using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigValidation.Core
{
    public class ValidationMessage
    {
        public ValidationSeverity Severity { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? LineNumber { get; set; }
        public int? LinePosition { get; set; }
        public string RuleId { get; set; }
        public ValidationSource Source { get; set; }
    }
}

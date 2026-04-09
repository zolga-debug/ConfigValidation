using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigValidation.Core
{
    public class ValidationResult
    {
        public List<ValidationMessage> Messages { get; set; } = new List<ValidationMessage>();

        public bool IsWellFormed { get; set; }

        public bool SchemaEnabled { get; set; }

        public bool IsValid
        {
            get
            {
                return !Messages.Any(m => m.Severity == ValidationSeverity.Error);
            }
        }

        public int ErrorCount => Messages.Count(m => m.Severity == ValidationSeverity.Error);

        public int WarningCount => Messages.Count(m => m.Severity == ValidationSeverity.Warning);

        public int InfoCount => Messages.Count(m => m.Severity == ValidationSeverity.Info);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigValidation.Core
{
    public interface IXmlValidator
    {
        ValidationResult Validate(string xmlPath, string schemaPath = null);
    }
}

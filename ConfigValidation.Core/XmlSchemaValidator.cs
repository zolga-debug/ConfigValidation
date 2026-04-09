using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;

namespace ConfigValidation.Core
{
    public class XmlSchemaValidator : IXmlValidator
    {

        public ValidationResult Validate(string xmlPath, string schemaPath = null)
        {
            var result = new ValidationResult();
            // 1) Input checks
            if (string.IsNullOrWhiteSpace(xmlPath))
            {
                result.Messages.Add(new ValidationMessage
                {
                    Message = "Kein XML-Pfad angegeben.",
                    Severity = ValidationSeverity.Error,
                    RuleId = "INPUT_XML_PATH_MISSING",
                    Source = ValidationSource.Input
                });
                return result;

            }
            if (!File.Exists(xmlPath))
            {
                result.Messages.Add(new ValidationMessage
                {
                    Message = $"XML-Datei nicht gefunden: {xmlPath}",
                    Severity = ValidationSeverity.Error,
                    RuleId = "INPUT_XML_NOT_FOUND",
                    Source = ValidationSource.Input
                });
                return result;
            }
            // 2) Configure XmlReaderSettings (None / XSD)
            var settings = new XmlReaderSettings
            {
                XmlResolver = null, // security: block external resources
                DtdProcessing = DtdProcessing.Prohibit
            };

            bool schemaEnabled = !string.IsNullOrWhiteSpace(schemaPath);
            result.SchemaEnabled = schemaEnabled;

            if (!schemaEnabled)
            {
                settings.ValidationType = ValidationType.None;
            }
            else
            {
                if (!File.Exists(schemaPath))
                {
                    result.Messages.Add(new ValidationMessage
                    {
                        Message = $"Schema-Datei nicht gefunden: {schemaPath}",
                        Severity = ValidationSeverity.Error,
                        RuleId = "INPUT_XSD_NOT_FOUND",
                        Source = ValidationSource.Input
                    });
                    return result;
                }

                string ext = Path.GetExtension(schemaPath)?.ToLowerInvariant();
                if (ext == ".xsd")
                {
                    ConfigureXsd(settings, schemaPath);
                }
                else
                {
                    result.Messages.Add(new ValidationMessage
                    {
                        Message = "Unbekannte Schema-Endung. Erlaubt ist .xsd. Es wird nur Wohlgeformtheit geprüft.",
                        Severity = ValidationSeverity.Warning,
                        RuleId = "INPUT_SCHEMA_EXTENSION_UNSUPPORTED",
                        Source = ValidationSource.Input
                    });

                    settings.ValidationType = ValidationType.None;
                    result.SchemaEnabled = false;
                }
            }

            // 3) Collect schema validation events
            settings.ValidationEventHandler += (s, e) =>
            {
                var severity = e.Severity == XmlSeverityType.Error
                    ? ValidationSeverity.Error
                    : ValidationSeverity.Warning;

                var schemaEx = e.Exception as XmlSchemaException;

                result.Messages.Add(new ValidationMessage
                {
                    Message = e.Message,
                    Severity = severity,
                    LineNumber = schemaEx?.LineNumber,
                    LinePosition = schemaEx?.LinePosition,
                    RuleId = "XSD_VALIDATION",
                    Source = ValidationSource.Xsd
                });
            };

            // 4) Execute validation by reading the XML
            bool wellFormed = false;

            try
            {
                using (var reader = XmlReader.Create(xmlPath, settings))
                {
                    while (reader.Read()) { }
                }

                wellFormed = true;
            }
            catch (XmlException ex)
            {
                // Not well-formed XML
                result.Messages.Add(new ValidationMessage
                {
                    Message = $"XML-Fehler: {ex.Message}",
                    Severity = ValidationSeverity.Error,
                    LineNumber = ex.LineNumber,
                    LinePosition = ex.LinePosition,
                    RuleId = "XML_NOT_WELL_FORMED",
                    Source = ValidationSource.Parser
                });

                wellFormed = false;
            }
            catch (Exception ex)
            {
                result.Messages.Add(new ValidationMessage
                {
                    Message = $"Unerwarteter Fehler: {ex.Message}",
                    Severity = ValidationSeverity.Error,
                    RuleId = "UNEXPECTED_VALIDATION_ERROR",
                    Source = ValidationSource.Runtime
                });

                wellFormed = false;
            }

            // 5) Domain rules only if XML is well-formed
            if (wellFormed)
            {
                CheckValueNameRule(xmlPath, result);
            }

            return result;
        }

        private static void ConfigureXsd(XmlReaderSettings settings, string xsdPath)
        {
            settings.ValidationType = ValidationType.Schema;
            settings.ValidationFlags =
                XmlSchemaValidationFlags.ProcessIdentityConstraints |
                XmlSchemaValidationFlags.ProcessInlineSchema |
                XmlSchemaValidationFlags.ProcessSchemaLocation |
                XmlSchemaValidationFlags.ReportValidationWarnings;

            settings.Schemas.Add(null, xsdPath);

        }

        private static void CheckValueNameRule(string xmlPath, ValidationResult result)
        {
            try
            {
                var settings = new XmlReaderSettings
                {
                    XmlResolver = null,
                    DtdProcessing = DtdProcessing.Prohibit,
                    IgnoreComments = true,
                    IgnoreWhitespace = true
                };

                var reader = XmlReader.Create(xmlPath, settings);

                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == "Value")
                    {
                        var name = reader.GetAttribute("Name");

                        if (string.IsNullOrWhiteSpace(name))
                        {
                            int? line = null;
                            int? pos = null;

                            if (reader is IXmlLineInfo li && li.HasLineInfo())
                            {
                                line = li.LineNumber;
                                pos = li.LinePosition;
                            }

                            result.Messages.Add(new ValidationMessage
                            {
                                Severity = ValidationSeverity.Error,
                                Message = "Element <Value> must have a non-empty attribute 'Name'.",
                                LineNumber = line,
                                LinePosition = pos,
                                RuleId = "VALUE_NAME_REQUIRED",
                                Source = ValidationSource.Domain
                            });
                        }
                    }
                }
            }
            catch (XmlException ex)
            {
                result.Messages.Add(new ValidationMessage
                {
                    Message = $"XML-Fehler (Domain-Rule): {ex.Message}",
                    Severity = ValidationSeverity.Error,
                    LineNumber = ex.LineNumber,
                    LinePosition = ex.LinePosition,
                    RuleId = "DOMAIN_RULE_XML_ERROR",
                    Source = ValidationSource.Domain
                });
            }
            catch (Exception ex)
            {
                result.Messages.Add(new ValidationMessage
                {
                    Message = $"Unerwarteter Fehler (Domain-Rule): {ex.Message}",
                    Severity = ValidationSeverity.Error,
                    RuleId = "DOMAIN_RULE_UNEXPECTED_ERROR",
                    Source = ValidationSource.Domain
                });
            }
        }
    }
}

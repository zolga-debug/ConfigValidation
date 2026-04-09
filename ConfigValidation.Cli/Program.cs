using System;
using System.Linq;
using ConfigValidation.Core;
using System.Text;


namespace ConfigValidation.Cli
{
    internal class Program
    {
        static int Main(string[] args)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            if (args.Length == 0 || args.Contains("--help"))
            {
                PrintHelp();
                return 2;
            }

            string? xmlPath = null;
            string? xsdPath = null;
            bool verbose = false;


            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--xml":
                        if (i + 1 < args.Length)
                            xmlPath = args[++i];
                        break;

                    case "--xsd":
                        if (i + 1 < args.Length)
                            xsdPath = args[++i];
                        break;

                    case "-v":
                    case "--verbose":
                        verbose = true;
                        break;
                }
            }

            if (string.IsNullOrWhiteSpace(xmlPath))
            {
                Console.WriteLine("ERROR: XML path is required.");
                PrintHelp();
                return 2;
            }

            IXmlValidator validator = new XmlSchemaValidator();
            var result = validator.Validate(xmlPath, xsdPath);

            Console.WriteLine(result.IsValid ? "VALID" : "INVALID");
            Console.WriteLine($"Errors: {result.ErrorCount}, Warnings: {result.WarningCount}, Info: {result.InfoCount}");

            if (verbose)
            {
                Console.WriteLine();

                foreach (var m in result.Messages.OrderByDescending(m => m.Severity))
                {
                    Console.WriteLine($"{m.Severity}: {m.Message} (Line {m.LineNumber}, Pos {m.LinePosition}) [{m.Source}:{m.RuleId}]");
                }
            }

            return result.IsValid ? 0 : 1;
        }

        static void PrintHelp()
        {
            Console.WriteLine("ConfigValidation CLI");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  ConfigValidation.Cli --xml <file> [--xsd <file>] [-v]");
            Console.WriteLine();
            Console.WriteLine("Options:");
            Console.WriteLine("  --xml <file>    Path to XML file");
            Console.WriteLine("  --xsd <file>    Path to XSD schema");
            Console.WriteLine("  -v              Verbose output");
            Console.WriteLine("  --help          Show this help");
        }
    }
}
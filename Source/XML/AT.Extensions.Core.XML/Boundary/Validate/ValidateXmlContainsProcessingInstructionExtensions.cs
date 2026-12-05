using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlContainsProcessingInstructionExtensions
    {
    public static bool ValidateXmlContainsProcessingInstruction(this object source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this XDocument source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this XElement source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this XNode source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this XContainer source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this XmlDocument source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this XmlElement source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this XmlNode source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this string source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this StringBuilder source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this char[] source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this byte[] source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this Stream source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this MemoryStream source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this TextReader source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this FileInfo source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this DirectoryInfo source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this Uri source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this HttpResponseMessage source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this HttpContent source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this JsonDocument source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    public static bool ValidateXmlContainsProcessingInstruction(this IEnumerable<XElement> source, string target)
        {
        return ValidateXmlContainsProcessingInstructionPrivate(source, target);
    }

    private static bool ValidateXmlContainsProcessingInstructionPrivate(object? __xmlSource, string target)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.DescendantNodes().OfType<XProcessingInstruction>().Any(__LocalFunction0);

            Boolean __LocalFunction0(XProcessingInstruction pi)
                {
            return string.Equals(pi.Target, target, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlContainsProcessingInstruction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlContainsProcessingInstruction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlContainsProcessingInstruction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlContainsProcessingInstruction.", exception);
        }
        catch (UnauthorizedAccessException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("Access to a required XML resource was denied.", exception);
        }
        catch (FileNotFoundException exception) when (!String.IsNullOrWhiteSpace(exception.FileName))
            {
            throw new InvalidOperationException("A required XML source file could not be found.", exception);
        }
        catch (IOException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlContainsProcessingInstruction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlContainsProcessingInstruction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlContainsProcessingInstruction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlContainsProcessingInstruction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlContainsProcessingInstruction could not complete the requested XML operation.", exception);
        }
    }
}
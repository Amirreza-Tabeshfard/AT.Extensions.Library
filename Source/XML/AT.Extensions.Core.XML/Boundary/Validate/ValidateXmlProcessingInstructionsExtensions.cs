using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlProcessingInstructionsExtensions
    {
    public static bool ValidateXmlProcessingInstructions(this object source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this XDocument source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this XElement source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this XNode source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this XContainer source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this XmlDocument source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this XmlElement source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this XmlNode source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this string source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this StringBuilder source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this char[] source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this byte[] source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this Stream source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this MemoryStream source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this TextReader source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this FileInfo source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this DirectoryInfo source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this Uri source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this HttpResponseMessage source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this HttpContent source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this JsonDocument source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    public static bool ValidateXmlProcessingInstructions(this IEnumerable<XElement> source)
        {
        return ValidateXmlProcessingInstructionsPrivate(source);
    }

    private static bool ValidateXmlProcessingInstructionsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.DescendantNodes().OfType<XProcessingInstruction>().Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlProcessingInstructions was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlProcessingInstructions is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlProcessingInstructions.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlProcessingInstructions.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlProcessingInstructions.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlProcessingInstructions completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlProcessingInstructions.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlProcessingInstructions could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlProcessingInstructions could not complete the requested XML operation.", exception);
        }
    }
}
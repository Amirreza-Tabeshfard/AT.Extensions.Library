using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlContainsTextExtensions
    {
    public static bool ValidateXmlContainsText(this object source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this XDocument source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this XElement source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this XNode source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this XContainer source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this XmlDocument source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this XmlElement source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this XmlNode source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this string source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this StringBuilder source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this char[] source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this byte[] source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this Stream source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this MemoryStream source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this TextReader source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this FileInfo source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this DirectoryInfo source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this Uri source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this HttpResponseMessage source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this HttpContent source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this JsonDocument source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsText(this IEnumerable<XElement> source, string expectedText)
        {
        return ValidateXmlContainsTextPrivate(source, expectedText);
    }

    private static bool ValidateXmlContainsTextPrivate(object? __xmlSource, string expectedText)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return XmlExtensionRuntime.AllElements(document).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Value.Contains(expectedText, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlContainsText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlContainsText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlContainsText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlContainsText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlContainsText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlContainsText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlContainsText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlContainsText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlContainsText could not complete the requested XML operation.", exception);
        }
    }
}
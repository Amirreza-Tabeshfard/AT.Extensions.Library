using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlContainsExpectedNumberOfAttributesExtensions
    {
    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this object source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this XDocument source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this XElement source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this XNode source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this XContainer source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this XmlDocument source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this XmlElement source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this XmlNode source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this string source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this StringBuilder source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this char[] source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this byte[] source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this Stream source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this MemoryStream source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this TextReader source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this FileInfo source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this DirectoryInfo source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this Uri source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this HttpResponseMessage source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this HttpContent source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this JsonDocument source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    public static bool ValidateXmlContainsExpectedNumberOfAttributes(this IEnumerable<XElement> source, int expectedCount)
        {
        return ValidateXmlContainsExpectedNumberOfAttributesPrivate(source, expectedCount);
    }

    private static bool ValidateXmlContainsExpectedNumberOfAttributesPrivate(object? __xmlSource, int expectedCount)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.Descendants().Attributes().Count() == expectedCount;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlContainsExpectedNumberOfAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlContainsExpectedNumberOfAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlContainsExpectedNumberOfAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlContainsExpectedNumberOfAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlContainsExpectedNumberOfAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlContainsExpectedNumberOfAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlContainsExpectedNumberOfAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlContainsExpectedNumberOfAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlContainsExpectedNumberOfAttributes could not complete the requested XML operation.", exception);
        }
    }
}
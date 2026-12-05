using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlContainsCDATAExtensions
    {
    public static bool ValidateXmlContainsCDATA(this object source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this XDocument source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this XElement source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this XNode source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this XContainer source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this XmlDocument source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this XmlElement source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this XmlNode source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this string source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this StringBuilder source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this char[] source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this byte[] source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this Stream source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this MemoryStream source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this TextReader source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this FileInfo source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this DirectoryInfo source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this Uri source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this HttpResponseMessage source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this HttpContent source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this JsonDocument source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    public static bool ValidateXmlContainsCDATA(this IEnumerable<XElement> source)
        {
        return ValidateXmlContainsCDATAPrivate(source);
    }

    private static bool ValidateXmlContainsCDATAPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.DescendantNodes().OfType<XCData>().Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlContainsCDATA was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlContainsCDATA is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlContainsCDATA.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlContainsCDATA.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlContainsCDATA.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlContainsCDATA completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlContainsCDATA.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlContainsCDATA could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlContainsCDATA could not complete the requested XML operation.", exception);
        }
    }
}
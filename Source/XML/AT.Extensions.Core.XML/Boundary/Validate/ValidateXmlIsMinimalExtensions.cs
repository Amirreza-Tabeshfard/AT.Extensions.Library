using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlIsMinimalExtensions
    {
    public static bool ValidateXmlIsMinimal(this object source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this XDocument source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this XElement source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this XNode source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this XContainer source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this XmlDocument source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this XmlElement source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this XmlNode source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this string source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this StringBuilder source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this char[] source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this byte[] source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this Stream source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this MemoryStream source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this TextReader source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this FileInfo source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this DirectoryInfo source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this Uri source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this HttpResponseMessage source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this HttpContent source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this JsonDocument source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    public static bool ValidateXmlIsMinimal(this IEnumerable<XElement> source)
        {
        return ValidateXmlIsMinimalPrivate(source);
    }

    private static bool ValidateXmlIsMinimalPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return !document.DescendantNodes().OfType<XComment>().Any() && !document.DescendantNodes().OfType<XText>().Any(__LocalFunction0);

            Boolean __LocalFunction0(XText t)
                {
            return string.IsNullOrWhiteSpace(t.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlIsMinimal was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlIsMinimal is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlIsMinimal.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlIsMinimal.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlIsMinimal.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlIsMinimal completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlIsMinimal.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlIsMinimal could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlIsMinimal could not complete the requested XML operation.", exception);
        }
    }
}
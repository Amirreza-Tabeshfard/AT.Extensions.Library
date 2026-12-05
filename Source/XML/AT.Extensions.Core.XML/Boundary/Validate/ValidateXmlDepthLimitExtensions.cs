using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlDepthLimitExtensions
    {
    public static bool ValidateXmlDepthLimit(this object source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this XDocument source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this XElement source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this XNode source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this XContainer source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this XmlDocument source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this XmlElement source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this XmlNode source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this string source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this StringBuilder source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this char[] source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this byte[] source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this Stream source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this MemoryStream source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this TextReader source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this FileInfo source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this DirectoryInfo source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this Uri source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this HttpResponseMessage source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this HttpContent source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this JsonDocument source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlDepthLimit(this IEnumerable<XElement> source, int maximum)
        {
        return ValidateXmlDepthLimitPrivate(source, maximum);
    }

    private static bool ValidateXmlDepthLimitPrivate(object? __xmlSource, int maximum)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return XmlExtensionRuntime.AllElements(document).Select(__LocalFunction0).DefaultIfEmpty(0).Max() <= maximum;

            Int32 __LocalFunction0(XElement e)
                {
            return e.Ancestors().Count();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlDepthLimit was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlDepthLimit is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlDepthLimit.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlDepthLimit.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlDepthLimit.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlDepthLimit completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlDepthLimit.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlDepthLimit could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlDepthLimit could not complete the requested XML operation.", exception);
        }
    }
}
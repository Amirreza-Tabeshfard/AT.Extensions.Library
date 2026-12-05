using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementHasChildExtensions
    {
    public static bool ValidateElementHasChild(this XDocument source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this XElement source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this XNode source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this XContainer source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this XmlDocument source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this XmlElement source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this XmlNode source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this string source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this StringBuilder source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this char[] source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this byte[] source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this Stream source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this MemoryStream source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this TextReader source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this FileInfo source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this Uri source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this HttpResponseMessage source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this HttpContent source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this DirectoryInfo source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this JsonDocument source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    public static bool ValidateElementHasChild(this object source)
        {
        return ValidateElementHasChildPrivate(source);
    }

    private static bool ValidateElementHasChildPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return XmlExtensionRuntime.AllElements(source).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Elements().Any();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementHasChild was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementHasChild is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementHasChild.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementHasChild.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementHasChild.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementHasChild completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementHasChild.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementHasChild could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementHasChild could not complete the requested XML operation.", exception);
        }
    }
}
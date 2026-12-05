using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAttributeValuesExtensions
    {
    public static bool HasAttributeValues(this XDocument source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this XElement source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this XNode source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this XContainer source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this XmlDocument source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this XmlElement source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this XmlNode source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this string source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this StringBuilder source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this char[] source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this byte[] source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this Stream source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this MemoryStream source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this TextReader source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this FileInfo source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this Uri source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this HttpResponseMessage source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this HttpContent source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this DirectoryInfo source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this JsonDocument source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    public static bool HasAttributeValues(this object source, string value)
        {
        return HasAttributeValuesPrivate(source, value);
    }

    private static bool HasAttributeValuesPrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(value); return XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction0).Any(__LocalFunction1);

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
                {
            return e.Attributes();
            }
            Boolean __LocalFunction1(XAttribute a)
                {
            return !a.IsNamespaceDeclaration && a.Value == value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAttributeValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAttributeValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAttributeValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAttributeValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAttributeValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAttributeValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAttributeValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAttributeValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAttributeValues could not complete the requested XML operation.", exception);
        }
    }
}
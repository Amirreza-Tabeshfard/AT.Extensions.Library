using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAttributesByKeyExtensions
    {
    public static bool HasAttributesByKey(this XDocument source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this XElement source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this XNode source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this XContainer source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this XmlDocument source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this XmlElement source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this XmlNode source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this string source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this StringBuilder source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this char[] source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this byte[] source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this Stream source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this MemoryStream source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this TextReader source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this FileInfo source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this Uri source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this HttpResponseMessage source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this HttpContent source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this DirectoryInfo source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this JsonDocument source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    public static bool HasAttributesByKey(this object source, string attributeName, string? value = null)
        {
        return HasAttributesByKeyPrivate(source, attributeName, value);
    }

    private static bool HasAttributesByKeyPrivate(object? __xmlSource, string attributeName, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("A non-empty value is required.", nameof(attributeName)); return XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction0).Any(__LocalFunction1);

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
                {
            return e.Attributes();
            }
            Boolean __LocalFunction1(XAttribute a)
                {
            return !a.IsNamespaceDeclaration && a.Name.LocalName == attributeName && (value is null || a.Value == value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAttributesByKey was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAttributesByKey is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAttributesByKey.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAttributesByKey.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAttributesByKey.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAttributesByKey completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAttributesByKey.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAttributesByKey could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAttributesByKey could not complete the requested XML operation.", exception);
        }
    }
}
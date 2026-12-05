using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAttributesByNameExtensions
    {
    public static bool HasAttributesByName(this XDocument source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this XElement source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this XNode source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this XContainer source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this XmlDocument source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this XmlElement source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this XmlNode source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this string source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this StringBuilder source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this char[] source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this byte[] source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this Stream source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this MemoryStream source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this TextReader source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this FileInfo source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this Uri source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this HttpResponseMessage source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this HttpContent source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this DirectoryInfo source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this JsonDocument source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    public static bool HasAttributesByName(this object source, string attributeName, string? value = null)
        {
        return HasAttributesByNamePrivate(source, attributeName, value);
    }

    private static bool HasAttributesByNamePrivate(object? __xmlSource, string attributeName, string? value)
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
            throw new InvalidOperationException("A required argument for HasAttributesByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAttributesByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAttributesByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAttributesByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAttributesByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAttributesByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAttributesByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAttributesByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAttributesByName could not complete the requested XML operation.", exception);
        }
    }
}
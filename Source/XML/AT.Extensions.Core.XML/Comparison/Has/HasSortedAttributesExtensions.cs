using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasSortedAttributesExtensions
    {
    public static bool HasSortedAttributes(this XDocument source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this XElement source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this XNode source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this XContainer source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this XmlDocument source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this XmlElement source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this XmlNode source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this string source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this StringBuilder source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this char[] source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this byte[] source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this Stream source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this MemoryStream source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this TextReader source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this FileInfo source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this Uri source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this HttpResponseMessage source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this HttpContent source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this DirectoryInfo source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this JsonDocument source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    public static bool HasSortedAttributes(this object source, string? attributeName = null, string? value = null)
        {
        return HasSortedAttributesPrivate(source, attributeName, value);
    }

    private static bool HasSortedAttributesPrivate(object? __xmlSource, string? attributeName, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var attrs = XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction0).Where(__LocalFunction1).ToList(); if (!string.IsNullOrWhiteSpace(attributeName)) attrs = attrs.Where(__LocalFunction2).ToList(); var names = attrs.Select(__LocalFunction3).ToList(); return names.SequenceEqual(names.OrderBy(__LocalFunction4, StringComparer.Ordinal));

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
                {
            return e.Attributes();
            }
            Boolean __LocalFunction1(XAttribute a)
                {
            return !a.IsNamespaceDeclaration;
            }
            Boolean __LocalFunction2(XAttribute a)
                {
            return a.Name.LocalName == attributeName && (value is null || a.Value == value);
            }
            String __LocalFunction3(XAttribute a)
                {
            return a.Name.ToString();
            }
            String __LocalFunction4(String n)
                {
            return n;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasSortedAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasSortedAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasSortedAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasSortedAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasSortedAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasSortedAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasSortedAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasSortedAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasSortedAttributes could not complete the requested XML operation.", exception);
        }
    }
}
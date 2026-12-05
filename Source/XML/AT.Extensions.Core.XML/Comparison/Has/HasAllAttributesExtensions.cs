using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAllAttributesExtensions
    {
    public static bool HasAllAttributes(this XDocument source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this XElement source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this XNode source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this XContainer source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this XmlDocument source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this XmlElement source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this XmlNode source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this string source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this StringBuilder source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this char[] source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this byte[] source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this Stream source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this MemoryStream source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this TextReader source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this FileInfo source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this Uri source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this HttpResponseMessage source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this HttpContent source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this DirectoryInfo source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this JsonDocument source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    public static bool HasAllAttributes(this object source, params string[] attributeNames)
        {
        return HasAllAttributesPrivate(source, attributeNames);
    }

    private static bool HasAllAttributesPrivate(object? __xmlSource, params string[] attributeNames)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(attributeNames); var actual = source.Attributes().Where(__LocalFunction0).Select(__LocalFunction1).ToHashSet(StringComparer.OrdinalIgnoreCase); return attributeNames.Length > 0 && attributeNames.All(actual.Contains);

            Boolean __LocalFunction0(XAttribute a)
                {
            return !a.IsNamespaceDeclaration;
            }
            String __LocalFunction1(XAttribute a)
                {
            return a.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAllAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAllAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAllAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAllAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAllAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAllAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAllAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAllAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAllAttributes could not complete the requested XML operation.", exception);
        }
    }
}
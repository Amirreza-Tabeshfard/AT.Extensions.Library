using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAllChildElementsExtensions
    {
    public static bool HasAllChildElements(this XDocument source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this XElement source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this XNode source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this XContainer source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this XmlDocument source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this XmlElement source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this XmlNode source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this string source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this StringBuilder source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this char[] source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this byte[] source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this Stream source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this MemoryStream source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this TextReader source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this FileInfo source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this Uri source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this HttpResponseMessage source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this HttpContent source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this DirectoryInfo source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this JsonDocument source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    public static bool HasAllChildElements(this object source, params string[] elementNames)
        {
        return HasAllChildElementsPrivate(source, elementNames);
    }

    private static bool HasAllChildElementsPrivate(object? __xmlSource, params string[] elementNames)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(elementNames); var actual = source.Elements().Select(__LocalFunction0).ToHashSet(StringComparer.OrdinalIgnoreCase); return elementNames.Length > 0 && elementNames.All(actual.Contains);

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAllChildElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAllChildElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAllChildElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAllChildElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAllChildElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAllChildElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAllChildElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAllChildElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAllChildElements could not complete the requested XML operation.", exception);
        }
    }
}
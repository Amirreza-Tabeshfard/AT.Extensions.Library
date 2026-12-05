using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasSortedElementsExtensions
    {
    public static bool HasSortedElements(this XDocument source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this XElement source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this XNode source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this XContainer source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this XmlDocument source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this XmlElement source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this XmlNode source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this string source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this StringBuilder source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this char[] source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this byte[] source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this Stream source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this MemoryStream source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this TextReader source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this FileInfo source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this Uri source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this HttpResponseMessage source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this HttpContent source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this DirectoryInfo source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this JsonDocument source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    public static bool HasSortedElements(this object source, string? elementName = null)
        {
        return HasSortedElementsPrivate(source, elementName);
    }

    private static bool HasSortedElementsPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var names = XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).ToList(); if (!string.IsNullOrWhiteSpace(elementName)) names = names.Where(__LocalFunction1).ToList(); return names.SequenceEqual(names.OrderBy(__LocalFunction2, StringComparer.Ordinal));

            String __LocalFunction0(XElement e)
                {
            return e.Name.ToString();
            }
            Boolean __LocalFunction1(String n)
                {
            return n == elementName || n.EndsWith("}" + elementName, StringComparison.Ordinal);
            }
            String __LocalFunction2(String n)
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
            throw new InvalidOperationException("A required argument for HasSortedElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasSortedElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasSortedElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasSortedElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasSortedElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasSortedElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasSortedElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasSortedElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasSortedElements could not complete the requested XML operation.", exception);
        }
    }
}
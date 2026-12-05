using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasSortedDescendantsExtensions
    {
    public static bool HasSortedDescendants(this XDocument source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this XElement source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this XNode source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this XContainer source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this XmlDocument source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this XmlElement source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this XmlNode source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this string source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this StringBuilder source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this char[] source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this byte[] source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this Stream source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this MemoryStream source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this TextReader source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this FileInfo source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this Uri source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this HttpResponseMessage source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this HttpContent source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this DirectoryInfo source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this JsonDocument source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    public static bool HasSortedDescendants(this object source, string? elementName = null)
        {
        return HasSortedDescendantsPrivate(source, elementName);
    }

    private static bool HasSortedDescendantsPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var names = source.Descendants().Select(__LocalFunction0).ToList(); if (!string.IsNullOrWhiteSpace(elementName)) names = names.Where(__LocalFunction1).ToList(); return names.SequenceEqual(names.OrderBy(__LocalFunction2, StringComparer.Ordinal));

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
            throw new InvalidOperationException("A required argument for HasSortedDescendants was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasSortedDescendants is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasSortedDescendants.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasSortedDescendants.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasSortedDescendants.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasSortedDescendants completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasSortedDescendants.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasSortedDescendants could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasSortedDescendants could not complete the requested XML operation.", exception);
        }
    }
}
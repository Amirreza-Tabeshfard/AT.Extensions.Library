using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasChildElementExistenceExtensions
    {
    public static bool HasChildElementExistence(this XDocument source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this XElement source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this XNode source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this XContainer source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this XmlDocument source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this XmlElement source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this XmlNode source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this string source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this StringBuilder source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this char[] source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this byte[] source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this Stream source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this MemoryStream source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this TextReader source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this FileInfo source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this Uri source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this HttpResponseMessage source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this HttpContent source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this DirectoryInfo source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this JsonDocument source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    public static bool HasChildElementExistence(this object source, string? elementName = null)
        {
        return HasChildElementExistencePrivate(source, elementName);
    }

    private static bool HasChildElementExistencePrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var elements = source.Elements(); return string.IsNullOrWhiteSpace(elementName) ? elements.Any() : elements.Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasChildElementExistence was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasChildElementExistence is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasChildElementExistence.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasChildElementExistence.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasChildElementExistence.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasChildElementExistence completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasChildElementExistence.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasChildElementExistence could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasChildElementExistence could not complete the requested XML operation.", exception);
        }
    }
}
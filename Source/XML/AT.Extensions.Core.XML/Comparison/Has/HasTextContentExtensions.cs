using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasTextContentExtensions
    {
    public static bool HasTextContent(this XDocument source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this XElement source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this XNode source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this XContainer source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this XmlDocument source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this XmlElement source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this XmlNode source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this string source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this StringBuilder source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this char[] source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this byte[] source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this Stream source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this MemoryStream source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this TextReader source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this FileInfo source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this Uri source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this HttpResponseMessage source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this HttpContent source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this DirectoryInfo source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this JsonDocument source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    public static bool HasTextContent(this object source, string value)
        {
        return HasTextContentPrivate(source, value);
    }

    private static bool HasTextContentPrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(value); return XmlExtensionRuntime.AllElements(source).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return string.Equals(e.Value, value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasTextContent was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasTextContent is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasTextContent.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasTextContent.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasTextContent.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasTextContent completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasTextContent.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasTextContent could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasTextContent could not complete the requested XML operation.", exception);
        }
    }
}
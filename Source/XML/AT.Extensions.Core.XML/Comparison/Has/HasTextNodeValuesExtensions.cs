using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasTextNodeValuesExtensions
    {
    public static bool HasTextNodeValues(this XDocument source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this XElement source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this XNode source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this XContainer source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this XmlDocument source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this XmlElement source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this XmlNode source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this string source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this StringBuilder source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this char[] source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this byte[] source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this Stream source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this MemoryStream source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this TextReader source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this FileInfo source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this Uri source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this HttpResponseMessage source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this HttpContent source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this DirectoryInfo source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this JsonDocument source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    public static bool HasTextNodeValues(this object source, string value)
        {
        return HasTextNodeValuesPrivate(source, value);
    }

    private static bool HasTextNodeValuesPrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(value); return source.DescendantNodes().OfType<XText>().Any(__LocalFunction0);

            Boolean __LocalFunction0(XText n)
                {
            return n.Value == value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasTextNodeValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasTextNodeValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasTextNodeValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasTextNodeValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasTextNodeValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasTextNodeValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasTextNodeValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasTextNodeValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasTextNodeValues could not complete the requested XML operation.", exception);
        }
    }
}
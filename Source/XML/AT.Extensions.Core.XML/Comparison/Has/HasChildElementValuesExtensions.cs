using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasChildElementValuesExtensions
    {
    public static bool HasChildElementValues(this XDocument source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this XElement source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this XNode source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this XContainer source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this XmlDocument source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this XmlElement source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this XmlNode source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this string source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this StringBuilder source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this char[] source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this byte[] source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this Stream source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this MemoryStream source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this TextReader source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this FileInfo source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this Uri source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this HttpResponseMessage source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this HttpContent source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this DirectoryInfo source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this JsonDocument source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    public static bool HasChildElementValues(this object source, string value)
        {
        return HasChildElementValuesPrivate(source, value);
    }

    private static bool HasChildElementValuesPrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(value); return source.Elements().Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Value == value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasChildElementValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasChildElementValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasChildElementValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasChildElementValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasChildElementValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasChildElementValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasChildElementValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasChildElementValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasChildElementValues could not complete the requested XML operation.", exception);
        }
    }
}
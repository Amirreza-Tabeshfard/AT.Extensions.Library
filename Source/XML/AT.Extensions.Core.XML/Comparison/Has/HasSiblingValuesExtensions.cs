using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasSiblingValuesExtensions
    {
    public static bool HasSiblingValues(this XDocument source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this XElement source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this XNode source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this XContainer source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this XmlDocument source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this XmlElement source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this XmlNode source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this string source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this StringBuilder source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this char[] source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this byte[] source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this Stream source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this MemoryStream source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this TextReader source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this FileInfo source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this Uri source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this HttpResponseMessage source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this HttpContent source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this DirectoryInfo source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this JsonDocument source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    public static bool HasSiblingValues(this object source, string value)
        {
        return HasSiblingValuesPrivate(source, value);
    }

    private static bool HasSiblingValuesPrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(value); return source is XElement element && element.Parent is not null && element.Parent.Elements().Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return !ReferenceEquals(e, element) && e.Value == value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasSiblingValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasSiblingValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasSiblingValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasSiblingValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasSiblingValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasSiblingValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasSiblingValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasSiblingValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasSiblingValues could not complete the requested XML operation.", exception);
        }
    }
}
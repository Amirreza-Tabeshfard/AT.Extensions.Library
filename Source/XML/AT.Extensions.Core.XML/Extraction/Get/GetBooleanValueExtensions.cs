using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetBooleanValueExtensions
    {
    public static bool? GetBooleanValue(this XDocument source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this XElement source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this XNode source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this XContainer source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this XmlDocument source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this XmlElement source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this XmlNode source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this string source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this StringBuilder source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this char[] source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this byte[] source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this Stream source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this MemoryStream source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this TextReader source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this FileInfo source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this Uri source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this HttpResponseMessage source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this HttpContent source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this DirectoryInfo source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this JsonDocument source)
        {
        return GetBooleanValuePrivate(source);
    }

    public static bool? GetBooleanValue(this object source)
        {
        return GetBooleanValuePrivate(source);
    }

    private static bool? GetBooleanValuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return bool.TryParse(XmlExtensionRuntime.ValueOf(source), out var value) ? value : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetBooleanValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetBooleanValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetBooleanValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetBooleanValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetBooleanValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetBooleanValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetBooleanValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetBooleanValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetBooleanValue could not complete the requested XML operation.", exception);
        }
    }
}
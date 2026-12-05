using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetDateTimeValueExtensions
    {
    public static DateTime? GetDateTimeValue(this XDocument source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this XElement source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this XNode source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this XContainer source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this XmlDocument source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this XmlElement source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this XmlNode source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this string source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this StringBuilder source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this char[] source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this byte[] source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this Stream source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this MemoryStream source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this TextReader source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this FileInfo source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this Uri source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this HttpResponseMessage source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this HttpContent source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this DirectoryInfo source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this JsonDocument source)
        {
        return GetDateTimeValuePrivate(source);
    }

    public static DateTime? GetDateTimeValue(this object source)
        {
        return GetDateTimeValuePrivate(source);
    }

    private static DateTime? GetDateTimeValuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return DateTime.TryParse(XmlExtensionRuntime.ValueOf(source), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var value) ? value : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetDateTimeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetDateTimeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetDateTimeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetDateTimeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetDateTimeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetDateTimeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetDateTimeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetDateTimeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetDateTimeValue could not complete the requested XML operation.", exception);
        }
    }
}
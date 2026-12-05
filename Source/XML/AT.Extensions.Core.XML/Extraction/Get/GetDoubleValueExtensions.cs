using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetDoubleValueExtensions
    {
    public static double? GetDoubleValue(this XDocument source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this XElement source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this XNode source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this XContainer source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this XmlDocument source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this XmlElement source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this XmlNode source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this string source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this StringBuilder source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this char[] source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this byte[] source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this Stream source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this MemoryStream source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this TextReader source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this FileInfo source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this Uri source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this HttpResponseMessage source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this HttpContent source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this DirectoryInfo source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this JsonDocument source)
        {
        return GetDoubleValuePrivate(source);
    }

    public static double? GetDoubleValue(this object source)
        {
        return GetDoubleValuePrivate(source);
    }

    private static double? GetDoubleValuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return double.TryParse(XmlExtensionRuntime.ValueOf(source), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetDoubleValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetDoubleValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetDoubleValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetDoubleValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetDoubleValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetDoubleValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetDoubleValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetDoubleValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetDoubleValue could not complete the requested XML operation.", exception);
        }
    }
}
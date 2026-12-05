using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetIntValueExtensions
    {
    public static int? GetIntValue(this XDocument source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this XElement source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this XNode source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this XContainer source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this XmlDocument source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this XmlElement source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this XmlNode source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this string source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this StringBuilder source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this char[] source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this byte[] source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this Stream source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this MemoryStream source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this TextReader source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this FileInfo source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this Uri source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this HttpResponseMessage source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this HttpContent source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this DirectoryInfo source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this JsonDocument source)
        {
        return GetIntValuePrivate(source);
    }

    public static int? GetIntValue(this object source)
        {
        return GetIntValuePrivate(source);
    }

    private static int? GetIntValuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return int.TryParse(XmlExtensionRuntime.ValueOf(source), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetIntValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetIntValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetIntValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetIntValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetIntValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetIntValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetIntValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetIntValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetIntValue could not complete the requested XML operation.", exception);
        }
    }
}
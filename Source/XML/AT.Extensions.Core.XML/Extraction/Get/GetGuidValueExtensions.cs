using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetGuidValueExtensions
    {
    public static Guid? GetGuidValue(this XDocument source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this XElement source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this XNode source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this XContainer source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this XmlDocument source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this XmlElement source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this XmlNode source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this string source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this StringBuilder source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this char[] source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this byte[] source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this Stream source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this MemoryStream source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this TextReader source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this FileInfo source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this Uri source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this HttpResponseMessage source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this HttpContent source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this DirectoryInfo source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this JsonDocument source)
        {
        return GetGuidValuePrivate(source);
    }

    public static Guid? GetGuidValue(this object source)
        {
        return GetGuidValuePrivate(source);
    }

    private static Guid? GetGuidValuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return Guid.TryParse(XmlExtensionRuntime.ValueOf(source), out var value) ? value : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetGuidValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetGuidValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetGuidValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetGuidValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetGuidValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetGuidValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetGuidValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetGuidValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetGuidValue could not complete the requested XML operation.", exception);
        }
    }
}
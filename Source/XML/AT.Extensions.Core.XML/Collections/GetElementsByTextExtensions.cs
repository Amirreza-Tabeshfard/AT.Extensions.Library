using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementsByTextExtensions
    {
    public static IEnumerable<string> GetElementsByText(this XDocument source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this XElement source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this XNode source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this XContainer source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this XmlDocument source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this XmlElement source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this XmlNode source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this string source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this StringBuilder source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this char[] source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this byte[] source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this Stream source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this MemoryStream source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this TextReader source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this FileInfo source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this Uri source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this HttpResponseMessage source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this HttpContent source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this DirectoryInfo source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this JsonDocument source)
        {
        return GetElementsByTextPrivate(source);
    }

    public static IEnumerable<string> GetElementsByText(this object source)
        {
        return GetElementsByTextPrivate(source);
    }

    private static IEnumerable<string> GetElementsByTextPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0);

            String __LocalFunction0(XElement e)
                {
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementsByText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementsByText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementsByText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementsByText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementsByText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementsByText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementsByText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementsByText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementsByText could not complete the requested XML operation.", exception);
        }
    }
}
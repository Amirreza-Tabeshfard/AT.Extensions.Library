using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementTextExtensions
    {
    public static IEnumerable<string> GetElementText(this XDocument source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this XElement source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this XNode source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this XContainer source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this XmlDocument source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this XmlElement source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this XmlNode source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this string source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this StringBuilder source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this char[] source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this byte[] source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this Stream source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this MemoryStream source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this TextReader source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this FileInfo source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this Uri source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this HttpResponseMessage source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this HttpContent source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this DirectoryInfo source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this JsonDocument source)
        {
        return GetElementTextPrivate(source);
    }

    public static IEnumerable<string> GetElementText(this object source)
        {
        return GetElementTextPrivate(source);
    }

    private static IEnumerable<string> GetElementTextPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetElementText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementText could not complete the requested XML operation.", exception);
        }
    }
}
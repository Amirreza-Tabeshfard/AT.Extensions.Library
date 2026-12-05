using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementValuesExtensions
    {
    public static IEnumerable<string> GetElementValues(this XDocument source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this XElement source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this XNode source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this XContainer source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this XmlDocument source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this XmlElement source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this XmlNode source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this string source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this StringBuilder source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this char[] source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this byte[] source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this Stream source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this MemoryStream source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this TextReader source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this FileInfo source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this Uri source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this HttpResponseMessage source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this HttpContent source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this DirectoryInfo source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this JsonDocument source)
        {
        return GetElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetElementValues(this object source)
        {
        return GetElementValuesPrivate(source);
    }

    private static IEnumerable<string> GetElementValuesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetElementValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementValues could not complete the requested XML operation.", exception);
        }
    }
}
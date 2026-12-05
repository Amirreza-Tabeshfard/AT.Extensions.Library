using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAllElementValuesExtensions
    {
    public static IEnumerable<string> GetAllElementValues(this XDocument source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this XElement source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this XNode source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this XContainer source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this XmlDocument source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this XmlElement source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this XmlNode source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this string source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this StringBuilder source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this char[] source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this byte[] source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this Stream source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this MemoryStream source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this TextReader source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this FileInfo source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this Uri source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this HttpResponseMessage source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this HttpContent source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this DirectoryInfo source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this JsonDocument source)
        {
        return GetAllElementValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValues(this object source)
        {
        return GetAllElementValuesPrivate(source);
    }

    private static IEnumerable<string> GetAllElementValuesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0);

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
            throw new InvalidOperationException("A required argument for GetAllElementValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAllElementValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAllElementValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAllElementValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAllElementValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAllElementValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAllElementValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAllElementValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAllElementValues could not complete the requested XML operation.", exception);
        }
    }
}
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAllElementValuesAsStringsExtensions
    {
    public static IEnumerable<string> GetAllElementValuesAsStrings(this XDocument source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this XElement source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this XNode source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this XContainer source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this XmlDocument source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this XmlElement source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this XmlNode source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this string source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this StringBuilder source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this char[] source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this byte[] source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this Stream source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this MemoryStream source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this TextReader source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this FileInfo source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this Uri source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this HttpResponseMessage source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this HttpContent source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this DirectoryInfo source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this JsonDocument source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    public static IEnumerable<string> GetAllElementValuesAsStrings(this object source)
        {
        return GetAllElementValuesAsStringsPrivate(source);
    }

    private static IEnumerable<string> GetAllElementValuesAsStringsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetAllElementValuesAsStrings was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAllElementValuesAsStrings is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAllElementValuesAsStrings.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAllElementValuesAsStrings.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAllElementValuesAsStrings.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAllElementValuesAsStrings completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAllElementValuesAsStrings.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAllElementValuesAsStrings could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAllElementValuesAsStrings could not complete the requested XML operation.", exception);
        }
    }
}
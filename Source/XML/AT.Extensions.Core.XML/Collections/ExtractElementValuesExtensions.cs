using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ExtractElementValuesExtensions
    {
    public static IEnumerable<string> ExtractElementValues(this XDocument source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this XElement source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this XNode source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this XContainer source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this XmlDocument source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this XmlElement source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this XmlNode source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this string source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this StringBuilder source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this char[] source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this byte[] source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this Stream source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this MemoryStream source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this TextReader source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this FileInfo source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this Uri source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this HttpResponseMessage source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this HttpContent source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this DirectoryInfo source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this JsonDocument source)
        {
        return ExtractElementValuesPrivate(source);
    }

    public static IEnumerable<string> ExtractElementValues(this object source)
        {
        return ExtractElementValuesPrivate(source);
    }

    private static IEnumerable<string> ExtractElementValuesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ExtractElementValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementValues could not complete the requested XML operation.", exception);
        }
    }
}
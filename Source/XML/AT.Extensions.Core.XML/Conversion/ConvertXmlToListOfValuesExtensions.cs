using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToListOfValuesExtensions
    {
    public static List<string> ConvertXmlToListOfValues(this object source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this XDocument source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this XElement source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this XNode source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this XContainer source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this XmlDocument source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this XmlElement source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this XmlNode source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this string source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this StringBuilder source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this char[] source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this byte[] source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this Stream source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this MemoryStream source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this TextReader source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this FileInfo source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this DirectoryInfo source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this Uri source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this HttpResponseMessage source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this HttpContent source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this JsonDocument source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    public static List<string> ConvertXmlToListOfValues(this IEnumerable<XElement> source)
        {
        return ConvertXmlToListOfValuesPrivate(source);
    }

    private static List<string> ConvertXmlToListOfValuesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).Select(__LocalFunction0).ToList();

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
            throw new InvalidOperationException("A required argument for ConvertXmlToListOfValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToListOfValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToListOfValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToListOfValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToListOfValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToListOfValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToListOfValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToListOfValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToListOfValues could not complete the requested XML operation.", exception);
        }
    }
}
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToListOfAttributesExtensions
    {
    public static List<XAttribute> ConvertXmlToListOfAttributes(this object source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this XDocument source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this XElement source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this XNode source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this XContainer source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this XmlDocument source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this XmlElement source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this XmlNode source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this string source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this StringBuilder source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this char[] source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this byte[] source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this Stream source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this MemoryStream source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this TextReader source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this FileInfo source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this DirectoryInfo source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this Uri source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this HttpResponseMessage source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this HttpContent source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this JsonDocument source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    public static List<XAttribute> ConvertXmlToListOfAttributes(this IEnumerable<XElement> source)
        {
        return ConvertXmlToListOfAttributesPrivate(source);
    }

    private static List<XAttribute> ConvertXmlToListOfAttributesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).SelectMany(__LocalFunction0).ToList();

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
                {
            return e.Attributes();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToListOfAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToListOfAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToListOfAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToListOfAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToListOfAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToListOfAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToListOfAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToListOfAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToListOfAttributes could not complete the requested XML operation.", exception);
        }
    }
}
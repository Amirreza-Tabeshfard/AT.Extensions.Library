using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToUniqueCollectionExtensions
    {
    public static List<XElement> ConvertXmlToUniqueCollection(this object source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this XDocument source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this XElement source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this XNode source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this XContainer source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this XmlDocument source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this XmlElement source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this XmlNode source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this string source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this StringBuilder source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this char[] source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this byte[] source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this Stream source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this MemoryStream source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this TextReader source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this FileInfo source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this DirectoryInfo source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this Uri source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this HttpResponseMessage source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this HttpContent source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this JsonDocument source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueCollection(this IEnumerable<XElement> source)
        {
        return ConvertXmlToUniqueCollectionPrivate(source);
    }

    private static List<XElement> ConvertXmlToUniqueCollectionPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().GroupBy(__LocalFunction0).Select(__LocalFunction1).ToList();

            String __LocalFunction0(XElement e)
                {
            return e.ToString(SaveOptions.DisableFormatting);
            }
            XElement __LocalFunction1(IGrouping<String, XElement> g)
                {
            return g.First();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToUniqueCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToUniqueCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToUniqueCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToUniqueCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToUniqueCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToUniqueCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToUniqueCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToUniqueCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToUniqueCollection could not complete the requested XML operation.", exception);
        }
    }
}
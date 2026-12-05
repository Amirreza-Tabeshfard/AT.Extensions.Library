using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToDistinctListExtensions
    {
    public static List<XElement> ConvertXmlToDistinctList(this object source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this XDocument source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this XElement source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this XNode source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this XContainer source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this XmlDocument source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this XmlElement source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this XmlNode source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this string source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this StringBuilder source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this char[] source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this byte[] source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this Stream source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this MemoryStream source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this TextReader source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this FileInfo source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this DirectoryInfo source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this Uri source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this HttpResponseMessage source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this HttpContent source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this JsonDocument source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDistinctList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToDistinctListPrivate(source);
    }

    private static List<XElement> ConvertXmlToDistinctListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToDistinctList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToDistinctList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToDistinctList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToDistinctList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToDistinctList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToDistinctList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToDistinctList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToDistinctList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToDistinctList could not complete the requested XML operation.", exception);
        }
    }
}
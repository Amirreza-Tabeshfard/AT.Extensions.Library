using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToUniqueListExtensions
    {
    public static List<XElement> ConvertXmlToUniqueList(this object source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this XDocument source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this XElement source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this XNode source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this XContainer source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this XmlDocument source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this XmlElement source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this XmlNode source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this string source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this StringBuilder source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this char[] source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this byte[] source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this Stream source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this MemoryStream source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this TextReader source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this FileInfo source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this DirectoryInfo source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this Uri source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this HttpResponseMessage source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this HttpContent source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this JsonDocument source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    public static List<XElement> ConvertXmlToUniqueList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToUniqueListPrivate(source);
    }

    private static List<XElement> ConvertXmlToUniqueListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToUniqueList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToUniqueList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToUniqueList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToUniqueList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToUniqueList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToUniqueList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToUniqueList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToUniqueList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToUniqueList could not complete the requested XML operation.", exception);
        }
    }
}
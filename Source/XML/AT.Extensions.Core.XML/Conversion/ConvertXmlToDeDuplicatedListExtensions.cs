using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToDeDuplicatedListExtensions
    {
    public static List<XElement> ConvertXmlToDeDuplicatedList(this object source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this XDocument source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this XElement source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this XNode source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this XContainer source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this XmlDocument source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this XmlElement source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this XmlNode source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this string source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this StringBuilder source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this char[] source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this byte[] source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this Stream source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this MemoryStream source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this TextReader source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this FileInfo source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this DirectoryInfo source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this Uri source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this HttpResponseMessage source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this HttpContent source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this JsonDocument source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    public static List<XElement> ConvertXmlToDeDuplicatedList(this IEnumerable<XElement> source)
        {
        return ConvertXmlToDeDuplicatedListPrivate(source);
    }

    private static List<XElement> ConvertXmlToDeDuplicatedListPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToDeDuplicatedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToDeDuplicatedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToDeDuplicatedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToDeDuplicatedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToDeDuplicatedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToDeDuplicatedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToDeDuplicatedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToDeDuplicatedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToDeDuplicatedList could not complete the requested XML operation.", exception);
        }
    }
}
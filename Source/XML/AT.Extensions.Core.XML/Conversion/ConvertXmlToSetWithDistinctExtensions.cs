using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToSetWithDistinctExtensions
    {
    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this object source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this XDocument source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this XElement source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this XNode source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this XContainer source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this XmlDocument source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this XmlElement source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this XmlNode source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this string source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this StringBuilder source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this char[] source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this byte[] source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this Stream source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this MemoryStream source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this TextReader source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this FileInfo source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this DirectoryInfo source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this Uri source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this HttpResponseMessage source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this HttpContent source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this JsonDocument source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSetWithDistinct(this IEnumerable<XElement> source)
        {
        return ConvertXmlToSetWithDistinctPrivate(source);
    }

    private static HashSet<XElement> ConvertXmlToSetWithDistinctPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return new HashSet<XElement>(XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList().GroupBy(__LocalFunction0).Select(__LocalFunction1));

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
            throw new InvalidOperationException("A required argument for ConvertXmlToSetWithDistinct was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToSetWithDistinct is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToSetWithDistinct.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToSetWithDistinct.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToSetWithDistinct.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToSetWithDistinct completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToSetWithDistinct.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToSetWithDistinct could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToSetWithDistinct could not complete the requested XML operation.", exception);
        }
    }
}
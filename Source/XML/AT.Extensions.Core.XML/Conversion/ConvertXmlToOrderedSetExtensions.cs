using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToOrderedSetExtensions
    {
    public static HashSet<XElement> ConvertXmlToOrderedSet(this object source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this XDocument source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this XElement source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this XNode source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this XContainer source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this XmlDocument source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this XmlElement source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this XmlNode source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this string source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this StringBuilder source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this char[] source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this byte[] source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this Stream source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this MemoryStream source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this TextReader source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this FileInfo source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this DirectoryInfo source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this Uri source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this HttpResponseMessage source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this HttpContent source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this JsonDocument source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToOrderedSet(this IEnumerable<XElement> source)
        {
        return ConvertXmlToOrderedSetPrivate(source);
    }

    private static HashSet<XElement> ConvertXmlToOrderedSetPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToOrderedSet was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToOrderedSet is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToOrderedSet.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToOrderedSet.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToOrderedSet.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToOrderedSet completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToOrderedSet.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToOrderedSet could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToOrderedSet could not complete the requested XML operation.", exception);
        }
    }
}
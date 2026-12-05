using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToSortedSetExtensions
    {
    public static HashSet<XElement> ConvertXmlToSortedSet(this object source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this XDocument source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this XElement source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this XNode source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this XContainer source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this XmlDocument source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this XmlElement source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this XmlNode source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this string source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this StringBuilder source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this char[] source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this byte[] source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this Stream source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this MemoryStream source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this TextReader source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this FileInfo source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this DirectoryInfo source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this Uri source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this HttpResponseMessage source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this HttpContent source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this JsonDocument source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSortedSet(this IEnumerable<XElement> source)
        {
        return ConvertXmlToSortedSetPrivate(source);
    }

    private static HashSet<XElement> ConvertXmlToSortedSetPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToSortedSet was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToSortedSet is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToSortedSet.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToSortedSet.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToSortedSet.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToSortedSet completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToSortedSet.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToSortedSet could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToSortedSet could not complete the requested XML operation.", exception);
        }
    }
}
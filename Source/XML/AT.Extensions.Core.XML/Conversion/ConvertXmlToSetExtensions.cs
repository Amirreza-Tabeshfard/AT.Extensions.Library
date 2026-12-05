using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToSetExtensions
    {
    public static HashSet<XElement> ConvertXmlToSet(this object source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this XDocument source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this XElement source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this XNode source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this XContainer source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this XmlDocument source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this XmlElement source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this XmlNode source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this string source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this StringBuilder source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this char[] source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this byte[] source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this Stream source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this MemoryStream source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this TextReader source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this FileInfo source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this DirectoryInfo source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this Uri source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this HttpResponseMessage source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this HttpContent source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this JsonDocument source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    public static HashSet<XElement> ConvertXmlToSet(this IEnumerable<XElement> source)
        {
        return ConvertXmlToSetPrivate(source);
    }

    private static HashSet<XElement> ConvertXmlToSetPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ConvertXmlToSet was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToSet is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToSet.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToSet.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToSet.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToSet completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToSet.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToSet could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToSet could not complete the requested XML operation.", exception);
        }
    }
}
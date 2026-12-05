using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToDictionaryExtensions
    {
    public static Dictionary<string, string> ConvertXmlToDictionary(this object source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this XDocument source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this XElement source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this XNode source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this XContainer source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this XmlDocument source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this XmlElement source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this XmlNode source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this string source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this StringBuilder source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this char[] source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this byte[] source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this Stream source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this MemoryStream source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this TextReader source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this FileInfo source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this DirectoryInfo source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this Uri source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this HttpResponseMessage source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this HttpContent source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this JsonDocument source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertXmlToDictionary(this IEnumerable<XElement> source)
        {
        return ConvertXmlToDictionaryPrivate(source);
    }

    private static Dictionary<string, string> ConvertXmlToDictionaryPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).GroupBy(__LocalFunction0).ToDictionary(__LocalFunction1, __LocalFunction2, StringComparer.OrdinalIgnoreCase);

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
            }
            String __LocalFunction1(IGrouping<String, XElement> g)
                {
            return g.Key;
            }
            String __LocalFunction2(IGrouping<String, XElement> g)
                {
            return g.First().Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToDictionary was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToDictionary is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToDictionary.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToDictionary.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToDictionary.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToDictionary completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToDictionary.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToDictionary could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToDictionary could not complete the requested XML operation.", exception);
        }
    }
}
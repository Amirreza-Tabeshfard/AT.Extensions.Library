using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ConvertElementsToDictionaryExtensions
    {
    public static Dictionary<string, string> ConvertElementsToDictionary(this XDocument source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this XElement source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this XNode source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this XContainer source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this XmlDocument source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this XmlElement source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this XmlNode source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this string source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this StringBuilder source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this char[] source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this byte[] source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this Stream source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this MemoryStream source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this TextReader source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this FileInfo source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this Uri source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this HttpResponseMessage source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this HttpContent source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this DirectoryInfo source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this JsonDocument source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ConvertElementsToDictionary(this object source)
        {
        return ConvertElementsToDictionaryPrivate(source);
    }

    private static Dictionary<string, string> ConvertElementsToDictionaryPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).GroupBy(__LocalFunction0, StringComparer.OrdinalIgnoreCase).ToDictionary(__LocalFunction1, __LocalFunction2, StringComparer.OrdinalIgnoreCase);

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
            throw new InvalidOperationException("A required argument for ConvertElementsToDictionary was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertElementsToDictionary is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertElementsToDictionary.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertElementsToDictionary.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertElementsToDictionary.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertElementsToDictionary completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertElementsToDictionary.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertElementsToDictionary could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertElementsToDictionary could not complete the requested XML operation.", exception);
        }
    }
}
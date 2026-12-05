using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAttributesAsDictionaryExtensions
    {
    public static Dictionary<string, string> GetAttributesAsDictionary(this XDocument source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this XElement source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this XNode source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this XContainer source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this XmlDocument source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this XmlElement source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this XmlNode source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this string source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this StringBuilder source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this char[] source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this byte[] source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this Stream source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this MemoryStream source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this TextReader source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this FileInfo source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this Uri source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this HttpResponseMessage source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this HttpContent source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this DirectoryInfo source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this JsonDocument source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    public static Dictionary<string, string> GetAttributesAsDictionary(this object source)
        {
        return GetAttributesAsDictionaryPrivate(source);
    }

    private static Dictionary<string, string> GetAttributesAsDictionaryPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source); return source.Attributes().Where(__LocalFunction0).ToDictionary(__LocalFunction1, __LocalFunction2, StringComparer.Ordinal);

            Boolean __LocalFunction0(XAttribute a)
                {
            return !a.IsNamespaceDeclaration;
            }
            String __LocalFunction1(XAttribute a)
                {
            return a.Name.ToString();
            }
            String __LocalFunction2(XAttribute a)
                {
            return a.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAttributesAsDictionary was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAttributesAsDictionary is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAttributesAsDictionary.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAttributesAsDictionary.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAttributesAsDictionary.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAttributesAsDictionary completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAttributesAsDictionary.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAttributesAsDictionary could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAttributesAsDictionary could not complete the requested XML operation.", exception);
        }
    }
}
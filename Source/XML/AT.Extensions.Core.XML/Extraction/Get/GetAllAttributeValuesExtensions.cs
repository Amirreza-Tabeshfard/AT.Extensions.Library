using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAllAttributeValuesExtensions
    {
    public static IEnumerable<string> GetAllAttributeValues(this XDocument source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this XElement source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this XNode source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this XContainer source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this XmlDocument source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this XmlElement source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this XmlNode source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this string source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this StringBuilder source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this char[] source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this byte[] source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this Stream source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this MemoryStream source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this TextReader source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this FileInfo source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this Uri source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this HttpResponseMessage source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this HttpContent source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this DirectoryInfo source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this JsonDocument source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    public static IEnumerable<string> GetAllAttributeValues(this object source)
        {
        return GetAllAttributeValuesPrivate(source);
    }

    private static IEnumerable<string> GetAllAttributeValuesPrivate(object? __xmlSource)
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
            ArgumentNullException.ThrowIfNull(source); return source.Attributes().Where(__LocalFunction0).Select(__LocalFunction1);

            Boolean __LocalFunction0(XAttribute a)
                {
            return !a.IsNamespaceDeclaration;
            }
            String __LocalFunction1(XAttribute a)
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
            throw new InvalidOperationException("A required argument for GetAllAttributeValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAllAttributeValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAllAttributeValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAllAttributeValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAllAttributeValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAllAttributeValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAllAttributeValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAllAttributeValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAllAttributeValues could not complete the requested XML operation.", exception);
        }
    }
}
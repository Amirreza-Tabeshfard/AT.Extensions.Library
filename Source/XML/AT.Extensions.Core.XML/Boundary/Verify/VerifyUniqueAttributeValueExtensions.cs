using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyUniqueAttributeValueExtensions
    {
    public static bool VerifyUniqueAttributeValue(this XDocument source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this XElement source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this XNode source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this XContainer source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this XmlDocument source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this XmlElement source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this XmlNode source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this string source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this StringBuilder source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this char[] source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this byte[] source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this Stream source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this MemoryStream source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this TextReader source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this FileInfo source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this Uri source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this HttpResponseMessage source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this HttpContent source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this DirectoryInfo source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this JsonDocument source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    public static bool VerifyUniqueAttributeValue(this object source, string attributeName)
        {
        return VerifyUniqueAttributeValuePrivate(source, attributeName);
    }

    private static bool VerifyUniqueAttributeValuePrivate(object? __xmlSource, string attributeName)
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
            ArgumentNullException.ThrowIfNull(source);
            var value = source.Value;
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).Where(__LocalFunction1).GroupBy(__LocalFunction2, StringComparer.Ordinal).All(__LocalFunction3);

            String? __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName)?.Value;
            }
            Boolean __LocalFunction1(String? v)
                {
            return v is not null;
            }
            String? __LocalFunction2(String? v)
                {
            return v;
            }
            Boolean __LocalFunction3(IGrouping<String?, String?> g)
                {
            return g.Count() == 1;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyUniqueAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyUniqueAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyUniqueAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyUniqueAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyUniqueAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyUniqueAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyUniqueAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyUniqueAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyUniqueAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}
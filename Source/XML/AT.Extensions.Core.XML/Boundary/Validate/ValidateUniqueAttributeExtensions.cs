using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateUniqueAttributeExtensions
    {
    public static bool ValidateUniqueAttribute(this XDocument source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this XElement source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this XNode source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this XContainer source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this XmlDocument source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this XmlElement source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this XmlNode source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this string source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this StringBuilder source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this char[] source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this byte[] source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this Stream source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this MemoryStream source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this TextReader source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this FileInfo source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this Uri source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this HttpResponseMessage source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this HttpContent source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this DirectoryInfo source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this JsonDocument source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    public static bool ValidateUniqueAttribute(this object source, string attributeName)
        {
        return ValidateUniqueAttributePrivate(source, attributeName);
    }

    private static bool ValidateUniqueAttributePrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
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
            throw new InvalidOperationException("A required argument for ValidateUniqueAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateUniqueAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateUniqueAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateUniqueAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateUniqueAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateUniqueAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateUniqueAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateUniqueAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateUniqueAttribute could not complete the requested XML operation.", exception);
        }
    }
}
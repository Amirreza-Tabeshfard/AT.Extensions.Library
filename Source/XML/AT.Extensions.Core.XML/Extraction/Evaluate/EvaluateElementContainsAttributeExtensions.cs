using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateElementContainsAttributeExtensions
    {
    public static XElement? EvaluateElementContainsAttribute(this XDocument source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this XElement source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this XNode source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this XContainer source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this XmlDocument source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this XmlElement source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this XmlNode source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this string source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this StringBuilder source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this char[] source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this byte[] source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this Stream source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this MemoryStream source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this TextReader source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this FileInfo source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this Uri source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this HttpResponseMessage source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this HttpContent source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this DirectoryInfo source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this JsonDocument source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateElementContainsAttribute(this object source, string attributeName)
        {
        return EvaluateElementContainsAttributePrivate(source, attributeName);
    }

    private static XElement? EvaluateElementContainsAttributePrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EvaluateElementContainsAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateElementContainsAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateElementContainsAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateElementContainsAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateElementContainsAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateElementContainsAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateElementContainsAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateElementContainsAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateElementContainsAttribute could not complete the requested XML operation.", exception);
        }
    }
}
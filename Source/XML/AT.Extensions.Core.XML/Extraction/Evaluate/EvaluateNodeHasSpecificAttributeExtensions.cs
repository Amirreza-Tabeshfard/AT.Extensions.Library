using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateNodeHasSpecificAttributeExtensions
    {
    public static XElement? EvaluateNodeHasSpecificAttribute(this XDocument source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this XElement source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this XNode source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this XContainer source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this XmlDocument source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this XmlElement source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this XmlNode source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this string source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this StringBuilder source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this char[] source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this byte[] source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this Stream source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this MemoryStream source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this TextReader source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this FileInfo source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this Uri source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this HttpResponseMessage source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this HttpContent source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this DirectoryInfo source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this JsonDocument source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    public static XElement? EvaluateNodeHasSpecificAttribute(this object source, string attributeName)
        {
        return EvaluateNodeHasSpecificAttributePrivate(source, attributeName);
    }

    private static XElement? EvaluateNodeHasSpecificAttributePrivate(object? __xmlSource, string attributeName)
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
            throw new InvalidOperationException("A required argument for EvaluateNodeHasSpecificAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateNodeHasSpecificAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateNodeHasSpecificAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateNodeHasSpecificAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateNodeHasSpecificAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateNodeHasSpecificAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateNodeHasSpecificAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateNodeHasSpecificAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateNodeHasSpecificAttribute could not complete the requested XML operation.", exception);
        }
    }
}
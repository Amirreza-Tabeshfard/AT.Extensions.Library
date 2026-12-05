using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendNamespaceAndProcessingInstructionExtensions
    {
    public static XElement AppendNamespaceAndProcessingInstruction(this XDocument source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this XElement source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this XNode source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this XContainer source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this XmlDocument source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this XmlElement source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this XmlNode source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this string source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this StringBuilder source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this char[] source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this byte[] source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this Stream source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this MemoryStream source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this TextReader source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this FileInfo source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this Uri source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this HttpResponseMessage source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this HttpContent source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this DirectoryInfo source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this JsonDocument source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    public static XElement AppendNamespaceAndProcessingInstruction(this object source, string namespaceUri, string target, string data)
        {
        return AppendNamespaceAndProcessingInstructionPrivate(source, namespaceUri, target, data);
    }

    private static XElement AppendNamespaceAndProcessingInstructionPrivate(object? __xmlSource, string namespaceUri, string target, string data)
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
            if (string.IsNullOrWhiteSpace(namespaceUri)) throw new ArgumentException("A non-empty value is required.", nameof(namespaceUri)); if (string.IsNullOrWhiteSpace(target)) throw new ArgumentException("A non-empty value is required.", nameof(target)); source.SetAttributeValue("xmlns", namespaceUri); source.Add(new XProcessingInstruction(target, data ?? string.Empty)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendNamespaceAndProcessingInstruction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendNamespaceAndProcessingInstruction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendNamespaceAndProcessingInstruction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendNamespaceAndProcessingInstruction.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendNamespaceAndProcessingInstruction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendNamespaceAndProcessingInstruction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendNamespaceAndProcessingInstruction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendNamespaceAndProcessingInstruction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendNamespaceAndProcessingInstruction could not complete the requested XML operation.", exception);
        }
    }
}
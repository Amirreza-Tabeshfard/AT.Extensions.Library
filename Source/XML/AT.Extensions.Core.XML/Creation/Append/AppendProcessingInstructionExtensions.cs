using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendProcessingInstructionExtensions
    {
    public static XElement AppendProcessingInstruction(this XDocument source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this XElement source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this XNode source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this XContainer source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this XmlDocument source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this XmlElement source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this XmlNode source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this string source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this StringBuilder source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this char[] source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this byte[] source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this Stream source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this MemoryStream source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this TextReader source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this FileInfo source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this Uri source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this HttpResponseMessage source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this HttpContent source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this DirectoryInfo source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this JsonDocument source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    public static XElement AppendProcessingInstruction(this object source, string target, string data)
        {
        return AppendProcessingInstructionPrivate(source, target, data);
    }

    private static XElement AppendProcessingInstructionPrivate(object? __xmlSource, string target, string data)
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
            if (string.IsNullOrWhiteSpace(target)) throw new ArgumentException("A non-empty value is required.", nameof(target)); source.Add(new XProcessingInstruction(target, data ?? string.Empty)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendProcessingInstruction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendProcessingInstruction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendProcessingInstruction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendProcessingInstruction.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendProcessingInstruction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendProcessingInstruction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendProcessingInstruction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendProcessingInstruction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendProcessingInstruction could not complete the requested XML operation.", exception);
        }
    }
}
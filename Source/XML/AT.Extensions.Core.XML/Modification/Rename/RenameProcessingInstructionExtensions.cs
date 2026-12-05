using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameProcessingInstructionExtensions
    {
    public static XDocument RenameProcessingInstruction(this XDocument source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this XElement source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this XNode source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this XContainer source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this XmlDocument source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this XmlElement source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this XmlNode source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this string source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this StringBuilder source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this char[] source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this byte[] source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this Stream source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this MemoryStream source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this TextReader source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this FileInfo source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this Uri source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this HttpResponseMessage source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this HttpContent source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this DirectoryInfo source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this JsonDocument source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    public static XDocument RenameProcessingInstruction(this object source, string oldTarget, string newTarget)
        {
        return RenameProcessingInstructionPrivate(source, oldTarget, newTarget);
    }

    private static XDocument RenameProcessingInstructionPrivate(object? __xmlSource, string oldTarget, string newTarget)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldTarget)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(oldTarget)); if (string.IsNullOrWhiteSpace(newTarget)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(newTarget)); foreach (var instruction in source.DescendantNodes().OfType<XProcessingInstruction>().Where(__LocalFunction0).ToList()) instruction.ReplaceWith(new XProcessingInstruction(newTarget, instruction.Data)); return source;

            Boolean __LocalFunction0(XProcessingInstruction p)
                {
            return p.Target == oldTarget;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameProcessingInstruction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameProcessingInstruction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameProcessingInstruction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameProcessingInstruction.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameProcessingInstruction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameProcessingInstruction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameProcessingInstruction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameProcessingInstruction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameProcessingInstruction could not complete the requested XML operation.", exception);
        }
    }
}
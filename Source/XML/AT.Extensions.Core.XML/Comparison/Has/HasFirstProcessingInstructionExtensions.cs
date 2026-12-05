using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasFirstProcessingInstructionExtensions
    {
    public static bool HasFirstProcessingInstruction(this XDocument source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this XElement source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this XNode source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this XContainer source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this XmlDocument source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this XmlElement source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this XmlNode source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this string source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this StringBuilder source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this char[] source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this byte[] source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this Stream source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this MemoryStream source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this TextReader source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this FileInfo source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this Uri source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this HttpResponseMessage source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this HttpContent source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this DirectoryInfo source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this JsonDocument source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    public static bool HasFirstProcessingInstruction(this object source, string? target = null)
        {
        return HasFirstProcessingInstructionPrivate(source, target);
    }

    private static bool HasFirstProcessingInstructionPrivate(object? __xmlSource, string? target)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var first = source.DescendantNodes().OfType<XProcessingInstruction>().FirstOrDefault(); return first is not null && (string.IsNullOrWhiteSpace(target) || first.Target == target);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasFirstProcessingInstruction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasFirstProcessingInstruction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasFirstProcessingInstruction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasFirstProcessingInstruction.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasFirstProcessingInstruction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasFirstProcessingInstruction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasFirstProcessingInstruction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasFirstProcessingInstruction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasFirstProcessingInstruction could not complete the requested XML operation.", exception);
        }
    }
}
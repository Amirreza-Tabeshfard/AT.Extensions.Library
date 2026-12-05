using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasLastProcessingInstructionExtensions
    {
    public static bool HasLastProcessingInstruction(this XDocument source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this XElement source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this XNode source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this XContainer source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this XmlDocument source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this XmlElement source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this XmlNode source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this string source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this StringBuilder source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this char[] source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this byte[] source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this Stream source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this MemoryStream source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this TextReader source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this FileInfo source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this Uri source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this HttpResponseMessage source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this HttpContent source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this DirectoryInfo source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this JsonDocument source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    public static bool HasLastProcessingInstruction(this object source, string? target = null)
        {
        return HasLastProcessingInstructionPrivate(source, target);
    }

    private static bool HasLastProcessingInstructionPrivate(object? __xmlSource, string? target)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var last = source.DescendantNodes().OfType<XProcessingInstruction>().LastOrDefault(); return last is not null && (string.IsNullOrWhiteSpace(target) || last.Target == target);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasLastProcessingInstruction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasLastProcessingInstruction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasLastProcessingInstruction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasLastProcessingInstruction.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasLastProcessingInstruction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasLastProcessingInstruction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasLastProcessingInstruction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasLastProcessingInstruction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasLastProcessingInstruction could not complete the requested XML operation.", exception);
        }
    }
}
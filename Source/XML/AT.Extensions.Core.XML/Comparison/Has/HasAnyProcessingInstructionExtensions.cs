using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAnyProcessingInstructionExtensions
    {
    public static bool HasAnyProcessingInstruction(this XDocument source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this XElement source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this XNode source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this XContainer source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this XmlDocument source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this XmlElement source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this XmlNode source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this string source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this StringBuilder source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this char[] source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this byte[] source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this Stream source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this MemoryStream source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this TextReader source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this FileInfo source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this Uri source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this HttpResponseMessage source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this HttpContent source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this DirectoryInfo source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this JsonDocument source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    public static bool HasAnyProcessingInstruction(this object source, string? target = null)
        {
        return HasAnyProcessingInstructionPrivate(source, target);
    }

    private static bool HasAnyProcessingInstructionPrivate(object? __xmlSource, string? target)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var nodes = source.DescendantNodes().OfType<XProcessingInstruction>(); return string.IsNullOrWhiteSpace(target) ? nodes.Any() : nodes.Any(__LocalFunction0);

            Boolean __LocalFunction0(XProcessingInstruction n)
                {
            return string.Equals(n.Target, target, StringComparison.OrdinalIgnoreCase);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAnyProcessingInstruction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAnyProcessingInstruction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAnyProcessingInstruction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAnyProcessingInstruction.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAnyProcessingInstruction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAnyProcessingInstruction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAnyProcessingInstruction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAnyProcessingInstruction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAnyProcessingInstruction could not complete the requested XML operation.", exception);
        }
    }
}
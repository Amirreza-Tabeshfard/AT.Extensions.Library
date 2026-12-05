using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasProcessingInstructionExistenceExtensions
    {
    public static bool HasProcessingInstructionExistence(this XDocument source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this XElement source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this XNode source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this XContainer source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this XmlDocument source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this XmlElement source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this XmlNode source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this string source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this StringBuilder source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this char[] source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this byte[] source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this Stream source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this MemoryStream source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this TextReader source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this FileInfo source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this Uri source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this HttpResponseMessage source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this HttpContent source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this DirectoryInfo source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this JsonDocument source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    public static bool HasProcessingInstructionExistence(this object source, string? target = null)
        {
        return HasProcessingInstructionExistencePrivate(source, target);
    }

    private static bool HasProcessingInstructionExistencePrivate(object? __xmlSource, string? target)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var nodes = source.DescendantNodes().OfType<XProcessingInstruction>(); return string.IsNullOrWhiteSpace(target) ? nodes.Any() : nodes.Any(__LocalFunction0);

            Boolean __LocalFunction0(XProcessingInstruction n)
                {
            return n.Target == target;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasProcessingInstructionExistence was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasProcessingInstructionExistence is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasProcessingInstructionExistence.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasProcessingInstructionExistence.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasProcessingInstructionExistence.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasProcessingInstructionExistence completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasProcessingInstructionExistence.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasProcessingInstructionExistence could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasProcessingInstructionExistence could not complete the requested XML operation.", exception);
        }
    }
}
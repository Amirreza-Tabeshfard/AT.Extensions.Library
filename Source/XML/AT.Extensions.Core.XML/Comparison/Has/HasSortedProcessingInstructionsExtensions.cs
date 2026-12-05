using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasSortedProcessingInstructionsExtensions
    {
    public static bool HasSortedProcessingInstructions(this XDocument source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this XElement source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this XNode source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this XContainer source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this XmlDocument source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this XmlElement source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this XmlNode source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this string source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this StringBuilder source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this char[] source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this byte[] source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this Stream source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this MemoryStream source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this TextReader source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this FileInfo source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this Uri source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this HttpResponseMessage source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this HttpContent source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this DirectoryInfo source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this JsonDocument source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    public static bool HasSortedProcessingInstructions(this object source, string? target = null)
        {
        return HasSortedProcessingInstructionsPrivate(source, target);
    }

    private static bool HasSortedProcessingInstructionsPrivate(object? __xmlSource, string? target)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var nodes = source.DescendantNodes().OfType<XProcessingInstruction>().Select(__LocalFunction0).ToList(); if (!string.IsNullOrWhiteSpace(target)) nodes = nodes.Where(__LocalFunction1).ToList(); return nodes.SequenceEqual(nodes.OrderBy(__LocalFunction2, StringComparer.Ordinal));

            String __LocalFunction0(XProcessingInstruction n)
                {
            return n.Target;
            }
            Boolean __LocalFunction1(String n)
                {
            return n == target;
            }
            String __LocalFunction2(String n)
                {
            return n;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasSortedProcessingInstructions was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasSortedProcessingInstructions is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasSortedProcessingInstructions.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasSortedProcessingInstructions.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasSortedProcessingInstructions.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasSortedProcessingInstructions completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasSortedProcessingInstructions.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasSortedProcessingInstructions could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasSortedProcessingInstructions could not complete the requested XML operation.", exception);
        }
    }
}